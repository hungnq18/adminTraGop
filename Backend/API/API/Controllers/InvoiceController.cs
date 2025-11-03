using Core;
using Core.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // GET BY USER - Lấy đơn hàng của user
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy danh sách hóa đơn của user (có lọc theo type: tragop, doidiem, giasi)
        /// </summary>
        [HttpGet("GetByUser")]
        public DefaultResponse GetByUser(
            [FromHeader] string Authorization,
            [FromQuery] string invoiceType = null,  // tragop, doidiem, giasi
            [FromQuery] string orderStatus = null,
            [FromQuery] string paymentStatus = null,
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
                var query = db.Invoices.Where(i => i.UserId == user.Id);

                    // Filter by invoice type (tragop, doidiem, giasi)
                    if (!string.IsNullOrEmpty(invoiceType))
                    {
                        query = query.Where(i => i.InvoiceType == invoiceType);
                    }

                    // Filter by order status
                    if (!string.IsNullOrEmpty(orderStatus))
                    {
                        query = query.Where(i => i.OrderStatus == orderStatus);
                    }

                    // Filter by payment status
                    if (!string.IsNullOrEmpty(paymentStatus))
                    {
                        query = query.Where(i => i.PaymentStatus == paymentStatus);
                    }

                    // Order by newest first
                    query = query.OrderByDescending(i => i.CreatedDate);

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    var invoices = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var invoiceResponses = invoices.Select(i => MapToInvoiceResponse(i, db, includeProducts: false)).ToList();

                    var result = new InvoiceListResponse
                    {
                        Invoices = invoiceResponses,
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        TotalPages = totalPages,
                        InvoiceType = invoiceType,
                        OrderStatus = orderStatus,
                        PaymentStatus = paymentStatus
                    };

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy danh sách hóa đơn thành công",
                    Result = result
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET BY ID - Chi tiết hóa đơn
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy chi tiết hóa đơn theo ID (bao gồm danh sách sản phẩm)
        /// </summary>
        [HttpGet("GetById/{id}")]
        public DefaultResponse GetById(
            [FromHeader] string Authorization,
            int id)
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
                var invoice = db.Invoices.FirstOrDefault(i => i.InvoiceId == id && i.UserId == user.Id);

                    if (invoice == null)
                        return new DefaultResponse { Status = false, Message = "Không tìm thấy hóa đơn." };

                    var response = MapToInvoiceResponse(invoice, db, includeProducts: true);

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy chi tiết hóa đơn thành công",
                    Result = response
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET ALL (ADMIN) - Lấy tất cả hóa đơn
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy tất cả hóa đơn (dành cho admin)
        /// </summary>
        [HttpGet("GetAll")]
        public DefaultResponse GetAll(
            [FromQuery] string invoiceType = null,
            [FromQuery] string orderStatus = null,
            [FromQuery] string paymentStatus = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var query = db.Invoices.AsQueryable();

                    // Filter by invoice type
                    if (!string.IsNullOrEmpty(invoiceType))
                    {
                        query = query.Where(i => i.InvoiceType == invoiceType);
                    }

                    // Filter by order status
                    if (!string.IsNullOrEmpty(orderStatus))
                    {
                        query = query.Where(i => i.OrderStatus == orderStatus);
                    }

                    // Filter by payment status
                    if (!string.IsNullOrEmpty(paymentStatus))
                    {
                        query = query.Where(i => i.PaymentStatus == paymentStatus);
                    }

                    query = query.OrderByDescending(i => i.CreatedDate);

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    var invoices = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var invoiceResponses = invoices.Select(i => MapToInvoiceResponse(i, db, includeProducts: false)).ToList();

                    var result = new InvoiceListResponse
                    {
                        Invoices = invoiceResponses,
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        TotalPages = totalPages,
                        InvoiceType = invoiceType,
                        OrderStatus = orderStatus,
                        PaymentStatus = paymentStatus
                    };

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy danh sách hóa đơn thành công",
                    Result = result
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
        /// Map Invoice entity sang InvoiceResponse
        /// </summary>
        private InvoiceResponse MapToInvoiceResponse(Invoices invoice, DataEntities db, bool includeProducts = false)
        {
            var response = new InvoiceResponse
            {
                InvoiceId = invoice.InvoiceId,
                InvoiceCode = invoice.InvoiceCode,
                UserId = invoice.UserId,
                InvoiceType = invoice.InvoiceType,
                InvoiceTypeName = GetInvoiceTypeName(invoice.InvoiceType),
                CustomerName = invoice.CustomerName,
                CustomerPhone = invoice.CustomerPhone,
                CustomerEmail = invoice.CustomerEmail,
                ShippingAddress = invoice.ShippingAddress,
                Ward = invoice.Ward,
                District = invoice.District,
                City = invoice.City,
                FullAddress = BuildFullAddress(invoice),
                SubTotal = invoice.SubTotal,
                ShippingFee = invoice.ShippingFee ?? 0,
                Discount = invoice.Discount ?? 0,
                TotalAmount = invoice.TotalAmount,
                InstallmentMonths = invoice.InstallmentMonths,
                MonthlyPayment = invoice.MonthlyPayment,
                DownPayment = invoice.DownPayment,
                PointsUsed = invoice.PointsUsed,
                PaymentMethod = invoice.PaymentMethod,
                PaymentStatus = invoice.PaymentStatus,
                PaymentStatusText = GetPaymentStatusText(invoice.PaymentStatus),
                PaidAmount = invoice.PaidAmount ?? 0,
                OrderStatus = invoice.OrderStatus,
                OrderStatusText = GetOrderStatusText(invoice.OrderStatus),
                ShippingProvider = invoice.ShippingProvider,
                TrackingNumber = invoice.TrackingNumber,
                ShippedDate = invoice.ShippedDate,
                DeliveredDate = invoice.DeliveredDate,
                CustomerNote = invoice.CustomerNote,
                AdminNote = invoice.AdminNote,
                CreatedDate = invoice.CreatedDate ?? DateTime.Now,
                UpdatedDate = invoice.UpdatedDate,
                CreatedBy = invoice.CreatedBy,
                UpdatedBy = invoice.UpdatedBy
            };

            // Include products if requested
            if (includeProducts)
            {
                var products = db.InvoiceProducts
                    .Where(ip => ip.InvoiceId == invoice.InvoiceId)
                    .ToList();

                response.Products = products.Select(p => new InvoiceProductResponse
                {
                    InvoiceProductId = p.InvoiceProductId,
                    InvoiceId = p.InvoiceId,
                    ProductId = p.ProductId,
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    ProductImage = p.ProductImage,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    TotalPrice = p.TotalPrice,
                    SelectedAttributes = p.SelectedAttributes,
                    PointsUsed = p.PointsUsed,
                    CreatedDate = p.CreatedDate ?? DateTime.Now
                }).ToList();
            }

            return response;
        }

        private string GetInvoiceTypeName(string type)
        {
            return type?.ToLower() switch
            {
                "tragop" => "Trả góp",
                "doidiem" => "Đổi điểm",
                "giasi" => "Giá sỉ",
                _ => "Khác"
            };
        }

        private string GetPaymentStatusText(string status)
        {
            return status switch
            {
                "Pending" => "Chờ thanh toán",
                "Paid" => "Đã thanh toán",
                "Partial" => "Thanh toán một phần",
                "Failed" => "Thanh toán thất bại",
                _ => "Không xác định"
            };
        }

        private string GetOrderStatusText(string status)
        {
            return status switch
            {
                "Pending" => "Chờ xác nhận",
                "Confirmed" => "Đã xác nhận",
                "Shipping" => "Đang giao hàng",
                "Delivered" => "Đã giao hàng",
                "Completed" => "Hoàn thành",
                "Cancelled" => "Đã hủy",
                _ => "Không xác định"
            };
        }

        private string BuildFullAddress(Invoices invoice)
        {
            var parts = new List<string>();
            
            if (!string.IsNullOrEmpty(invoice.ShippingAddress))
                parts.Add(invoice.ShippingAddress);
            if (!string.IsNullOrEmpty(invoice.Ward))
                parts.Add(invoice.Ward);
            if (!string.IsNullOrEmpty(invoice.District))
                parts.Add(invoice.District);
            if (!string.IsNullOrEmpty(invoice.City))
                parts.Add(invoice.City);

            return string.Join(", ", parts);
        }
    }
}

