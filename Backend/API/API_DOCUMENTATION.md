# API DOCUMENTATION - UTOTRAGOP

> **Tài liệu này dành cho Developer hiểu nhanh toàn bộ API Backend**  
> **Last Updated:** 2025-10-15 (Updated with Commission System & Installment Calculation)

---

## 📌 THÔNG TIN CƠ BẢN

### Tech Stack
- **Framework:** ASP.NET Core 9.0 Web API
- **ORM:** Entity Framework 6 (Database First)
- **Database:** SQL Server
- **Authentication:** JWT Bearer Token
- **Documentation:** Swagger/OpenAPI

### Database Connection
```
Server: 52.206.202.113,2222
Database: UTOTraGop
Username: sa
Password: 07122005Ab (trong C_Config.cs)
```

---

## 🏗️ CẤU TRÚC PROJECT

```
Backend/API/
├── API/                          # Web API Project (.NET 9)
│   ├── Controllers/             # 12 Controllers
│   ├── Program.cs              # Entry point
│   ├── Startup.cs              # Config services & middleware
│   ├── HttpContextExtensions.cs # Helper: check localhost
│   └── RawJsonBodyInputFormatter.cs # Custom formatter
│
└── Core/                        # Class Library (.NET 4.8)
    ├── Entities/               # EF Generated Models (18 tables)
    ├── Models/
    │   ├── Request/           # Request DTOs
    │   └── Response/          # Response DTOs
    ├── DataEntities.cs        # DbContext + Load Balancing
    ├── C_Config.cs            # Global Config
    ├── C_User.cs              # User từ JWT
    ├── C_UserBalance.cs       # Quản lý ví & giao dịch
    ├── C_Commission.cs        # Hệ thống hoa hồng tự động
    ├── Tool.cs                # JWT, Email, Random
    └── Enum.cs                # 7 Enum classes
```

---

## 🔐 AUTHENTICATION

### JWT Token
- **Key:** `895B58E4-EADC-4492-9493-6106256439EE`
- **Expires:** Khi tạo token
- **Claims:** `nameid` = UserId

### Cách sử dụng
```http
Authorization: Bearer {token}
```

### Helper
```csharp
// Lấy thông tin user từ token
var userInfo = C_User.GetUserByToken(db, token);
if (!userInfo.Status) return Error();
var user = userInfo.Result; // UserInfo object
```

---

## 🗄️ DATABASE

### 18 Tables
1. **AspNetUsers** - User accounts + Referral + Office System
2. **AspNetRoles** - Roles
3. **Products** - Sản phẩm (3 loại: Trả góp, Đổi điểm, Giá sỉ)
4. **ProductCategories** - Danh mục (Node Pattern)
5. **Cart** - Giỏ hàng
6. **Invoices** - Đơn hàng + Payment info
7. **InvoiceProducts** - Chi tiết đơn hàng
8. **Installments** - Các kỳ trả góp + Transaction code
9. **UserBalances** - Số dư ví (3 loại)
10. **UserTransactions** - Lịch sử giao dịch + Commission
11. **UserKYC** - Xác minh danh tính
12. **UserLoginHistory** - Lịch sử đăng nhập
13. **Banners** - Banner quảng cáo
14. **Configs** - Cấu hình hệ thống
15. **AspNetUserClaims** - Claims
16. **AspNetUserLogins** - External logins
17. **AspNetUserTokens** - Tokens
18. **sysdiagrams** - Database diagrams

### Node Pattern (Hierarchical Data)
```sql
-- ProductCategories & AspNetUsers (Referral)
CategoryNode: "/1/", "/1/3/", "/1/3/5/"
SponsorNode: "/root/", "/root/user1/", "/root/user1/user2/"

-- Office System
OfficeNode: "/office1/", "/office1/office2/"
```

---

## 🎯 ENUMS

### 1. CartType / InvoiceType
```csharp
Enum_CartType.TraGop = 0    // Trả góp
Enum_CartType.DoiDiem = 1   // Đổi điểm
Enum_CartType.GiaSi = 2     // Giá sỉ
```

### 2. WalletType
```csharp
Enum_WalletType.ViTienMat = 0   // Ví tiền mặt
Enum_WalletType.ViMuaHang = 1   // Ví mua hàng (hoàn tiền)
Enum_WalletType.ViDiem = 2      // Ví điểm

// Permissions
IsNapTien:     [true, false, false]  // Chỉ ViTienMat cho phép nạp
IsRutTien:     [true, false, false]  // Chỉ ViTienMat cho phép rút
IsChuyenTien:  [true, false, false]  // Chỉ ViTienMat cho phép chuyển
IsMuaHang:     [true, true, true]    // Tất cả đều mua được
IsTraGop:      [true, false, false]  // Chỉ ViTienMat trả góp được
```

### 3. TransactionType
```csharp
Enum_TransactionType.NapTien = 0      // Nạp tiền
Enum_TransactionType.RutTien = 1      // Rút tiền
Enum_TransactionType.ChuyenTien = 2   // Chuyển tiền
Enum_TransactionType.HoaHong = 3      // Hoa hồng
Enum_TransactionType.TraGop = 4       // Trả góp
```

### 4. PaymentMethod ⭐ NEW
```csharp
Enum_PaymentMethod.COD = 0      // Thanh toán khi nhận hàng
Enum_PaymentMethod.Banking = 1  // Chuyển khoản ngân hàng
Enum_PaymentMethod.Wallet = 2   // Thanh toán qua ví
```

### 5. PaidStatus ⭐ NEW
```csharp
Enum_PaidStatus.Unpaid = 0   // Chưa thanh toán
Enum_PaidStatus.Paid = 1     // Đã thanh toán
```

### 6. CommissionType ⭐ NEW
```csharp
Enum_CommissionType.HoanTien = 0              // Hoàn tiền 100%
Enum_CommissionType.GioiThieu = 1             // Hoa hồng giới thiệu 20%
Enum_CommissionType.VanPhong = 2              // Hoa hồng văn phòng 10%
Enum_CommissionType.VanPhongGioiThieu = 3     // Giới thiệu văn phòng 10%
Enum_CommissionType.QuanLy = 4                // Hoa hồng quản lý 10%
```

### 7. Database
```csharp
Enum_Database.Main = 0
Label = ["UTOTraGop"]
```

---

## 🔧 HELPER CLASSES

### 1. DataEntities
```csharp
// Kết nối database với load balancing
using var db = !HttpContext.IsLocal() 
    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
    : new DataEntities();
```

### 2. C_User
```csharp
// Lấy thông tin user từ JWT token
var userInfo = C_User.GetUserByToken(db, token);
if (!userInfo.Status) 
    return new DefaultResponse { Status = false, Message = userInfo.Message };
var user = userInfo.Result; // UserInfo: Id, Username, Email, FullName...
```

### 3. C_UserBalance ⭐ NEW
```csharp
// Lấy số dư ví
decimal balance = C_UserBalance.GetBalance(db, userId, walletType);

// Thêm giao dịch (tự động tạo transaction + cập nhật balance)
C_UserBalance.Add_UserBalance(
    db, 
    userId,                          // User nhận tiền
    userIdIncurred,                  // User gây ra transaction
    Enum_TransactionType.HoaHong,   // Loại giao dịch
    Enum_WalletType.ViMuaHang,      // Loại ví
    amount,                          // Số tiền
    fee,                             // Phí
    code,                            // Mã đơn hàng/kỳ
    DateTime.Now,                    // Thời gian
    typeCommission: Enum_CommissionType.HoanTien  // Loại hoa hồng
);
```

### 4. C_Commission ⭐ NEW - HỆ THỐNG HOA HỒNG TỰ ĐỘNG

```csharp
// Gọi khi user thanh toán kỳ trả góp
// Tự động chạy 5 loại hoa hồng
Task.Run(() => C_Commission.Add_CommissionTraGop(db, installment));

// 5 Loại hoa hồng:
// 1. RefundBonus: 100% vào Ví mua hàng (cho user mua hàng)
// 2. ReferralBonus: 20% vào Ví tiền mặt (cho người giới thiệu)
// 3. OfficeBonus: 10% vào Ví tiền mặt (cho văn phòng)
// 4. OfficeReferralBonus: 10% vào Ví tiền mặt (cho người giới thiệu văn phòng)
// 5. OfficeManageBonus: 10% của #4 (cho quản lý văn phòng)
```

### 5. Tool
```csharp
// JWT
Tool.EnJwtToken(claims, DateTime.Now.AddDays(30));
Tool.DeJwtToken(token);

// Email
Tool.SendMail("Title", "Body HTML", "email@test.com", params);

// Random
Tool.GetRandomString(8);  // "A3K9M2PQ"
Tool.GetRandomNumber(6);  // "582941"
```

---

## 💰 HỆ THỐNG HOA HỒNG TỰ ĐỘNG

### Cơ chế hoạt động

Khi user thanh toán 1 kỳ trả góp → Tự động chạy 5 loại hoa hồng:

> **⚠️ LƯU Ý QUAN TRỌNG:** Hoa hồng chỉ tính trên **số tiền trả góp mỗi kỳ**, KHÔNG bao gồm phần trả trước (down payment).

**Ví dụ:**
```
Đơn hàng: 25,500,000đ
├─> Trả trước 40%: 10,200,000đ ❌ KHÔNG có hoa hồng
└─> Trả góp 12 tháng: 15,300,000đ
    └─> Mỗi kỳ: 1,275,000đ ✅ CÓ hoa hồng

Khi user trả kỳ thứ 1: 1,275,000đ
│
├─> 1. HOÀN TIỀN 100%
│   └─> User: +1,275,000đ → Ví mua hàng
│
├─> 2. HOA HỒNG GIỚI THIỆU 20%
│   └─> Sponsor: +255,000đ → Ví tiền mặt
│
└─> 3. HỆ THỐNG VĂN PHÒNG (nếu có)
    ├─> Office: +127,500đ → Ví tiền mặt (10%)
    ├─> Office Sponsor: +127,500đ → Ví tiền mặt (10%)
    └─> Office Manager: +12,750đ → Ví tiền mặt (10% của #4)
```

### Chi tiết từng loại

#### 1. RefundBonus (100%)
```csharp
// Hoàn lại 100% số tiền trả góp vào Ví mua hàng
Người nhận: Chính user trả góp
Số tiền: 100% × PaidAmount (CHỈ SỐ TIỀN KỲ ĐÓ, không tính trả trước)
Ví: ViMuaHang
Mục đích: Khuyến khích người dùng mua sắm tiếp

Ví dụ: User trả kỳ 1 = 1,275,000đ → Nhận 1,275,000đ vào ViMuaHang
```

#### 2. ReferralBonus (20%)
```csharp
// Hoa hồng giới thiệu
Người nhận: user.SponsorId (người giới thiệu)
Số tiền: 20% × PaidAmount (CHỈ SỐ TIỀN KỲ ĐÓ, không tính trả trước)
Ví: ViTienMat
Điều kiện: User phải có SponsorId

Ví dụ: User trả kỳ 1 = 1,275,000đ → Sponsor nhận 255,000đ (20%)
```

#### 3. OfficeBonus (10%)
```csharp
// Hoa hồng văn phòng
Người nhận: invoice.OfficeId
Số tiền: 10% × PaidAmount (CHỈ SỐ TIỀN KỲ ĐÓ, không tính trả trước)
Ví: ViTienMat
Điều kiện: Invoice phải có OfficeId và IsOffice = true

Ví dụ: User trả kỳ 1 = 1,275,000đ → Office nhận 127,500đ (10%)
```

#### 4. OfficeReferralBonus (10%)
```csharp
// Hoa hồng giới thiệu văn phòng
Người nhận: office.OfficeSponsorId
Số tiền: 10% × PaidAmount (CHỈ SỐ TIỀN KỲ ĐÓ, không tính trả trước)
Ví: ViTienMat
Điều kiện: Office phải có OfficeSponsorId

Ví dụ: User trả kỳ 1 = 1,275,000đ → Office Sponsor nhận 127,500đ (10%)
```

#### 5. OfficeManageBonus (10% của #4)
```csharp
// Hoa hồng quản lý
Người nhận: officeSponsor.OfficeSponsorId
Số tiền: 10% × OfficeReferralBonus (10% của 10% kỳ đó = 1% kỳ đó)
Ví: ViTienMat
Điều kiện: Office sponsor phải có sponsor

Ví dụ: User trả kỳ 1 = 1,275,000đ → Office Manager nhận 12,750đ (10% của 127,500đ)
```

### ⚠️ Tóm tắt cơ sở tính hoa hồng

**QUAN TRỌNG:** Hoa hồng CHỈ tính trên số tiền trả góp mỗi kỳ, KHÔNG tính trên trả trước.

| Khoản | Số tiền | Có hoa hồng? |
|-------|---------|--------------|
| Trả trước (Down Payment) | 10,200,000đ | ❌ KHÔNG |
| Trả góp - Kỳ 1 | 1,275,000đ | ✅ CÓ |
| Trả góp - Kỳ 2 | 1,275,000đ | ✅ CÓ |
| ... | ... | ✅ CÓ |
| Trả góp - Kỳ 12 | 1,275,000đ | ✅ CÓ |

**Công thức:**
```csharp
// ✅ ĐÚNG
var bonus = installment.PaidAmount * percent;

// ❌ SAI
var bonus = invoice.TotalAmount * percent;
var bonus = invoice.DownPayment * percent;
```

**Tổng hoa hồng cho 1 đơn hàng 25,500,000đ (trả trước 40%):**
```
RefundBonus:           15,300,000đ (100% × phần trả góp)
ReferralBonus:          3,060,000đ ( 20% × phần trả góp)
OfficeBonus:            1,530,000đ ( 10% × phần trả góp)
OfficeReferralBonus:    1,530,000đ ( 10% × phần trả góp)
OfficeManageBonus:        153,000đ (  1% × phần trả góp)
──────────────────────────────────────────────────
TỔNG:                  21,573,000đ

⚠️ Base = 15,300,000đ (phần trả góp), KHÔNG phải 25,500,000đ (tổng đơn)
```

### TransactionCode - Key cho hoa hồng

```csharp
// Mỗi kỳ trả góp có TransactionCode duy nhất
TransactionCode = $"{InvoiceCode}_{InstallmentNumber}"
// Ví dụ: "INV20251015001_1", "INV20251015001_2"...

// Dùng để:
// 1. Tránh chạy trùng hoa hồng
// 2. Tracking từng kỳ
// 3. Audit trail
```

---

## 📡 API ENDPOINTS

### ✅ 1. UserController
**Base:** `/User`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| POST | `/Login` | ❌ | Đăng nhập → JWT token |
| POST | `/Register` | ❌ | Đăng ký (có referral) |
| GET | `/GetProfile` | ✅ | Thông tin user |
| GET | `/GetBalance` | ✅ | Số dư 3 ví |

**Request/Response:**
```json
// POST /Login
{
  "username": "user",
  "password": "pass",
  "rememberMe": false
}
→ { "status": true, "result": "jwt_token..." }

// POST /Register
{
  "username": "newuser",
  "email": "email@test.com",
  "password": "pass",
  "confirmPassword": "pass",
  "fullName": "Name",
  "phoneNumber": "0123456789",
  "sponsor": "root"  // Username người giới thiệu
}
```

---

### ✅ 2. ProductController
**Base:** `/Product`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| GET | `/GetAll` | ❌ | Tất cả sản phẩm (phân trang) |
| GET | `/GetById/{id}` | ❌ | Chi tiết sản phẩm |
| GET | `/GetByCategory/{catId}` | ❌ | Lọc theo danh mục (Node) |
| GET | `/GetInstallment` | ❌ | Sản phẩm trả góp |
| GET | `/GetPointsExchange` | ❌ | Sản phẩm đổi điểm |
| GET | `/GetWholesale` | ❌ | Sản phẩm giá sỉ |
| GET | `/GetFeatured` | ❌ | Sản phẩm nổi bật |
| GET | `/GetHot` | ❌ | Sản phẩm hot |
| GET | `/GetNew` | ❌ | Sản phẩm mới |
| GET | `/Search?keyword=...` | ❌ | Tìm kiếm |
| POST | `/IncreaseView/{id}` | ❌ | Tăng lượt xem |
| GET | `/CalculateProductInstallment/{id}` | ❌ | **⭐ Tính trả góp** |

**⭐ NEW - Calculate Product Installment:**
```http
GET /Product/CalculateProductInstallment/123
```

**Response:**
```json
{
  "status": true,
  "message": "Tính toán trả góp thành công",
  "result": {
    "productId": 123,
    "productName": "iPhone 15 Pro Max",
    "productPrice": 25500000,
    "installmentMonths": 12,
    "minDownPaymentPercent": 40,
    "maxDownPaymentPercent": 60,
    "options": [
      {
        "downPaymentPercent": 40,
        "downPayment": 10200000,
        "remainingAmount": 15300000,
        "monthlyPayment": 1275000,
        "installmentMonths": 12,
        "refundPerMonth": 1275000,
        "totalRefund": 15300000
      },
      {
        "downPaymentPercent": 50,
        "downPayment": 12750000,
        "remainingAmount": 12750000,
        "monthlyPayment": 1062500,
        "installmentMonths": 12,
        "refundPerMonth": 1062500,
        "totalRefund": 12750000
      },
      {
        "downPaymentPercent": 60,
        "downPayment": 15300000,
        "remainingAmount": 10200000,
        "monthlyPayment": 850000,
        "installmentMonths": 12,
        "refundPerMonth": 850000,
        "totalRefund": 10200000
      }
    ]
  }
}
```

**Công thức tính:**
```
Trả trước = ProductPrice × % / 100
Còn lại = ProductPrice - Trả trước
Trả góp/tháng = Còn lại / InstallmentMonths
Hoàn tiền/tháng = 100% × Trả góp/tháng
```

---

### ✅ 3. ProductCategoryController
**Base:** `/ProductCategory`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| GET | `/GetAll` | ❌ | Tất cả danh mục (flat) |
| GET | `/GetTree` | ❌ | Cây danh mục (hierarchical) |
| GET | `/GetRoots` | ❌ | Danh mục gốc |

---

### ✅ 4. CartController
**Base:** `/Cart`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| GET | `/GetByUser?cartType=0` | ✅ | Lấy giỏ hàng |
| POST | `/AddItem` | ✅ | Thêm vào giỏ |
| PUT | `/UpdateQuantity` | ✅ | Cập nhật số lượng |
| DELETE | `/RemoveItem/{cartId}` | ✅ | Xóa 1 item |
| DELETE | `/Clear?cartType=0` | ✅ | Xóa toàn bộ giỏ |
| GET | `/GetCount?cartType=0` | ✅ | Đếm số item |

**CartType:** `0=tragop`, `1=doidiem`, `2=giasi`

---

### ✅ 5. CheckoutController
**Base:** `/Checkout`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| POST | `/CreateOrder` | ✅ | Tạo đơn hàng |
| POST | `/CalculateInstallment` | ❌ | Tính trả góp |
| GET | `/ValidateCart` | ✅ | Validate giỏ hàng |
| POST | `/GetShippingFee` | ❌ | Tính phí ship |

**⭐ Request CreateOrder (Updated):**
```json
{
  "cartType": "tragop",
  "customerName": "Nguyễn Văn A",
  "customerPhone": "0123456789",
  "customerEmail": "email@test.com",
  "shippingAddress": "123 Street",
  "ward": "Phường 1",
  "district": "Quận 1",
  "city": "TP.HCM",
  
  // Trả góp
  "installmentMonths": 12,
  "downPaymentPercent": 40,  // 40, 50, 60
  
  // ⭐ Payment (BẮT BUỘC DÙNG ENUM)
  "paymentMethod": 2,  // 0=COD, 1=Banking, 2=Wallet
  "walletType": 0,     // 0=ViTienMat (nếu chọn Wallet)
  
  "customerNote": "Giao giờ hành chính"
}
```

**Response:**
```json
{
  "status": true,
  "message": "Tạo đơn hàng thành công",
  "result": {
    "invoiceId": 123,
    "invoiceCode": "INV20251015120000",
    "totalAmount": 25500000,
    "downPayment": 10200000,
    "monthlyPayment": 1275000
  }
}
```

**Logic thanh toán qua ví:**
```csharp
if (paymentMethod == Enum_PaymentMethod.Wallet) {
    // 1. Validate ví (chỉ ViTienMat mới trả góp được)
    if (!Enum_WalletType.IsTraGop[walletType])
        return Error();
    
    // 2. Check số dư
    var balance = C_UserBalance.GetBalance(db, userId, walletType);
    
    // 3. Trừ tiền ví
    C_UserBalance.Add_UserBalance(...);
    
    // 4. Cập nhật invoice
    invoice.PaymentStatus = Enum_PaidStatus.Paid;
}
```

---

### ✅ 6. InvoiceController
**Base:** `/Invoice`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| GET | `/GetByUser` | ✅ | Đơn hàng của user |
| GET | `/GetById/{id}` | ✅ | Chi tiết đơn hàng |
| GET | `/GetAll` | ✅ | Tất cả (Admin) |

---

### ✅ 7. InstallmentController
**Base:** `/Installment`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| GET | `/GetByInvoice/{invoiceId}` | ✅ | Các kỳ của đơn hàng |
| GET | `/GetByUser` | ✅ | Tất cả kỳ của user |
| GET | `/GetOverdue` | ✅ | Các kỳ quá hạn |
| POST | `/PayInstallment` | ✅ | **⭐ Thanh toán kỳ** |

**⭐ Pay Installment - Tự động chạy hoa hồng:**
```json
// POST /PayInstallment
{
  "installmentId": 123,
  "paymentMethod": "wallet"
}

// Logic:
// 1. Trừ tiền ví
// 2. Cập nhật installment
// 3. Task.Run(() => C_Commission.Add_CommissionTraGop(db, installment))
//    → Tự động chạy 5 loại hoa hồng!
```

---

### ✅ 8. FinanceController
**Base:** `/Finance`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| POST | `/Deposit` | ✅ | Nạp tiền vào ví |
| POST | `/Withdraw` | ✅ | Rút tiền từ ví |
| POST | `/TransferPoints` | ✅ | Chuyển điểm |

---

### ✅ 9. ReferralController
**Base:** `/Referral`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| GET | `/GetReferralInfo` | ✅ | Thông tin referral |
| GET | `/GetDownline` | ✅ | Danh sách downline |
| GET | `/GetDownlineTree` | ✅ | Cây downline |
| GET | `/GetDirectReferrals` | ✅ | F1 trực tiếp |
| GET | `/GetCommissionStats` | ✅ | Thống kê hoa hồng |
| GET | `/GetCommissionHistory` | ✅ | Lịch sử hoa hồng |
| GET | `/GetReferralLink` | ✅ | Link giới thiệu |

---

### ✅ 10. KYCController
**Base:** `/KYC`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| POST | `/Submit` | ✅ | Gửi hồ sơ KYC |
| GET | `/GetStatus` | ✅ | Trạng thái KYC |

---

### ✅ 11. BannerController
**Base:** `/Banner`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| GET | `/GetActive` | ❌ | Banner đang active |
| GET | `/GetByPosition?position=header` | ❌ | Banner theo vị trí |
| GET | `/GetAll` | ❌ | Tất cả banner |
| GET | `/GetById/{id}` | ❌ | Chi tiết banner |
| POST | `/IncreaseView/{id}` | ❌ | Tăng lượt xem |
| POST | `/IncreaseClick/{id}` | ❌ | Tăng lượt click |

---

### ✅ 12. NotificationController
**Base:** `/Notification`

| Method | Endpoint | Auth | Mô tả |
|--------|----------|------|-------|
| GET | `/GetAll` | ✅ | Danh sách thông báo |
| POST | `/MarkAsRead/{id}` | ✅ | Đánh dấu đã đọc |
| POST | `/MarkAllAsRead` | ✅ | Đánh dấu tất cả |
| GET | `/GetUnreadCount` | ✅ | Số thông báo chưa đọc |

**Note:** Hiện tại dùng mock data

---

## 📦 RESPONSE FORMAT

### DefaultResponse
```json
{
  "status": true,
  "message": "Success",
  "result": { /* data object */ }
}
```

---

## 🎯 BUSINESS LOGIC

### 1. Đăng ký với Referral
```csharp
// UserController.Register
1. Check username/email tồn tại
2. Tìm sponsor theo username
3. Tạo user mới với:
   - SponsorId = sponsor.Id
   - SponsorNode = sponsor.SponsorNode + "-" + countNode
   - SponsorFloor = sponsor.SponsorFloor + 1
   - ReferralCode = timestamp
4. Send email verify (nếu bật)
```

### 2. Tạo đơn hàng trả góp
```csharp
// CheckoutController.CreateOrder
1. Lấy giỏ hàng theo cartType
2. Validate: stock, price
3. Tính toán:
   - totalAmount = sum(product.Price * quantity)
   - downPaymentAmount = totalAmount * downPaymentPercent / 100
   - installmentAmount = totalAmount - downPaymentAmount
   - monthlyPayment = installmentAmount / 12
4. Nếu thanh toán qua Wallet:
   - Check số dư
   - Trừ tiền: C_UserBalance.Add_UserBalance(...)
   - PaymentStatus = Paid
5. Tạo Invoice
6. Tạo InvoiceProducts
7. Tạo 12 Installments với TransactionCode = "{InvoiceCode}_{i}"
8. Xóa giỏ hàng
```

### 3. Thanh toán kỳ trả góp + Chạy hoa hồng
```csharp
// InstallmentController.PayInstallment
1. Lấy installment
2. Check quyền sở hữu
3. Check đã thanh toán chưa
4. Check số dư ví
5. Trừ tiền: C_UserBalance.Add_UserBalance(...)
6. Cập nhật installment: Status=Paid, PaidDate=now
7. ⭐ Chạy hoa hồng:
   Task.Run(() => C_Commission.Add_CommissionTraGop(db, installment));
   
   → RefundBonus: 100% vào ViMuaHang (user)
   → ReferralBonus: 20% vào ViTienMat (sponsor)
   → OfficeBonus: 10% vào ViTienMat (office)
   → OfficeReferralBonus: 10% vào ViTienMat (office sponsor)
   → OfficeManageBonus: 10% của #4 (office manager)
   
8. Nếu trả hết 12 kỳ:
   - Invoice.Status = Completed
```

### 4. Tính toán trả góp sản phẩm
```csharp
// ProductController.CalculateProductInstallment
1. Lấy product
2. Validate IsInstallment
3. Lấy giá (ưu tiên SalePrice)
4. Đọc MinDownPaymentPercent & MaxDownPaymentPercent
5. Loop từ Min đến Max (step 10%):
   - downPayment = price * percent / 100
   - remainingAmount = price - downPayment
   - monthlyPayment = remainingAmount / installmentMonths
   - refundPerMonth = monthlyPayment (100%)
6. Return tất cả options
```

---

## 💾 DATABASE STRUCTURE

### ⭐ AspNetUsers (Updated)
```sql
-- Existing
Id, Email, UserName, PhoneNumber, FullName, PasswordHash
DateCreate, UpdatedDate, LastLoginDate
IsActive, IsDeleted
SponsorId, SponsorNode, SponsorFloor, ReferralCode

-- ⭐ NEW - Office System
IsOffice (bit)              -- Có phải văn phòng không
OfficeNode (nvarchar)       -- Node hierarchy của văn phòng
OfficeSponsorId (nvarchar)  -- Người giới thiệu văn phòng
```

### ⭐ Products (Updated)
```sql
-- Installment fields
IsInstallment (bit)
InstallmentPrice (decimal)
InstallmentMonths (int)

-- ⭐ NEW - Min/Max Down Payment
MinDownPaymentPercent (int)  -- Mặc định 40
MaxDownPaymentPercent (int)  -- Mặc định 60
```

### ⭐ Invoices (Updated)
```sql
-- Existing
InvoiceId, InvoiceCode, UserId, InvoiceType
TotalAmount, SubTotal, ShippingFee, Discount
InstallmentMonths, MonthlyPayment, DownPayment
CustomerName, CustomerPhone, CustomerEmail
ShippingAddress, Ward, District, City
OrderStatus, CustomerNote, AdminNote

-- ⭐ NEW - Payment & Office
PaymentMethod (int)      -- 0=COD, 1=Banking, 2=Wallet
PaymentStatus (int)      -- 0=Unpaid, 1=Paid
PaidAmount (decimal)     -- Số tiền đã thanh toán
OfficeId (nvarchar)      -- ID văn phòng xử lý đơn
```

### ⭐ Installments (Updated)
```sql
-- Existing
InstallmentId, InvoiceId, UserId
InstallmentNumber, TotalInstallments
Amount, LateFee, PaidAmount
DueDate, PaidDate

-- ⭐ NEW - Payment & Commission
Status (int)             -- 0=Pending, 1=Paid
PaymentMethod (int)      -- Phương thức thanh toán
TransactionRef (nvarchar) -- Mã tham chiếu
Note (nvarchar)          -- Ghi chú
TransactionCode (nvarchar) -- ⭐ KEY: Mã để chạy hoa hồng
InvoiceCode (nvarchar)   -- Mã hóa đơn
```

### UserTransactions
```sql
Id (Guid)                  -- MD5 hash để tránh trùng
UserId (nvarchar)          -- User nhận tiền
UserIdIncurred (nvarchar)  -- User gây ra giao dịch
TransactionType (int)      -- 0-4
WalletType (int)           -- 0-2
CommissionType (int)       -- ⭐ 0-4 (loại hoa hồng)
Amount (decimal)
Fee (decimal)
NetPay (decimal)
Code (nvarchar)            -- InvoiceCode hoặc TransactionCode
Status (bit)
IsConfirm (bit)
DateCreate (datetime)
Note, Tx, AdminId
```

---

## ⚙️ CONFIGURATION

### C_Config.cs
```csharp
public static string PassDb = "07122005Ab";
public static string KeyJWT = "895B58E4-EADC-4492-9493-6106256439EE";
public static string DefaultSponsor = "root";
public static bool RequiredVerifyEmail = false;
public static string Domain = "http://abc.com";
```

---

## ⚠️ LƯU Ý BẢO MẬT

### 🚨 Cần sửa trước khi Production:

1. **Hardcoded Credentials** → Environment variables
2. **CORS Policy** → Chỉ định domain cụ thể
3. **HTTPS** → Bắt buộc
4. **JWT Expiration** → Set expire time hợp lý
5. **Input Validation** → Thêm validation đầy đủ
6. **Rate Limiting** → Enable

---

## 📝 CONVENTION

### Standard Pattern (tất cả controllers)
```csharp
[HttpGet("GetAll")]
public DefaultResponse GetAll([FromHeader] string Authorization)
{
    try
    {
        // 1. Validate token
        if (string.IsNullOrEmpty(Authorization))
            return new DefaultResponse { Status = false, Message = "Token required" };
        
        // 2. Create DB connection
        var token = Authorization.Replace("Bearer ", "");
        using var db = !HttpContext.IsLocal() 
            ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
            : new DataEntities();
        
        // 3. Get user from token
        var userInfo = C_User.GetUserByToken(db, token);
        if (!userInfo.Status)
            return new DefaultResponse { Status = false, Message = userInfo.Message };
        var user = userInfo.Result;
        
        // 4. Business logic
        var data = db.Table.Where(...).ToList();
        
        // 5. Return response
        return new DefaultResponse
        {
            Status = true,
            Message = "Success",
            Result = data
        };
    }
    catch (Exception ex)
    {
        return new DefaultResponse { Status = false, Message = ex.Message };
    }
}
```

---

## 📚 REFERENCE

- **Database Schema:** `Backend/API/database/DATABASE_ASCII.txt`
- **System Logic:** `Backend/API/SYSTEM_LOGIC.md`
- **Enum Definitions:** `Backend/API/Core/Enum.cs`

---

## 🎓 TIPS CHO DEV MỚI

### 1. Debug JWT Token
```csharp
// Paste token vào jwt.io hoặc:
var jwt = Tool.DeJwtToken(token);
```

### 2. Test API với Swagger
- Mở `/swagger`
- Click "Authorize" → Nhập `Bearer {token}`

### 3. Hiểu Node Pattern
```
Category:     /1/     /1/3/     /1/3/5/
Referral:     /root/  /root/-0/  /root/-0/-1/

Query: WHERE Node LIKE '/1/%' → Lấy tất cả con cháu của /1/
```

### 4. Commission Tracking
```csharp
// Check hoa hồng của 1 kỳ
SELECT * FROM UserTransactions 
WHERE Code = 'INV20251015001_1'
ORDER BY CommissionType

// 0=HoanTien, 1=GioiThieu, 2=VanPhong, 3=VanPhongGioiThieu, 4=QuanLy
```

---

**Document Version:** 2.0  
**Last Updated:** 2025-10-15  
**Major Changes:**
- ✅ Added Commission System (C_Commission)
- ✅ Added Wallet Management (C_UserBalance)
- ✅ Added Payment Methods & Status Enums
- ✅ Added Product Installment Calculation API
- ✅ Updated Entity Fields (AspNetUsers, Invoices, Installments, Products)
- ✅ Added detailed commission flow diagrams

---

**🎉 API DOCUMENTATION COMPLETE!**
