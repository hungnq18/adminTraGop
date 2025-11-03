using Core;
using Core.Models.Request;
using Core.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class FinanceController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // DEPOSIT - Nạp tiền từ ngân hàng
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Nạp tiền từ ngân hàng vào ví
        /// </summary>
        [HttpPost("Deposit")]
        public DefaultResponse Deposit(
            [FromHeader] string Authorization,
            [FromForm] DepositRequest model)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                var user = userInfo.Result;

                // Validation
                if (model.Amount <= 0)
                    return new DefaultResponse { Status = false, Message = "Số tiền nạp phải lớn hơn 0." };

                if (model.Amount < 10000)
                    return new DefaultResponse { Status = false, Message = "Số tiền nạp tối thiểu là 10,000đ." };

                if (string.IsNullOrEmpty(model.BankName))
                    return new DefaultResponse { Status = false, Message = "Ngân hàng không được để trống." };

                if (string.IsNullOrEmpty(model.BankAccount))
                    return new DefaultResponse { Status = false, Message = "Số tài khoản ngân hàng không được để trống." };

                if (string.IsNullOrEmpty(model.TransactionRef))
                    return new DefaultResponse { Status = false, Message = "Mã giao dịch ngân hàng không được để trống." };

                // Check duplicate transaction
                var existingTrans = db.UserTransactions.FirstOrDefault(t => 
                    t.Code == model.TransactionRef && 
                    t.UserId == user.Id);

                if (existingTrans != null)
                    return new DefaultResponse { Status = false, Message = "Mã giao dịch đã tồn tại." };

                // Create transaction record (pending approval)
                var transaction = new UserTransactions
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    TransactionType = Enum_TransactionType.NapTien,
                    WalletType = Enum_WalletType.ViTienMat,
                    Amount = model.Amount,
                    Fee = 0,
                    NetPay = model.Amount,
                    Code = model.TransactionRef,
                    Status = false,  // Chờ admin duyệt
                    IsConfirm = false,
                    DateCreate = DateTime.Now
                };

                db.UserTransactions.Add(transaction);
                db.SaveChanges();

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Gửi yêu cầu nạp tiền thành công. Vui lòng chờ admin xác nhận.",
                    Result = new
                    {
                        TransactionId = transaction.Id,
                        Amount = model.Amount,
                        BankName = model.BankName,
                        TransactionRef = model.TransactionRef
                    }
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // WITHDRAW - Rút tiền về ngân hàng
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Rút tiền từ ví về ngân hàng
        /// </summary>
        [HttpPost("Withdraw")]
        public DefaultResponse Withdraw(
            [FromHeader] string Authorization,
            [FromForm] WithdrawRequest model)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                var user = userInfo.Result;

                // Validation
                if (model.Amount <= 0)
                    return new DefaultResponse { Status = false, Message = "Số tiền rút phải lớn hơn 0." };

                if (model.Amount < 50000)
                    return new DefaultResponse { Status = false, Message = "Số tiền rút tối thiểu là 50,000đ." };

                if (string.IsNullOrEmpty(model.BankName))
                    return new DefaultResponse { Status = false, Message = "Ngân hàng không được để trống." };

                if (string.IsNullOrEmpty(model.BankAccount))
                    return new DefaultResponse { Status = false, Message = "Số tài khoản ngân hàng không được để trống." };

                if (string.IsNullOrEmpty(model.BankAccountName))
                    return new DefaultResponse { Status = false, Message = "Tên chủ tài khoản không được để trống." };

                // Check balance
                var balance = db.UserBalances.FirstOrDefault(b => 
                    b.UserId == user.Id && 
                    b.WalletType == model.WalletType);

                if (balance == null || balance.Balance < model.Amount)
                    return new DefaultResponse { Status = false, Message = "Số dư không đủ." };

                // Calculate fee (1% withdrawal fee)
                var fee = model.Amount * 0.01m;
                var netPay = model.Amount - fee;

                // Create transaction
                var transaction = new UserTransactions
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    TransactionType = Enum_TransactionType.RutTien,
                    WalletType = model.WalletType,
                    Amount = model.Amount,
                    Fee = fee,
                    NetPay = netPay,
                    Code = $"WD{DateTime.Now:yyMMddHHmmss}",
                    Status = false,  // Chờ admin duyệt
                    IsConfirm = false,
                    DateCreate = DateTime.Now
                };

                db.UserTransactions.Add(transaction);

                // Deduct balance (freeze)
                balance.Balance -= model.Amount;

                db.SaveChanges();

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Gửi yêu cầu rút tiền thành công. Tiền sẽ được chuyển sau khi admin xác nhận.",
                    Result = new
                    {
                        TransactionId = transaction.Id,
                        Amount = model.Amount,
                        Fee = fee,
                        NetPay = netPay,
                        BankName = model.BankName,
                        BankAccount = model.BankAccount
                    }
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // TRANSFER POINTS - Chuyển đổi tiền sang điểm mua sắm
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Chuyển đổi tiền mặt sang điểm mua sắm
        /// </summary>
        [HttpPost("TransferPoints")]
        public DefaultResponse TransferPoints(
            [FromHeader] string Authorization,
            [FromForm] TransferPointsRequest model)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                var user = userInfo.Result;

                // Validation
                if (model.Amount <= 0)
                    return new DefaultResponse { Status = false, Message = "Số tiền chuyển đổi phải lớn hơn 0." };

                if (model.Amount < 10000)
                    return new DefaultResponse { Status = false, Message = "Số tiền chuyển đổi tối thiểu là 10,000đ." };

                // Check cash balance
                var cashBalance = db.UserBalances.FirstOrDefault(b => 
                    b.UserId == user.Id && 
                    b.WalletType == Enum_WalletType.ViTienMat);

                if (cashBalance == null || cashBalance.Balance < model.Amount)
                    return new DefaultResponse { Status = false, Message = "Số dư tiền mặt không đủ." };

                // Get or create shopping balance
                var shoppingBalance = db.UserBalances.FirstOrDefault(b => 
                    b.UserId == user.Id && 
                    b.WalletType == Enum_WalletType.ViMuaHang);

                if (shoppingBalance == null)
                {
                    shoppingBalance = new UserBalances
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        WalletType = Enum_WalletType.ViMuaHang,
                        Balance = 0
                    };
                    db.UserBalances.Add(shoppingBalance);
                }

                // Transfer (1:1 ratio)
                cashBalance.Balance -= model.Amount;
                shoppingBalance.Balance += model.Amount;

                // Create transaction
                var transaction = new UserTransactions
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    TransactionType = Enum_TransactionType.ChuyenTien,
                    WalletType = Enum_WalletType.ViMuaHang,
                    Amount = model.Amount,
                    Fee = 0,
                    NetPay = model.Amount,
                    Code = $"TF{DateTime.Now:yyMMddHHmmss}",
                    Status = true,  // Tự động thành công
                    IsConfirm = true,
                    DateCreate = DateTime.Now
                };

                db.UserTransactions.Add(transaction);
                db.SaveChanges();

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Chuyển đổi điểm mua sắm thành công.",
                    Result = new
                    {
                        TransactionId = transaction.Id,
                        Amount = model.Amount,
                        CashBalance = cashBalance.Balance,
                        ShoppingBalance = shoppingBalance.Balance
                    }
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }
    }
}

