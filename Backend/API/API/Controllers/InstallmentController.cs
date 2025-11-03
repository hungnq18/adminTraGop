using Core;
using Core.Models.Request;
using Core.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class InstallmentController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // GET BY INVOICE - Lấy các kỳ trả góp theo Invoice
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy tất cả các kỳ trả góp của một hóa đơn
        /// </summary>
        [HttpGet("GetByInvoice/{invoiceId}")]
        public DefaultResponse GetByInvoice(
            [FromHeader] string Authorization,
            int invoiceId)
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

                // Check if invoice belongs to user
                var invoice = db.Invoices.FirstOrDefault(i => i.InvoiceId == invoiceId && i.UserId == user.Id);
                if (invoice == null)
                    return new DefaultResponse { Status = false, Message = "Không tìm thấy hóa đơn." };

                var installments = db.Installments
                    .Where(i => i.InvoiceId == invoiceId)
                    .OrderBy(i => i.InstallmentNumber)
                    .ToList();

                var installmentResponses = installments.Select(i => MapToInstallmentResponse(i, db)).ToList();

                // Calculate summary
                var summary = new InstallmentListResponse
                {
                    Installments = installmentResponses,
                    TotalCount = installmentResponses.Count,
                    Page = 1,
                    PageSize = installmentResponses.Count,
                    TotalPages = 1,
                    TotalAmount = installmentResponses.Sum(i => i.Amount),
                    TotalPaid = installmentResponses.Sum(i => i.PaidAmount),
                    TotalRemaining = installmentResponses.Sum(i => i.RemainingAmount),
                    PendingCount = installmentResponses.Count(i => i.Status == "Pending"),
                    PaidCount = installmentResponses.Count(i => i.Status == "Paid"),
                    OverdueCount = installmentResponses.Count(i => i.Status == "Overdue" || i.Status == "Late")
                };

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy danh sách kỳ trả góp thành công",
                    Result = summary
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET BY USER - Lấy tất cả kỳ trả góp của user
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy tất cả kỳ trả góp của user (có filter theo status)
        /// </summary>
        [HttpGet("GetByUser")]
        public DefaultResponse GetByUser(
            [FromHeader] string Authorization,
            [FromQuery] string status = null,  // Pending, Paid, Late, Overdue
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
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

                var query = db.Installments.Where(i => i.UserId == user.Id);

                // Filter by status
                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(i => i.Status == status);
                }

                // Order by DueDate (oldest first)
                query = query.OrderBy(i => i.DueDate);

                var totalCount = query.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var installments = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var installmentResponses = installments.Select(i => MapToInstallmentResponse(i, db)).ToList();

                var result = new InstallmentListResponse
                {
                    Installments = installmentResponses,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = totalPages,
                    TotalAmount = installmentResponses.Sum(i => i.Amount),
                    TotalPaid = installmentResponses.Sum(i => i.PaidAmount),
                    TotalRemaining = installmentResponses.Sum(i => i.RemainingAmount),
                    PendingCount = installmentResponses.Count(i => i.Status == "Pending"),
                    PaidCount = installmentResponses.Count(i => i.Status == "Paid"),
                    OverdueCount = installmentResponses.Count(i => i.Status == "Overdue" || i.Status == "Late")
                };

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy danh sách kỳ trả góp thành công",
                    Result = result
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET OVERDUE - Lấy các kỳ quá hạn
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy các kỳ trả góp quá hạn của user
        /// </summary>
        [HttpGet("GetOverdue")]
        public DefaultResponse GetOverdue(
            [FromHeader] string Authorization,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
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

                var now = DateTime.Now;

                var query = db.Installments
                    .Where(i => i.UserId == user.Id 
                        && i.Status != "Paid" 
                        && i.DueDate < now)
                    .OrderBy(i => i.DueDate);

                var totalCount = query.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var installments = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var installmentResponses = installments.Select(i => MapToInstallmentResponse(i, db)).ToList();

                var result = new InstallmentListResponse
                {
                    Installments = installmentResponses,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = totalPages,
                    TotalAmount = installmentResponses.Sum(i => i.Amount),
                    TotalPaid = installmentResponses.Sum(i => i.PaidAmount),
                    TotalRemaining = installmentResponses.Sum(i => i.RemainingAmount),
                    OverdueCount = totalCount
                };

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy danh sách kỳ quá hạn thành công",
                    Result = result
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // PAY - Thanh toán kỳ trả góp
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Thanh toán một kỳ trả góp
        /// </summary>
        [HttpPost("Pay")]
        public DefaultResponse Pay(
            [FromHeader] string Authorization,
            [FromForm] PayInstallmentRequest model)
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

                if (model.Amount <= 0)
                    return new DefaultResponse { Status = false, Message = "Số tiền thanh toán phải lớn hơn 0." };

                var installment = db.Installments.FirstOrDefault(i => 
                    i.InstallmentId == model.InstallmentId && 
                    i.UserId == user.Id);

                if (installment == null)
                    return new DefaultResponse { Status = false, Message = "Không tìm thấy kỳ trả góp." };

                if (installment.Status == "Paid")
                    return new DefaultResponse { Status = false, Message = "Kỳ trả góp này đã được thanh toán." };

                // Calculate remaining amount
                var remainingAmount = installment.Amount + (installment.LateFee ?? 0) - (installment.PaidAmount ?? 0);

                if (model.Amount > remainingAmount)
                    return new DefaultResponse { Status = false, Message = $"Số tiền thanh toán vượt quá số tiền còn lại ({remainingAmount:N0}đ)." };

                // Update installment
                installment.PaidAmount = (installment.PaidAmount ?? 0) + model.Amount;
                installment.PaymentMethod = model.PaymentMethod;
                installment.Note = model.Note;
                installment.UpdatedDate = DateTime.Now;

                // Check if fully paid
                if (installment.PaidAmount >= (installment.Amount + (installment.LateFee ?? 0)))
                {
                    installment.Status = "Paid";
                    installment.PaidDate = DateTime.Now;
                }

                // TODO: Create transaction record in UserTransactions
                // TODO: Update UserBalances

                db.SaveChanges();

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Thanh toán kỳ trả góp thành công",
                    Result = MapToInstallmentResponse(installment, db)
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Map Installment entity sang InstallmentResponse
        /// </summary>
        private InstallmentResponse MapToInstallmentResponse(Installments installment, DataEntities db)
        {
            var invoice = db.Invoices.FirstOrDefault(i => i.InvoiceId == installment.InvoiceId);
            var now = DateTime.Now;
            var daysOverdue = installment.DueDate < now ? (int)(now - installment.DueDate).TotalDays : 0;

            // Auto update status based on due date
            var status = installment.Status;
            if (status != "Paid" && daysOverdue > 0)
            {
                status = daysOverdue > 7 ? "Overdue" : "Late";
            }

            var remainingAmount = installment.Amount + (installment.LateFee ?? 0) - (installment.PaidAmount ?? 0);

            return new InstallmentResponse
            {
                InstallmentId = installment.InstallmentId,
                InvoiceId = installment.InvoiceId,
                InvoiceCode = invoice?.InvoiceCode,
                UserId = installment.UserId,
                InstallmentNumber = installment.InstallmentNumber,
                TotalInstallments = installment.TotalInstallments,
                InstallmentText = $"Kỳ {installment.InstallmentNumber}/{installment.TotalInstallments}",
                Amount = installment.Amount,
                LateFee = installment.LateFee ?? 0,
                PaidAmount = installment.PaidAmount ?? 0,
                RemainingAmount = remainingAmount,
                DueDate = installment.DueDate,
                PaidDate = installment.PaidDate,
                DaysOverdue = daysOverdue,
                Status = status,
                StatusText = GetStatusText(status),
                PaymentMethod = installment.PaymentMethod,
                TransactionRef = installment.TransactionRef,
                Note = installment.Note,
                CreatedDate = installment.CreatedDate ?? DateTime.Now,
                UpdatedDate = installment.UpdatedDate
            };
        }

        private string GetStatusText(string status)
        {
            return status switch
            {
                "Pending" => "Chờ thanh toán",
                "Paid" => "Đã thanh toán",
                "Late" => "Trễ hạn",
                "Overdue" => "Quá hạn",
                _ => "Không xác định"
            };
        }
    }
}

