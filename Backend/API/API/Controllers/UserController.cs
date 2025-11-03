using Core.Models.Request;
using Core.Models.Response;
using Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {

        private readonly ILogger<UserController> _logger;

        public UserController(ILogger<UserController> logger)
        {
            _logger = logger;
        }

        [HttpPost("[action]")]
        public DefaultResponse Login([FromForm] LoginRequest model)
        {
            if (string.IsNullOrEmpty(model.UserName) || string.IsNullOrEmpty(model.Password))
                return new DefaultResponse { Status = false, Message = "Kiểm tra thông tin còn trống." };
            using var de = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
            var user = de.AspNetUsers.AsNoTracking().FirstOrDefault(p => p.UserName == model.UserName); //AsNoTracking() dùng để chỉ đọc, không bị ghi đè nhầm
            if (user == null)
                return new DefaultResponse { Status = false, Message = "Sai thông tin đăng nhập." };
            var hasher = new PasswordHasher<string>();
            var result = hasher.VerifyHashedPassword(model.UserName, user.PasswordHash, model.Password);
            if (result == PasswordVerificationResult.Failed)
                return new DefaultResponse { Status = false, Message = "Sai thông tin đăng nhập." };

            var claim = new List<Claim> {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.UserName)
                };
            var now = DateTime.Now;
            var exp = (model.RememberMe == true ? now.AddMonths(1) : now.AddDays(1));
            var jwt = Tool.EnJwtToken(claim, exp);

            //if (de.aspnet.Any(p => p.UserId == user.Id))
            //{
            //    var role = (from ur in de.UserRoles.Where(p => p.UserId == user.Id).ToList()
            //                from r in de.Roles.Where(p => p.Id == ur.RoleId).ToList()
            //                select new Claim(ClaimTypes.Role, r.Name)).ToList();
            //    claim.AddRange(role);
            //}
            jwt = Tool.EnJwtToken(claim, exp);

            // Ghi log đăng nhập ở đây


            return new DefaultResponse { Status = true, Message = "Đăng nhập thành công", Result = jwt };
        }
        [HttpPost("[action]")]
        public DefaultResponse Register([FromForm] RegisterRequest model)
        {
            if (string.IsNullOrEmpty(model.FullName))
                return new DefaultResponse { Status = false, Message = "Họ tên không được để trống.", Result = "FullName" }; // Result để cho frontend báo lỗi tại input có name là FullName
            if (string.IsNullOrEmpty(model.UserName))
                return new DefaultResponse { Status = false, Message = "Tên dăng nhập không được để trống.", Result = "UserName" };
            if (string.IsNullOrEmpty(model.Email))
                return new DefaultResponse { Status = false, Message = "Email không được để trống.", Result = "Email" };
            if (string.IsNullOrEmpty(model.PhoneNumber))
                return new DefaultResponse { Status = false, Message = "Số điện thoại không được để trống.", Result = "PhoneNumber" };
            if (model.PhoneNumber.Trim().Length > 10)
                return new DefaultResponse { Status = false, Message = "Số điện thoại không hợp lệ.", Result = "PhoneNumber" };
            if (string.IsNullOrEmpty(model.Password))
                return new DefaultResponse { Status = false, Message = "Mật khẩu không được để trống.", Result = "Password" };
            if (string.IsNullOrEmpty(model.ConfirmPassword))
                return new DefaultResponse { Status = false, Message = "Mật khẩu xác nhận không được để trống.", Result = "ConfirmPassword" };
            if (string.IsNullOrEmpty(model.Sponsor))
                model.Sponsor = C_Config.DefaultSponsor;

            using var de = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
            var checkUserName = de.AspNetUsers.AsNoTracking().Any(p => p.UserName == model.UserName);
            if (checkUserName)
                return new DefaultResponse { Status = false, Message = "Tên đăng nhập đã tồn tại.", Result = "UserName" };
            var checkEmail = de.AspNetUsers.AsNoTracking().Any(p => p.Email == model.Email);
            if (checkEmail)
                return new DefaultResponse { Status = false, Message = "Email đã tồn tại.", Result = "Email" };
            var checkPhone = de.AspNetUsers.AsNoTracking().Any(p => p.PhoneNumber == model.PhoneNumber);
            if (checkPhone)
                return new DefaultResponse { Status = false, Message = "Số điện thoại đã tồn tại.", Result = "PhoneNumber" };
            if (model.Password != model.ConfirmPassword)
                return new DefaultResponse { Status = false, Message = "Mật khẩu xác nhận không đúng.", Result = "ConfirmPassword" };
            var sponsor = de.AspNetUsers.AsNoTracking().FirstOrDefault(p => p.UserName == model.Sponsor);
            if (sponsor == null)
                return new DefaultResponse { Status = false, Message = "Người giới thiệu không tồn tại.", Result = "Sponsor" };
            var hasher = new PasswordHasher<string>();
            var user = new AspNetUsers
            {
                Id = Guid.NewGuid().ToString(),
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                EmailConfirmed = false,
                PhoneNumber = model.PhoneNumber,
                PhoneNumberConfirmed = false,
                PasswordHash = hasher.HashPassword(model.UserName, model.Password),
                TwoFactorEnabled = false,
                IsActive = false,
                DateCreate = DateTime.Now,
                ReferralCode = string.Format("{0:ddMMyyHHmmss}", DateTime.Now), // Phải tạo index unique để tránh ghi trùng. không được dùng while để check any tốn performent
                CodeVerify = Tool.GetRandomString(10),
                SponsorId = sponsor.Id,
                SponsorFloor = (sponsor.SponsorFloor ?? 0) + 1
            };
            var countNode = de.AspNetUsers.AsNoTracking().Count(p => p.SponsorId == sponsor.Id);
            var node = $"{sponsor.SponsorNode}-{countNode}";
            while (de.AspNetUsers.Any(p => p.SponsorNode == node))
            {
                countNode++;
                node = $"{sponsor.SponsorNode}-{countNode}";
            }
            user.SponsorNode = node;
            de.AspNetUsers.Add(user);
            de.SaveChanges();
            if (C_Config.RequiredVerifyEmail)
            {
                var param = new Dictionary<string, string>
                {
                    { "name", user.FullName },
                    { "link", $"{C_Config.Domain}/verify-email?code={user.CodeVerify}" },
                };
                Tool.SendMail("Xác nhận email đăng ký", "Xin chào {name},<br /><a href='{link}'>Click vào đây để xác nhận đăng ký</a>", user.Email, param);
                return new DefaultResponse { Status = true, Message = "Đăng ký thành công. Vui lòng kiểm tra email để xác nhận.", Result = "Verify" };
            }
            else
            {
                var loginRequest = new LoginRequest
                {
                    UserName = model.UserName,
                    Password = model.Password,
                    RememberMe = false
                };
                var req = Login(loginRequest);
                return new DefaultResponse { Status = true, Message = "Đăng ký thành công.", Result = req.Result };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET PROFILE - Lấy thông tin user
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy thông tin user đầy đủ bằng token
        /// </summary>
        [HttpGet("[action]")]
        public DefaultResponse GetProfile([FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var de = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities(); // chú ý false, false để tắt lazy loading, tránh ghi đè
                var userInfo = C_User.GetUserByToken(de, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy thông tin thành công",
                    Result = userInfo.Result
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET BALANCE - Lấy số dư ví
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy số dư các ví của user
        /// </summary>
        [HttpGet("[action]")]
        public BalanceResponse GetBalance([FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new BalanceResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var de = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities(); // chú ý false, false để tắt lazy loading, tránh ghi đè
                var userInfo = C_User.GetUserByToken(de, token);

                if (!userInfo.Status)
                    return new BalanceResponse { Status = false, Message = userInfo.Message };


                var user = userInfo.Result;
                var balances = de.UserBalances.AsNoTracking().Where(b => b.UserId == user.Id).ToDictionary(p => p.WalletType ?? 0, p => p);
                var balanceResult = new List<BalanceResult>();
                for (int i = 0; i < Enum_WalletType.Label.Count; i++)
                {
                    var a = balances.TryGetValue(i, out UserBalances? b) ? b : new UserBalances();
                    balanceResult.Add(new BalanceResult
                    {
                        Id = i,
                        Name = Enum_WalletType.Label[i],
                        Balance = a.Balance ?? 0
                    });
                }

                // Tính hoa hồng từ transactions
                //var commission = de.UserTransactions
                //    .Where(t => t.UserId == user.Id && t.TransactionType == Enum_TransactionType.HoaHong)
                //    .Sum(t => t.Amount) ?? 0;

                // Tính tổng doanh số


                return new BalanceResponse
                {
                    Status = true,
                    Message = "Thành công",
                    Result = balanceResult
                };


            }
            catch (Exception ex)
            {
                return new BalanceResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET DASHBOARD STATS - Thống kê dashboard
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy thống kê cho dashboard (số dư, giới thiệu, doanh số)
        /// </summary>
        //[HttpGet("[action]")]
        //public DefaultResponse GetDashboardStats([FromHeader] string Authorization)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(Authorization))
        //            return new DefaultResponse { Status = false, Message = "Token không được để trống." };

        //        var token = Authorization.Replace("Bearer ", "");
        //        var userInfo = C_User.GetUserByToken(token);

        //        if (userInfo == null)
        //            return new DefaultResponse { Status = false, Message = "Token không hợp lệ." };

        //        using (var db = DataEntities.Create(HttpContext))
        //        {
        //            var balances = db.UserBalances.Where(b => b.UserId == userInfo.UserId).ToList();

        //            var cash = balances.FirstOrDefault(b => b.WalletType == Enum_WalletType.Cash)?.Balance ?? 0;
        //            var shopping = balances.FirstOrDefault(b => b.WalletType == Enum_WalletType.Shopping)?.Balance ?? 0;

        //            var commission = db.UserTransactions
        //                .Where(t => t.UserId == userInfo.UserId && t.CommissionType != null)
        //                .Sum(t => t.Amount) ?? 0;

        //            var totalRevenue = db.UserTransactions
        //                .Where(t => t.UserId == userInfo.UserId)
        //                .Sum(t => t.Amount) ?? 0;

        //            // Đếm số người giới thiệu
        //            var referralCount = db.AspNetUsers
        //                .Count(u => u.SponsorId == userInfo.UserId);

        //            var result = new DashboardStatsResponse
        //            {
        //                Cash = cash,
        //                ShoppingPoints = shopping,
        //                Commission = commission,
        //                TotalRevenue = totalRevenue,
        //                ReferralCount = referralCount,
        //                ReferralLink = $"{C_Config.Domain}/r/{userInfo.UserName}",
        //                QRCodeData = $"{C_Config.Domain}/r/{userInfo.UserName}"
        //            };

        //            return new DefaultResponse
        //            {
        //                Status = true,
        //                Message = "Lấy thống kê thành công",
        //                Result = result
        //            };
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
        //    }
        //}

        //// ═══════════════════════════════════════════════════════════════
        //// GET TRANSACTIONS - Lịch sử giao dịch
        //// ═══════════════════════════════════════════════════════════════
        ///// <summary>
        ///// Lấy lịch sử giao dịch của user
        ///// </summary>
        //[HttpGet("[action]")]
        //public DefaultResponse GetTransactions(
        //    [FromHeader] string Authorization,
        //    [FromQuery] int page = 1,
        //    [FromQuery] int pageSize = 10)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(Authorization))
        //            return new DefaultResponse { Status = false, Message = "Token không được để trống." };

        //        var token = Authorization.Replace("Bearer ", "");
        //        var userInfo = C_User.GetUserByToken(token);

        //        if (userInfo == null)
        //            return new DefaultResponse { Status = false, Message = "Token không hợp lệ." };

        //        using (var db = DataEntities.Create(HttpContext))
        //        {
        //            var query = db.UserTransactions
        //                .Where(t => t.UserId == userInfo.UserId)
        //                .OrderByDescending(t => t.DateCreate);

        //            var totalCount = query.Count();
        //            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        //            var transactions = query
        //                .Skip((page - 1) * pageSize)
        //                .Take(pageSize)
        //                .ToList();

        //            var transactionResponses = transactions.Select(t =>
        //            {
        //                var incurredUser = db.AspNetUsers.FirstOrDefault(u => u.Id == t.UserIdIncurred);

        //                return new TransactionResponse
        //                {
        //                    Id = t.Id,
        //                    UserId = t.UserId,
        //                    UserIdIncurred = t.UserIdIncurred,
        //                    UserNameIncurred = incurredUser?.UserName,
        //                    TransactionType = t.TransactionType,
        //                    TransactionTypeName = GetTransactionTypeName(t.TransactionType),
        //                    WalletType = t.WalletType,
        //                    WalletTypeName = GetWalletTypeName(t.WalletType),
        //                    CommissionType = t.CommissionType,
        //                    Amount = t.Amount,
        //                    Fee = t.Fee,
        //                    NetPay = t.NetPay,
        //                    Code = t.Code,
        //                    Status = t.Status,
        //                    StatusText = t.Status == true ? "Hoàn thành" : "Chưa hoàn thành",
        //                    IsConfirm = t.IsConfirm,
        //                    DateCreate = t.DateCreate
        //                };
        //            }).ToList();

        //            var result = new TransactionListResponse
        //            {
        //                Transactions = transactionResponses,
        //                TotalCount = totalCount,
        //                Page = page,
        //                PageSize = pageSize,
        //                TotalPages = totalPages
        //            };

        //            return new DefaultResponse
        //            {
        //                Status = true,
        //                Message = "Lấy lịch sử giao dịch thành công",
        //                Result = result
        //            };
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
        //    }
        //}

        //// ═══════════════════════════════════════════════════════════════
        //// UPDATE PROFILE - Cập nhật thông tin
        //// ═══════════════════════════════════════════════════════════════
        ///// <summary>
        ///// Cập nhật thông tin cá nhân
        ///// </summary>
        //[HttpPost("[action]")]
        //public DefaultResponse UpdateProfile(
        //    [FromHeader] string Authorization,
        //    [FromForm] UpdateProfileRequest model)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(Authorization))
        //            return new DefaultResponse { Status = false, Message = "Token không được để trống." };

        //        var token = Authorization.Replace("Bearer ", "");
        //        var userInfo = C_User.GetUserByToken(token);

        //        if (userInfo == null)
        //            return new DefaultResponse { Status = false, Message = "Token không hợp lệ." };

        //        using (var db = DataEntities.Create(HttpContext))
        //        {
        //            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userInfo.UserId);
        //            if (user == null)
        //                return new DefaultResponse { Status = false, Message = "Không tìm thấy user." };

        //            // Update fields
        //            if (!string.IsNullOrEmpty(model.FullName))
        //                user.FullName = model.FullName;

        //            if (!string.IsNullOrEmpty(model.Email))
        //            {
        //                // Check email unique
        //                if (db.AspNetUsers.Any(u => u.Email == model.Email && u.Id != userInfo.UserId))
        //                    return new DefaultResponse { Status = false, Message = "Email đã được sử dụng." };
        //                user.Email = model.Email;
        //            }

        //            if (!string.IsNullOrEmpty(model.PhoneNumber))
        //            {
        //                // Check phone unique
        //                if (db.AspNetUsers.Any(u => u.PhoneNumber == model.PhoneNumber && u.Id != userInfo.UserId))
        //                    return new DefaultResponse { Status = false, Message = "Số điện thoại đã được sử dụng." };
        //                user.PhoneNumber = model.PhoneNumber;
        //            }

        //            user.UpdatedDate = DateTime.Now;
        //            db.SaveChanges();

        //            return new DefaultResponse
        //            {
        //                Status = true,
        //                Message = "Cập nhật thông tin thành công"
        //            };
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
        //    }
        //}

        //// ═══════════════════════════════════════════════════════════════
        //// CHANGE PASSWORD - Đổi mật khẩu
        //// ═══════════════════════════════════════════════════════════════
        ///// <summary>
        ///// Đổi mật khẩu
        ///// </summary>
        //[HttpPost("[action]")]
        //public DefaultResponse ChangePassword(
        //    [FromHeader] string Authorization,
        //    [FromForm] ChangePasswordRequest model)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(Authorization))
        //            return new DefaultResponse { Status = false, Message = "Token không được để trống." };

        //        var token = Authorization.Replace("Bearer ", "");
        //        var userInfo = C_User.GetUserByToken(token);

        //        if (userInfo == null)
        //            return new DefaultResponse { Status = false, Message = "Token không hợp lệ." };

        //        if (string.IsNullOrEmpty(model.CurrentPassword))
        //            return new DefaultResponse { Status = false, Message = "Mật khẩu hiện tại không được để trống." };

        //        if (string.IsNullOrEmpty(model.NewPassword))
        //            return new DefaultResponse { Status = false, Message = "Mật khẩu mới không được để trống." };

        //        if (model.NewPassword != model.ConfirmNewPassword)
        //            return new DefaultResponse { Status = false, Message = "Mật khẩu xác nhận không khớp." };

        //        using (var db = DataEntities.Create(HttpContext))
        //        {
        //            var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userInfo.UserId);
        //            if (user == null)
        //                return new DefaultResponse { Status = false, Message = "Không tìm thấy user." };

        //            // Verify current password
        //            var hasher = new PasswordHasher<string>();
        //            var verifyResult = hasher.VerifyHashedPassword(user.UserName, user.PasswordHash, model.CurrentPassword);

        //            if (verifyResult == PasswordVerificationResult.Failed)
        //                return new DefaultResponse { Status = false, Message = "Mật khẩu hiện tại không đúng." };

        //            // Hash new password
        //            user.PasswordHash = hasher.HashPassword(user.UserName, model.NewPassword);
        //            user.DateUpdate = DateTime.Now;
        //            db.SaveChanges();

        //            return new DefaultResponse
        //            {
        //                Status = true,
        //                Message = "Đổi mật khẩu thành công"
        //            };
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
        //    }
        //}

        // ═══════════════════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════════════════

        private string GetTransactionTypeName(int type)
        {
            // TODO: Define transaction types in Enum
            return Enum_TransactionType.Label[type];
        }

        private string GetWalletTypeName(int type)
        {
            return Enum_WalletType.Label[type];
        }
    }
}
