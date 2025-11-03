using Core;
using Core.Models.Request;
using Core.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // CREATE ORDER - Tạo đơn hàng từ giỏ
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Tạo đơn hàng từ giỏ hàng
        /// </summary>
        [HttpPost("CreateOrder")]
        public DefaultResponse CreateOrder(
            [FromHeader] string Authorization,
            [FromForm] CreateOrderRequest model)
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
                if (string.IsNullOrEmpty(model.CartType))
                    return new DefaultResponse { Status = false, Message = "CartType không được để trống." };

                if (model.CartType != "tragop" && model.CartType != "doidiem" && model.CartType != "giasi")
                    return new DefaultResponse { Status = false, Message = "CartType chỉ được là: tragop, doidiem, giasi" };

                if (string.IsNullOrEmpty(model.CustomerName))
                    return new DefaultResponse { Status = false, Message = "Tên khách hàng không được để trống." };

                if (string.IsNullOrEmpty(model.CustomerPhone))
                    return new DefaultResponse { Status = false, Message = "Số điện thoại không được để trống." };

                if (string.IsNullOrEmpty(model.ShippingAddress))
                    return new DefaultResponse { Status = false, Message = "Địa chỉ giao hàng không được để trống." };

                // Validate installment info if tragop
                if (model.CartType == "tragop")
                {
                    if (!model.InstallmentMonths.HasValue || model.InstallmentMonths.Value <= 0)
                        return new DefaultResponse { Status = false, Message = "Số tháng trả góp không hợp lệ." };

                    if (!model.DownPaymentPercent.HasValue || model.DownPaymentPercent.Value < 0 || model.DownPaymentPercent.Value > 100)
                        return new DefaultResponse { Status = false, Message = "Phần trăm trả trước không hợp lệ." };
                }

                // Map CartType string to int
                int cartTypeInt = model.CartType == "tragop" ? Enum_CartType.TraGop :
                                  model.CartType == "doidiem" ? Enum_CartType.DoiDiem :
                                  Enum_CartType.GiaSi; // lỗi mặc định là giasi, dùng Enum ko đúng thì văng lỗi



                // Get cart items
                var cartItems = db.Cart
                    .Where(c => c.UserId == user.Id && c.CartType == cartTypeInt)
                        .ToList();

                if (!cartItems.Any())
                    return new DefaultResponse { Status = false, Message = "Giỏ hàng trống." };


                // Calculate totals
                decimal subTotal = cartItems.Sum(c => c.TotalPrice);
                decimal shippingFee = CalculateShipping(model.City, subTotal);
                decimal discount = 0; // TODO: Calculate discount
                decimal totalAmount = subTotal + shippingFee - discount;

                // Validate stock for all items
                foreach (var cartItem in cartItems)
                {
                    var product = db.Products.FirstOrDefault(p => p.ProductId == cartItem.ProductId);
                    if (product == null || product.StockQty < cartItem.Quantity)
                        return new DefaultResponse { Status = false, Message = $"Sản phẩm {cartItem.ProductName} không đủ hàng." };
                }

                // Generate invoice code
                var invoiceCode = $"INV{DateTime.Now:yyyyMMddHHmmss}";
                var now = DateTime.Now;
                var paid = Enum_PaidStatus.Unpaid; // Mặc định chưa thanh toán
                var paidAmount = 0m;
                if (model.PaymentMethod == Enum_PaymentMethod.Wallet)
                {
                    if (model.WalletType == null)
                        return new DefaultResponse { Status = false, Message = "Chưa chọn ví thanh toán." };
                    if (!Enum_WalletType.IsTraGop[model.WalletType.Value])
                        return new DefaultResponse { Status = false, Message = "Ví thanh toán không hợp lệ." };
                    var balance = C_UserBalance.GetBalance(db, user.Id, model.WalletType.Value);
                    if (balance < totalAmount)
                        return new DefaultResponse { Status = false, Message = "Số dư ví không đủ để thanh toán." };

                    // Trừ tiền trong ví
                    paidAmount = totalAmount; // Sửa lại theo chính sách thanh toán
                    // Ví dụ trả góp chỉ cần trả trước 40% thì sửa lại dòng trên thành:
                    //if(model.CartType == Enum_CartType.TraGop)
                    //{
                    //    paidAmount = totalAmount * (model.DownPaymentPercent.Value / 100);
                    //}
                    C_UserBalance.Add_UserBalance(db, user.Id, user.Id, Enum_TransactionType.TraGop, model.WalletType.Value, -paidAmount, 0, invoiceCode, now);
                    paid = Enum_PaidStatus.Paid; // Đã thanh toán
                }

                // Create invoice
                var invoice = new Invoices
                {
                    InvoiceCode = invoiceCode,
                    UserId = user.Id,
                    InvoiceType = model.CartType,
                    CustomerName = model.CustomerName,
                    CustomerPhone = model.CustomerPhone,
                    CustomerEmail = model.CustomerEmail,
                    ShippingAddress = model.ShippingAddress,
                    Ward = model.Ward,
                    District = model.District,
                    City = model.City,
                    SubTotal = subTotal,
                    ShippingFee = shippingFee,
                    Discount = discount,
                    TotalAmount = totalAmount,
                    PaymentMethod = model.PaymentMethod,
                    PaymentStatus = paid,
                    PaidAmount = paidAmount,
                    OrderStatus = "Pending",
                    CustomerNote = model.CustomerNote,
                    CreatedDate = DateTime.Now,
                    CreatedBy = user.Id
                };

                // Handle installment
                if (model.CartType == "tragop")
                {
                    var downPayment = totalAmount * (model.DownPaymentPercent.Value / 100);
                    var remainingAmount = totalAmount - downPayment;
                    var monthlyPayment = remainingAmount / model.InstallmentMonths.Value;

                    invoice.InstallmentMonths = model.InstallmentMonths.Value;
                    invoice.MonthlyPayment = monthlyPayment;
                    invoice.DownPayment = downPayment;
                    invoice.PaidAmount = downPayment; // Đã trả cọc
                }

                db.Invoices.Add(invoice);
                db.SaveChanges();

                // Create invoice products
                foreach (var cartItem in cartItems)
                {
                    var invoiceProduct = new InvoiceProducts
                    {
                        InvoiceId = invoice.InvoiceId,
                        ProductId = cartItem.ProductId,
                        ProductCode = cartItem.ProductCode,
                        ProductName = cartItem.ProductName,
                        ProductImage = cartItem.ProductImage,
                        Price = cartItem.Price,
                        Quantity = cartItem.Quantity,
                        TotalPrice = cartItem.TotalPrice,
                        SelectedAttributes = cartItem.SelectedAttributes,
                        CreatedDate = DateTime.Now
                    };

                    db.InvoiceProducts.Add(invoiceProduct);

                    // Update product stock
                    var product = db.Products.FirstOrDefault(p => p.ProductId == cartItem.ProductId);
                    if (product != null)
                    {
                        product.StockQty -= cartItem.Quantity;
                        product.SoldCount = (product.SoldCount ?? 0) + cartItem.Quantity;
                    }
                }

                // Create installment periods if tragop
                if (model.CartType == "tragop")
                {
                    var remainingAmount = invoice.TotalAmount - invoice.DownPayment.Value;
                    var monthlyPayment = invoice.MonthlyPayment.Value;

                    for (int i = 1; i <= invoice.InstallmentMonths.Value; i++)
                    {
                        var installment = new Installments
                        {
                            InvoiceId = invoice.InvoiceId,
                            UserId = user.Id,
                            InstallmentNumber = i,
                            TotalInstallments = invoice.InstallmentMonths.Value,
                            Amount = monthlyPayment,
                            LateFee = 0,
                            PaidAmount = 0,
                            DueDate = DateTime.Now.AddMonths(i),
                            Status = "Pending",
                            CreatedDate = DateTime.Now,
                            InvoiceCode = invoice.InvoiceCode,
                            TransactionCode = $"{invoice.InvoiceCode}_{i}" // Mã duy nhất để chạy hoa hồng
                        };

                        db.Installments.Add(installment);
                    }
                }

                // Clear cart
                db.Cart.RemoveRange(cartItems);

                db.SaveChanges();

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Tạo đơn hàng thành công",
                    Result = new
                    {
                        InvoiceId = invoice.InvoiceId,
                        InvoiceCode = invoice.InvoiceCode,
                        TotalAmount = invoice.TotalAmount,
                        DownPayment = invoice.DownPayment,
                        MonthlyPayment = invoice.MonthlyPayment
                    }
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // CALCULATE INSTALLMENT - Tính toán kỳ trả góp
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Tính toán các kỳ trả góp
        /// </summary>
        [HttpPost("CalculateInstallment")]
        public DefaultResponse CalculateInstallment([FromForm] CalculateInstallmentRequest model)
        {
            try
            {
                if (model.TotalAmount <= 0)
                    return new DefaultResponse { Status = false, Message = "Tổng tiền phải lớn hơn 0." };

                if (model.InstallmentMonths <= 0)
                    return new DefaultResponse { Status = false, Message = "Số tháng trả góp không hợp lệ." };

                if (model.DownPaymentPercent < 0 || model.DownPaymentPercent > 100)
                    return new DefaultResponse { Status = false, Message = "Phần trăm trả trước không hợp lệ." };

                var downPayment = model.TotalAmount * (model.DownPaymentPercent / 100);
                var remainingAmount = model.TotalAmount - downPayment;
                var monthlyPayment = remainingAmount / model.InstallmentMonths;

                var periods = new List<InstallmentPeriod>();
                for (int i = 1; i <= model.InstallmentMonths; i++)
                {
                    var dueDate = DateTime.Now.AddMonths(i);
                    periods.Add(new InstallmentPeriod
                    {
                        PeriodNumber = i,
                        Amount = monthlyPayment,
                        DueDate = dueDate,
                        DueDateText = dueDate.ToString("dd/MM/yyyy")
                    });
                }

                var result = new InstallmentCalculationResponse
                {
                    TotalAmount = model.TotalAmount,
                    InstallmentMonths = model.InstallmentMonths,
                    DownPaymentPercent = model.DownPaymentPercent,
                    DownPayment = downPayment,
                    RemainingAmount = remainingAmount,
                    MonthlyPayment = monthlyPayment,
                    Periods = periods
                };

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Tính toán trả góp thành công",
                    Result = result
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // VALIDATE CART - Kiểm tra giỏ hàng trước khi checkout
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Kiểm tra giỏ hàng trước khi checkout
        /// </summary>
        [HttpGet("ValidateCart")]
        public DefaultResponse ValidateCart(
            [FromHeader] string Authorization,
            [FromQuery] string cartType)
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

                // Map CartType string to int
                int cartTypeInt = cartType == "tragop" ? Enum_CartType.TraGop :
                                  cartType == "doidiem" ? Enum_CartType.DoiDiem :
                                  Enum_CartType.GiaSi;

                var cartItems = db.Cart
                    .Where(c => c.UserId == user.Id && c.CartType == cartTypeInt)
                        .ToList();

                var response = new CartValidationResponse
                {
                    IsValid = true
                };

                if (!cartItems.Any())
                {
                    response.IsValid = false;
                    response.Errors.Add("Giỏ hàng trống");
                    return new DefaultResponse { Status = false, Message = "Giỏ hàng trống", Result = response };
                }

                // Validate stock
                foreach (var item in cartItems)
                {
                    var product = db.Products.FirstOrDefault(p => p.ProductId == item.ProductId);
                    if (product == null)
                    {
                        response.IsValid = false;
                        response.Errors.Add($"Sản phẩm {item.ProductName} không tồn tại");
                    }
                    else if (!product.IsActive.HasValue || !product.IsActive.Value)
                    {
                        response.IsValid = false;
                        response.Errors.Add($"Sản phẩm {item.ProductName} không còn bán");
                    }
                    else if (product.StockQty < item.Quantity)
                    {
                        response.IsValid = false;
                        response.Errors.Add($"Sản phẩm {item.ProductName} chỉ còn {product.StockQty} {product.Unit}");
                    }
                    else if (product.StockQty <= 5)
                    {
                        response.Warnings.Add($"Sản phẩm {item.ProductName} sắp hết hàng (còn {product.StockQty} {product.Unit})");
                    }
                }

                // Calculate totals
                response.SubTotal = cartItems.Sum(c => c.TotalPrice);
                response.ShippingFee = 0; // Will be calculated when user provides address
                response.TotalAmount = response.SubTotal + response.ShippingFee;

                return new DefaultResponse
                {
                    Status = response.IsValid,
                    Message = response.IsValid ? "Giỏ hàng hợp lệ" : "Giỏ hàng có lỗi",
                    Result = response
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET SHIPPING FEE - Tính phí ship
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Tính phí ship dựa vào địa chỉ và tổng tiền
        /// </summary>
        [HttpPost("GetShippingFee")]
        public DefaultResponse GetShippingFee([FromForm] CalculateShippingRequest model)
        {
            try
            {
                var fee = CalculateShipping(model.City, model.TotalAmount);

                var result = new ShippingFeeResponse
                {
                    Fee = fee,
                    EstimatedDelivery = "2-3 ngày",
                    ShippingProvider = "Giao hàng nhanh"
                };

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Tính phí ship thành công",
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
        /// Tính phí ship (logic đơn giản)
        /// TODO: Integrate với API giao hàng thực tế
        /// </summary>
        private decimal CalculateShipping(string city, decimal totalAmount)
        {
            // Free ship nếu đơn >= 500k
            if (totalAmount >= 500000)
                return 0;

            // Phí ship theo khu vực
            var lowerCity = city?.ToLower() ?? "";

            if (lowerCity.Contains("hà nội") || lowerCity.Contains("hồ chí minh"))
                return 30000; // Nội thành
            else if (lowerCity.Contains("đà nẵng") || lowerCity.Contains("cần thơ") || lowerCity.Contains("hải phòng"))
                return 40000; // Thành phố lớn
            else
                return 50000; // Tỉnh xa
        }
    }
}

