# HỆ THỐNG TRẢ GÓP - LOGIC HOẠT ĐỘNG

> **Document Version:** 2.0  
> **Last Updated:** 2025-10-15  
> **Major Updates:** Commission System, Payment Methods, Installment Calculation API

---

## 📋 TỔNG QUAN HỆ THỐNG

Hệ thống e-commerce với 3 loại sản phẩm: **Trả góp, Đổi điểm, và Giá sỉ**. Hỗ trợ trả góp linh hoạt với 2 mức độ khác nhau và **hệ thống hoa hồng tự động 5 cấp độ** khi người dùng thanh toán kỳ trả góp.

---

## 🛍️ 1. CÁC LOẠI SẢN PHẨM

### 1.1. SẢN PHẨM TRẢ GÓP (CartType = 0 - TraGop)

Sản phẩm trả góp được chia thành **2 loại** dựa vào **MinDownPaymentPercent** và **MaxDownPaymentPercent**:

#### **Loại 1: Trả góp bình thường (40%-60%)**
- Khách hàng trả trước từ 40% đến 60%
- Phần còn lại trả góp trong **12 tháng**
- Hiển thị nút: **"ĐĂNG KÝ TRẢ GÓP"**
- **Database:** `MinDownPaymentPercent = 40, MaxDownPaymentPercent = 60`

**Ví dụ:**
```
Giá sản phẩm: 25,500,000đ

Option 1: Trả trước 40%
├─> Trả trước: 10,200,000đ
├─> Còn lại: 15,300,000đ
└─> Trả góp/tháng: 1,275,000đ × 12 tháng

Option 2: Trả trước 50%
├─> Trả trước: 12,750,000đ
├─> Còn lại: 12,750,000đ
└─> Trả góp/tháng: 1,062,500đ × 12 tháng

Option 3: Trả trước 60%
├─> Trả trước: 15,300,000đ
├─> Còn lại: 10,200,000đ
└─> Trả góp/tháng: 850,000đ × 12 tháng
```

#### **Loại 2: Trả góp tối đa 50% (40%-50%)**
- Khách hàng **chỉ được** trả trước từ 40% đến 50%
- Phần còn lại trả góp trong **12 tháng**
- Hiển thị nút: **"ĐĂNG KÝ TRẢ GÓP (Trả đa 50%)"**
- Nút "ĐĂNG KÝ TRẢ GÓP" bình thường sẽ bị ẩn
- **Database:** `MinDownPaymentPercent = 40, MaxDownPaymentPercent = 50`

**Ví dụ:**
```
Giá sản phẩm: 25,500,000đ

Option 1: Trả trước 40%
├─> Trả trước: 10,200,000đ
├─> Còn lại: 15,300,000đ
└─> Trả góp/tháng: 1,275,000đ × 12 tháng

Option 2: Trả trước 50%
├─> Trả trước: 12,750,000đ
├─> Còn lại: 12,750,000đ
└─> Trả góp/tháng: 1,062,500đ × 12 tháng
```

#### **⭐ API Tính toán trả góp động**
```http
GET /Product/CalculateProductInstallment/{productId}
```

**Response:**
```json
{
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
    }
  ]
}
```

#### **Thanh toán kỳ trả góp:**
- Mỗi tháng người dùng có thể thanh toán **1 hoặc nhiều kỳ** cùng lúc
- Ví dụ: Tháng 3 có thể trả luôn kỳ 3, 4, 5
- **Tự động chạy 5 loại hoa hồng** mỗi khi thanh toán thành công

---

### 1.2. SẢN PHẨM ĐỔI ĐIỂM (CartType = 1 - DoiDiem)

- Sau khi mua hàng (các loại sản phẩm), người dùng được tích điểm
- Khi tích lũy đủ điểm → Dùng điểm để đổi lấy sản phẩm trong danh mục "Đổi điểm"
- Sản phẩm đổi điểm là danh mục riêng biệt
- **Database:** `Products.IsPointsExchange = true, Products.PointsPrice = X`

**Logic tích điểm:**
- Mỗi kỳ trả góp thanh toán → Nhận **100% hoàn tiền vào Ví mua hàng**
- Có thể dùng Ví mua hàng để mua sản phẩm đổi điểm
- Hoặc có thể có config riêng cho tỷ lệ tích điểm (trong bảng `Configs`)

---

### 1.3. SẢN PHẨM GIÁ SỈ (CartType = 2 - GiaSi)

- Sản phẩm bán với giá sỉ
- **Database:** `Products.IsWholesale = true, Products.WholesalePrice = X`
- Có thể có điều kiện số lượng tối thiểu: `Products.MinWholesaleQty`

---

## 💰 2. HỆ THỐNG HOA HỒNG TỰ ĐỘNG

### ⭐ CÁCH HOẠT ĐỘNG

Khi user thanh toán 1 kỳ trả góp → Tự động trigger 5 loại hoa hồng:

> **⚠️ LƯU Ý QUAN TRỌNG:**  
> Hoa hồng chỉ tính trên **số tiền trả góp mỗi kỳ** (`PaidAmount`), KHÔNG bao gồm phần trả trước (down payment).

```csharp
// Trong InstallmentController.PayInstallment
Task.Run(() => C_Commission.Add_CommissionTraGop(db, installment));
```

**Ví dụ minh họa:**
```
Đơn hàng: 25,500,000đ
├─> Trả trước 40%: 10,200,000đ ❌ KHÔNG có hoa hồng
└─> Trả góp 12 tháng: 15,300,000đ
    └─> Mỗi kỳ: 1,275,000đ ✅ CÓ hoa hồng

→ Hoa hồng được tính trên 1,275,000đ, không phải 25,500,000đ
→ Mỗi lần user trả 1 kỳ, hệ thống tự động chạy 5 loại hoa hồng
```

### 2.1. LƯU ĐỒ HOA HỒNG

> **⚠️ CHÚ THÍCH:** Tất cả hoa hồng dưới đây tính trên **1,275,000đ** (số tiền kỳ trả góp), KHÔNG tính trên phần trả trước.

```
CONTEXT:
Đơn hàng: 25,500,000đ
├─> Trả trước 40%: 10,200,000đ ❌ KHÔNG có hoa hồng
└─> Trả góp 12 tháng: 15,300,000đ (1,275,000đ/tháng)

═══════════════════════════════════════════════════════════

User A thanh toán kỳ thứ 1: 1,275,000đ ← CƠ SỞ TÍNH HOA HỒNG
│
├─> 1. HOÀN TIỀN 100%
│   ├─> Người nhận: User A (chính người mua)
│   ├─> Số tiền: 1,275,000đ (100% × 1,275,000đ)
│   ├─> Ví: ViMuaHang (Enum_WalletType.ViMuaHang = 1)
│   └─> CommissionType: HoanTien (Enum_CommissionType.HoanTien = 0)
│
├─> 2. HOA HỒNG GIỚI THIỆU 20%
│   ├─> Người nhận: User B (SponsorId của User A)
│   ├─> Số tiền: 255,000đ (20% × 1,275,000đ)
│   ├─> Ví: ViTienMat (Enum_WalletType.ViTienMat = 0)
│   └─> CommissionType: GioiThieu (Enum_CommissionType.GioiThieu = 1)
│
└─> 3. HỆ THỐNG VĂN PHÒNG (nếu có OfficeId)
    │
    ├─> 3.1. HOA HỒNG VĂN PHÒNG 10%
    │   ├─> Người nhận: Office C (invoice.OfficeId)
    │   ├─> Số tiền: 127,500đ (10% × 1,275,000đ)
    │   ├─> Ví: ViTienMat
    │   ├─> CommissionType: VanPhong (Enum_CommissionType.VanPhong = 2)
    │   └─> Điều kiện: Office.IsOffice = true
    │
    ├─> 3.2. HOA HỒNG GIỚI THIỆU VĂN PHÒNG 10%
    │   ├─> Người nhận: Office D (Office C.OfficeSponsorId)
    │   ├─> Số tiền: 127,500đ (10% × 1,275,000đ)
    │   ├─> Ví: ViTienMat
    │   ├─> CommissionType: VanPhongGioiThieu (Enum_CommissionType.VanPhongGioiThieu = 3)
    │   └─> Điều kiện: Office C có OfficeSponsorId
    │
    └─> 3.3. HOA HỒNG QUẢN LÝ 10% (của 3.2)
        ├─> Người nhận: Office E (Office D.OfficeSponsorId)
        ├─> Số tiền: 12,750đ (10% × 127,500đ = 1% × 1,275,000đ)
        ├─> Ví: ViTienMat
        ├─> CommissionType: QuanLy (Enum_CommissionType.QuanLy = 4)
        └─> Điều kiện: Office D có OfficeSponsorId

═══════════════════════════════════════════════════════════
TỔNG HOA HỒNG CHO KỲ 1:
- User A (RefundBonus): 1,275,000đ
- User B (ReferralBonus): 255,000đ
- Office C (OfficeBonus): 127,500đ
- Office D (OfficeReferralBonus): 127,500đ
- Office E (OfficeManageBonus): 12,750đ
→ TỔNG: 1,797,750đ (từ 1 kỳ trả góp 1,275,000đ)
```

### 2.2. CHI TIẾT TỪNG LOẠI HOA HỒNG

#### 1. RefundBonus (100%)
```csharp
// C_Commission.RefundBonus()
Người nhận: Chính user trả góp
Số tiền: 100% × PaidAmount (CHỈ SỐ TIỀN KỲ ĐÓ)
Ví: ViMuaHang (Enum_WalletType.ViMuaHang)
TransactionType: HoaHong (Enum_TransactionType.HoaHong)
CommissionType: HoanTien (Enum_CommissionType.HoanTien)
Code: installment.TransactionCode (ví dụ: "INV20251015001_1")

Ví dụ:
- Kỳ 1: PaidAmount = 1,275,000đ → Hoàn 1,275,000đ
- Kỳ 2: PaidAmount = 1,275,000đ → Hoàn 1,275,000đ
- ...
- Kỳ 12: PaidAmount = 1,275,000đ → Hoàn 1,275,000đ
→ Tổng hoàn 12 kỳ: 15,300,000đ (100% phần trả góp)

⚠️ KHÔNG hoàn phần trả trước 10,200,000đ

Mục đích: Khuyến khích user mua sắm tiếp
Check trùng: WHERE Code = TransactionCode AND CommissionType = HoanTien
```

#### 2. ReferralBonus (20%)
```csharp
// C_Commission.ReferralBonus()
Người nhận: user.SponsorId (người giới thiệu)
Số tiền: 20% × PaidAmount (CHỈ SỐ TIỀN KỲ ĐÓ)
Ví: ViTienMat (Enum_WalletType.ViTienMat)
TransactionType: HoaHong
CommissionType: GioiThieu (Enum_CommissionType.GioiThieu)
Code: installment.TransactionCode

Ví dụ:
- Kỳ 1: 20% × 1,275,000đ = 255,000đ
- Kỳ 2: 20% × 1,275,000đ = 255,000đ
- ...
- Kỳ 12: 20% × 1,275,000đ = 255,000đ
→ Tổng hoa hồng 12 kỳ: 3,060,000đ (20% × 15,300,000đ)

⚠️ KHÔNG tính trên phần trả trước 10,200,000đ

Điều kiện: User phải có SponsorId
Check trùng: WHERE Code = TransactionCode AND CommissionType = GioiThieu
```

#### 3. OfficeBonus (10%)
```csharp
// C_Commission.OfficeBonus()
Người nhận: invoice.OfficeId
Số tiền: 10% × PaidAmount (CHỈ SỐ TIỀN KỲ ĐÓ)
Ví: ViTienMat
TransactionType: HoaHong
CommissionType: VanPhong (Enum_CommissionType.VanPhong)
Code: installment.TransactionCode

Ví dụ:
- Kỳ 1: 10% × 1,275,000đ = 127,500đ
- Tổng 12 kỳ: 1,530,000đ (10% × 15,300,000đ)

Điều kiện:
- Invoice phải có OfficeId
- Office.IsOffice = true

Check trùng: WHERE Code = TransactionCode AND CommissionType = VanPhong
```

#### 4. OfficeReferralBonus (10%)
```csharp
// C_Commission.OfficeReferralBonus()
Người nhận: office.OfficeSponsorId (người giới thiệu văn phòng)
Số tiền: 10% × PaidAmount (CHỈ SỐ TIỀN KỲ ĐÓ)
Ví: ViTienMat
TransactionType: HoaHong
CommissionType: GioiThieu (SAME AS #2 - reuse enum)
Code: installment.TransactionCode

Ví dụ:
- Kỳ 1: 10% × 1,275,000đ = 127,500đ
- Tổng 12 kỳ: 1,530,000đ (10% × 15,300,000đ)

Điều kiện: Office phải có OfficeSponsorId
Check trùng: WHERE Code = TransactionCode AND CommissionType = GioiThieu

Note: Sau khi chạy xong, tự động trigger OfficeManageBonus
```

#### 5. OfficeManageBonus (10% của #4)
```csharp
// C_Commission.OfficeManageBonus()
Người nhận: officeSponsor.OfficeSponsorId
Số tiền: 10% × OfficeReferralBonus (10% của 10% kỳ đó = 1% kỳ đó)
Ví: ViTienMat
TransactionType: HoaHong
CommissionType: QuanLy (Enum_CommissionType.QuanLy)
Code: installment.TransactionCode

Ví dụ:
- Kỳ 1: 10% × 127,500đ = 12,750đ (1% × 1,275,000đ)
- Tổng 12 kỳ: 153,000đ (1% × 15,300,000đ)

Điều kiện: Office sponsor phải có OfficeSponsorId
Check trùng: WHERE Code = TransactionCode AND CommissionType = QuanLy
```

### 2.3. ⚠️ TÓM TẮT CƠ SỞ TÍNH HOA HỒNG

**QUAN TRỌNG:** Hoa hồng CHỈ tính trên số tiền trả góp, KHÔNG tính trên trả trước.

| Khoản | Số tiền | Có hoa hồng? | Lý do |
|-------|---------|--------------|-------|
| **Trả trước (Down Payment)** | 10,200,000đ | ❌ KHÔNG | User trả 1 lần ngay khi đặt hàng |
| **Trả góp (Installment)** | 15,300,000đ | ✅ CÓ | User trả dần từng kỳ (12 tháng) |
| - Kỳ 1 | 1,275,000đ | ✅ CÓ | Base cho hoa hồng |
| - Kỳ 2 | 1,275,000đ | ✅ CÓ | Base cho hoa hồng |
| - ... | ... | ✅ CÓ | Base cho hoa hồng |
| - Kỳ 12 | 1,275,000đ | ✅ CÓ | Base cho hoa hồng |

**Công thức:**
```
CƠ SỞ TÍNH = installment.PaidAmount (số tiền kỳ đó)
KHÔNG PHẢI = invoice.TotalAmount (tổng đơn hàng)
KHÔNG PHẢI = invoice.DownPayment (tiền trả trước)
```

**Tổng hoa hồng cho 1 đơn hàng (12 kỳ):**
```
RefundBonus:           15,300,000đ (100% × 15,300,000đ)
ReferralBonus:          3,060,000đ ( 20% × 15,300,000đ)
OfficeBonus:            1,530,000đ ( 10% × 15,300,000đ)
OfficeReferralBonus:    1,530,000đ ( 10% × 15,300,000đ)
OfficeManageBonus:        153,000đ (  1% × 15,300,000đ)
─────────────────────────────────────────────────────
TỔNG:                  21,573,000đ

⚠️ KHÔNG tính trên 10,200,000đ (trả trước)
⚠️ KHÔNG tính trên 25,500,000đ (tổng đơn hàng)
```

### 2.4. TRANSACTION CODE - KÉY CHO HOA HỒNG

Mỗi kỳ trả góp có **TransactionCode** duy nhất:

```csharp
// Trong CheckoutController.CreateOrder
TransactionCode = $"{invoiceCode}_{installmentNumber}"
// Ví dụ:
//   "INV20251015120000_1"
//   "INV20251015120000_2"
//   ...
//   "INV20251015120000_12"
```

**Mục đích:**
1. ✅ **Tránh chạy trùng hoa hồng:** Check `WHERE Code = TransactionCode AND CommissionType = X`
2. ✅ **Tracking từng kỳ:** Biết được hoa hồng nào từ kỳ nào
3. ✅ **Audit trail:** Dễ dàng debug và báo cáo

### 2.5. HỆ THỐNG GIỚI THIỆU (REFERRAL - MLM)

#### **Cấu trúc Node Pattern:**
```sql
-- AspNetUsers
SponsorId: "root"
SponsorNode: "/root/"
SponsorFloor: 0

├─> User A (được root giới thiệu)
│   SponsorId: "root"
│   SponsorNode: "/root/-0/"
│   SponsorFloor: 1
│   ReferralCode: "1729000000123"
│
├─> User B (được User A giới thiệu)
│   SponsorId: "userId_A"
│   SponsorNode: "/root/-0/-0/"
│   SponsorFloor: 2
│   ReferralCode: "1729000000456"
```

#### **Logic đăng ký với referral:**
```csharp
// UserController.Register
1. Tìm sponsor theo username/referral code
2. Đếm số con hiện tại của sponsor
3. Tạo user mới:
   - SponsorId = sponsor.Id
   - SponsorNode = sponsor.SponsorNode + "-" + countNode
   - SponsorFloor = sponsor.SponsorFloor + 1
   - ReferralCode = DateTime.Now.Ticks
```

### 2.6. HỆ THỐNG VĂN PHÒNG (OFFICE SYSTEM)

#### **Cấu trúc:**
```sql
-- AspNetUsers với IsOffice = true
IsOffice: true
OfficeNode: "/office1/"
OfficeSponsorId: "userId_X" (người giới thiệu văn phòng)

├─> Office A
│   IsOffice: true
│   OfficeNode: "/office1/"
│   OfficeSponsorId: null (gốc)
│
└─> Office B (được Office A giới thiệu)
    IsOffice: true
    OfficeNode: "/office1/-0/"
    OfficeSponsorId: "officeA_Id"
    
    └─> Office C (được Office B giới thiệu)
        IsOffice: true
        OfficeNode: "/office1/-0/-0/"
        OfficeSponsorId: "officeB_Id"
```

#### **Logic gán Office cho Invoice:**
```csharp
// CheckoutController.CreateOrder
invoice.OfficeId = GetAssignedOffice(userId); // Logic tùy business
// Có thể là:
// - Office gần nhất địa lý
// - Office được chỉ định
// - Office của người giới thiệu
```

---

## 💳 3. PHƯƠNG THỨC THANH TOÁN

### 3.1. PAYMENT METHODS (Enum_PaymentMethod)

```csharp
Enum_PaymentMethod.COD = 0        // Thanh toán khi nhận hàng
Enum_PaymentMethod.Banking = 1    // Chuyển khoản ngân hàng
Enum_PaymentMethod.Wallet = 2     // Thanh toán qua ví
```

### 3.2. PAYMENT STATUS (Enum_PaidStatus)

```csharp
Enum_PaidStatus.Unpaid = 0   // Chưa thanh toán
Enum_PaidStatus.Paid = 1     // Đã thanh toán
```

### 3.3. WALLET TYPES (Enum_WalletType)

```csharp
Enum_WalletType.ViTienMat = 0   // Ví tiền mặt
Enum_WalletType.ViMuaHang = 1   // Ví mua hàng (hoàn tiền)
Enum_WalletType.ViDiem = 2      // Ví điểm

// Quyền sử dụng:
IsNapTien:     [true, false, false]  // Chỉ ViTienMat nạp được
IsRutTien:     [true, false, false]  // Chỉ ViTienMat rút được
IsChuyenTien:  [true, false, false]  // Chỉ ViTienMat chuyển được
IsMuaHang:     [true, true, true]    // Tất cả đều mua được
IsTraGop:      [true, false, false]  // Chỉ ViTienMat trả góp được
```

### 3.4. LOGIC THANH TOÁN QUA VÍ

```csharp
// CheckoutController.CreateOrder
if (model.PaymentMethod == Enum_PaymentMethod.Wallet) 
{
    // 1. Validate ví
    if (!Enum_WalletType.IsTraGop[model.WalletType])
        return Error("Ví không hỗ trợ trả góp");
    
    // 2. Check số dư
    var balance = C_UserBalance.GetBalance(db, user.Id, model.WalletType);
    if (balance < totalAmount)
        return Error("Số dư không đủ");
    
    // 3. Trừ tiền (số âm)
    C_UserBalance.Add_UserBalance(
        db, 
        user.Id,                           // userId
        user.Id,                           // userIdIncurred
        Enum_TransactionType.TraGop,       // type
        model.WalletType,                  // wallet
        -totalAmount,                      // amount (ÂM để trừ)
        0,                                 // fee
        invoiceCode,                       // code
        DateTime.Now                       // date
    );
    
    // 4. Cập nhật invoice
    invoice.PaymentStatus = Enum_PaidStatus.Paid;
    invoice.PaidAmount = totalAmount;
}
```

---

## 🖼️ 4. GIAO DIỆN NGƯỜI DÙNG

### 4.1. TRANG CHI TIẾT SẢN PHẨM

#### **Hiển thị thông tin:**
- Tên sản phẩm: `iPhone 15 Pro Max`
- Giá trị sản phẩm: `25,500,000đ`
- Bảo hành: `12 tháng`
- Trả góp chỉ từ: `850,000đ/tháng` (tính với trả trước 60%)

#### **Nút hành động:**

**TH1: Sản phẩm trả góp bình thường (40%-60%)**
```html
[ĐĂNG KÝ TRẢ GÓP]
```
- Logic: `MaxDownPaymentPercent == 60`
- Click vào → Gọi API `/Product/CalculateProductInstallment/{id}`
- Popup hiển thị 3 options: 40%, 50%, 60%

**TH2: Sản phẩm trả góp tối đa 50% (40%-50%)**
```html
[ĐĂNG KÝ TRẢ GÓP (Trả đa 50%)]
```
- Logic: `MaxDownPaymentPercent == 50`
- Ẩn nút "ĐĂNG KÝ TRẢ GÓP" bình thường
- Click vào → Gọi API `/Product/CalculateProductInstallment/{id}`
- Popup hiển thị 2 options: 40%, 50%

---

### 4.2. POPUP CHỌN % TRẢ TRƯỚC

#### **Data từ API:**
```javascript
// GET /Product/CalculateProductInstallment/123
const data = await fetch('/Product/CalculateProductInstallment/123');
const result = data.result;

result.options.forEach(opt => {
    // Hiển thị:
    // - opt.downPaymentPercent (40, 50, 60)
    // - opt.downPayment (10,200,000đ)
    // - opt.monthlyPayment (1,275,000đ)
    // - opt.refundPerMonth (1,275,000đ)
});
```

#### **Layout:**
```
┌─────────────────────────────────────────────┐
│  % TRẢ TRƯỚC      | 40%  | 50%  | 60%       │
├─────────────────────────────────────────────┤
│  Tiền trả trước   | 10,200,000đ             │
│  Trả góp 12 tháng | 1,275,000đ/tháng        │
│  Hoàn tiền        | 1,275,000đ/tháng        │
│                   | [Chọn mua]              │
├─────────────────────────────────────────────┤
│  Tiền trả trước   | 12,750,000đ             │
│  Trả góp 12 tháng | 1,062,500đ/tháng        │
│  Hoàn tiền        | 1,062,500đ/tháng        │
│                   | [Chọn mua]              │
├─────────────────────────────────────────────┤
│  Tiền trả trước   | 15,300,000đ             │
│  Trả góp 12 tháng | 850,000đ/tháng          │
│  Hoàn tiền        | 850,000đ/tháng          │
│                   | [Chọn mua]              │
└─────────────────────────────────────────────┘
```

---

### 4.3. QUẢN LÝ ĐƠN HÀNG

#### **Danh sách đơn hàng:**
```
API: GET /Invoice/GetByUser

┌─────┬────────────┬──────────────┬────────────┬──────────────┬──────────────────┬──────────────────┐
│ STT │ Thời gian  │ Mã hóa đơn   │ Sản phẩm   │ Số tiền trả  │ Trạng thái       │ Thanh toán kỳ    │
├─────┼────────────┼──────────────┼────────────┼──────────────┼──────────────────┼──────────────────┤
│  1  │ 05/05/2025 │ INV001       │ Super Tool │ 25,000,000đ  │ Đã duyệt         │ Xem chi tiết     │
│  2  │ 30/05/2025 │ INV002       │ Name       │ 4,000,000đ   │ Chờ duyệt        │ Xem chi tiết     │
│  3  │ 30/05/2025 │ INV003       │ Thiên-mạ   │ 4,000,000đ   │ Trả góp          │ Xem chi tiết     │
└─────┴────────────┴──────────────┴────────────┴──────────────┴──────────────────┴──────────────────┘
```

#### **Trạng thái đơn hàng:**
```csharp
// Logic xác định màu sắc
if (invoice.OrderStatus == "Completed") 
    → Màu xanh lá đậm: "Thanh toán xong"
else if (anyInstallmentOverdue) 
    → Màu đỏ: "Thanh toán trễ"
else if (invoice.OrderStatus == "Pending") 
    → Màu xám: "Chờ duyệt"
else if (invoice.InstallmentMonths > 0) 
    → Màu xanh dương: "Trả góp"
else 
    → Màu xanh lá: "Đã duyệt"
```

---

### 4.4. CHI TIẾT HỒ SƠ TRẢ GÓP

```
API: GET /Installment/GetByInvoice/{invoiceId}

┌──────────────────────────────────────────────────────────┐
│  Kỳ  │ Ngày đến hạn │ Số tiền       │ Trạng thái        │
├──────┼──────────────┼───────────────┼───────────────────┤
│  1   │ 15/06/2025   │ 1,275,000đ    │ ✓ Đã thanh toán   │ (Status = 1)
│  2   │ 15/07/2025   │ 1,275,000đ    │ ✓ Đã thanh toán   │ (Status = 1)
│  3   │ 15/08/2025   │ 1,275,000đ    │ ⚠ Chưa thanh toán │ (Status = 0, not overdue)
│  4   │ 15/09/2025   │ 1,275,000đ    │ ❌ Quá hạn        │ (DueDate < now && Status = 0)
│  5   │ 15/10/2025   │ 1,275,000đ    │ ○ Chờ đến hạn     │ (DueDate > now)
└──────┴──────────────┴───────────────┴───────────────────┘
```

#### **Button Thanh toán:**
```javascript
if (installment.Status == Enum_PaidStatus.Paid) {
    // Hiển thị: ✓ Đã thanh toán (disabled)
} else {
    // Hiển thị: [Thanh toán ngay]
    onClick = () => {
        POST /Installment/PayInstallment
        {
            "installmentId": 123,
            "paymentMethod": 2 // Wallet
        }
    }
}
```

---

## 💾 5. DATABASE STRUCTURE

### 5.1. AspNetUsers (Updated)

```sql
-- Existing fields
Id (nvarchar, PK)
UserName, Email, PhoneNumber, FullName
PasswordHash, EmailConfirmed, PhoneNumberConfirmed
DateCreate, UpdatedDate, LastLoginDate
IsActive, IsDeleted
TwoFactorEnabled, Avatar, CodeVerify

-- Referral System
SponsorId (nvarchar)          -- ID người giới thiệu
SponsorNode (nvarchar)        -- Node path: "/root/-0/-1/"
SponsorFloor (int)            -- Tầng trong cây referral
ReferralCode (nvarchar)       -- Mã giới thiệu của user này

-- ⭐ Office System (NEW)
IsOffice (bit)                -- Có phải văn phòng không
OfficeNode (nvarchar)         -- Node path văn phòng
OfficeSponsorId (nvarchar)    -- ID người giới thiệu văn phòng
```

### 5.2. Products (Updated)

```sql
ProductId (int, PK)
ProductCode, ProductName, Description, ShortDescription
CategoryId, CategoryNode
Brand, Unit, Warranty, Attributes
MainImage, Image2, Image3, Image4, Image5

-- Pricing
Price (decimal)                   -- Giá gốc
SalePrice (decimal)               -- Giá khuyến mãi
CostPrice (decimal)               -- Giá vốn
InstallmentPrice (decimal)        -- [DEPRECATED] Giá trả góp cố định

-- Installment (Updated)
IsInstallment (bit)               -- Có hỗ trợ trả góp không
InstallmentMonths (int)           -- Số tháng trả góp (12)
MinDownPaymentPercent (int)       -- ⭐ Mức trả trước tối thiểu (40)
MaxDownPaymentPercent (int)       -- ⭐ Mức trả trước tối đa (50 hoặc 60)

-- Points Exchange
IsPointsExchange (bit)            -- Có thể đổi điểm không
PointsPrice (int)                 -- Giá bằng điểm

-- Wholesale
IsWholesale (bit)                 -- Có bán giá sỉ không
WholesalePrice (decimal)          -- Giá sỉ
MinWholesaleQty (int)             -- Số lượng tối thiểu

-- Metadata
StockQty, ViewCount, SoldCount, Weight
IsActive, IsFeatured, IsHot, IsNew
CreatedDate, UpdatedDate
```

### 5.3. Invoices (Updated)

```sql
InvoiceId (int, PK)
InvoiceCode (nvarchar)            -- "INV20251015120000"
UserId (nvarchar, FK)
InvoiceType (nvarchar)            -- "tragop", "doidiem", "giasi"

-- Customer Info
CustomerName, CustomerPhone, CustomerEmail
ShippingAddress, Ward, District, City
CustomerNote, AdminNote

-- Pricing
SubTotal (decimal)
ShippingFee (decimal)
Discount (decimal)
TotalAmount (decimal)

-- Installment
InstallmentMonths (int)           -- 12
MonthlyPayment (decimal)          -- Tiền trả mỗi tháng
DownPayment (decimal)             -- Tiền trả trước
PointsUsed (int)                  -- Điểm đã sử dụng

-- ⭐ Payment (NEW)
PaymentMethod (int)               -- 0=COD, 1=Banking, 2=Wallet
PaymentStatus (int)               -- 0=Unpaid, 1=Paid
PaidAmount (decimal)              -- Số tiền đã thanh toán

-- Order Status & Shipping
OrderStatus (nvarchar)            -- "Pending", "Approved", "Completed"
ShippingProvider, TrackingNumber
ShippedDate, DeliveredDate

-- ⭐ Office (NEW)
OfficeId (nvarchar)               -- ID văn phòng xử lý đơn

-- Metadata
CreatedDate, UpdatedDate
CreatedBy, UpdatedBy
```

### 5.4. Installments (Updated)

```sql
InstallmentId (int, PK)
InvoiceId (int, FK)
UserId (nvarchar, FK)

-- Installment Info
InstallmentNumber (int)           -- Kỳ thứ 1, 2, 3...12
TotalInstallments (int)           -- 12
Amount (decimal)                  -- Số tiền kỳ này
LateFee (decimal)                 -- Phí trễ hạn
PaidAmount (decimal)              -- Số tiền đã trả

-- Dates
DueDate (datetime)                -- Ngày đến hạn
PaidDate (datetime)               -- Ngày thanh toán thực tế

-- ⭐ Payment & Commission (NEW)
Status (int)                      -- 0=Pending, 1=Paid (Enum_PaidStatus)
PaymentMethod (int)               -- Phương thức thanh toán
TransactionRef (nvarchar)         -- Mã tham chiếu giao dịch
Note (nvarchar)                   -- Ghi chú

-- ⭐ KEY FIELDS
TransactionCode (nvarchar)        -- "INV20251015001_1" - KEY cho hoa hồng
InvoiceCode (nvarchar)            -- "INV20251015001"

-- Metadata
CreatedDate, UpdatedDate
```

### 5.5. UserTransactions (Commission Tracking)

```sql
Id (Guid, PK)                     -- MD5 hash để tránh trùng
UserId (nvarchar, FK)             -- User nhận tiền
UserIdIncurred (nvarchar, FK)     -- User gây ra transaction

-- Transaction Info
TransactionType (int)             -- 0-4 (Enum_TransactionType)
WalletType (int)                  -- 0-2 (Enum_WalletType)
CommissionType (int)              -- ⭐ 0-4 (Enum_CommissionType)

-- Amount
Amount (decimal)                  -- Số tiền
Fee (decimal)                     -- Phí
NetPay (decimal)                  -- Thực nhận = Amount - Fee

-- Reference
Code (nvarchar)                   -- InvoiceCode hoặc TransactionCode
Tx (nvarchar)                     -- Transaction hash (bank, momo...)
Note (nvarchar)                   -- Ghi chú

-- Status
Status (bit)                      -- True/False
IsConfirm (bit)                   -- Đã xác nhận chưa

-- Metadata
DateCreate (datetime)
AdminId (nvarchar)                -- Admin xử lý (nếu có)
```

### 5.6. Cart

```sql
CartId (int, PK)
UserId (nvarchar, FK)
ProductId (int, FK)
Quantity (int)
CartType (int)                    -- 0=TraGop, 1=DoiDiem, 2=GiaSi
DateAdded (datetime)
UpdatedDate (datetime)
```

### 5.7. UserBalances

```sql
BalanceId (int, PK)
UserId (nvarchar, FK)
WalletType (int)                  -- 0=ViTienMat, 1=ViMuaHang, 2=ViDiem
Balance (decimal)                 -- Số dư hiện tại
UpdatedDate (datetime)
```

---

## 🔄 6. API ENDPOINTS

### 6.1. Product APIs

```http
GET  /Product/GetAll?page=1&pageSize=20
GET  /Product/GetById/{id}
GET  /Product/GetByCategory/{categoryId}
GET  /Product/GetInstallment?page=1&pageSize=20
GET  /Product/GetPointsExchange?page=1&pageSize=20
GET  /Product/GetWholesale?page=1&pageSize=20
GET  /Product/GetFeatured
GET  /Product/GetHot
GET  /Product/GetNew
GET  /Product/Search?keyword=iphone
POST /Product/IncreaseView/{id}
GET  /Product/CalculateProductInstallment/{id}  ⭐ NEW
```

### 6.2. Checkout APIs

```http
POST /Checkout/CreateOrder
POST /Checkout/CalculateInstallment
GET  /Checkout/ValidateCart
POST /Checkout/GetShippingFee
```

**CreateOrder Request:**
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
  "installmentMonths": 12,
  "downPaymentPercent": 40,
  "paymentMethod": 2,      // 0=COD, 1=Banking, 2=Wallet
  "walletType": 0,         // 0=ViTienMat (nếu chọn Wallet)
  "customerNote": "Giao giờ hành chính"
}
```

### 6.3. Installment APIs

```http
GET  /Installment/GetByInvoice/{invoiceId}
GET  /Installment/GetByUser
GET  /Installment/GetOverdue
POST /Installment/PayInstallment
```

**PayInstallment Request:**
```json
{
  "installmentId": 123,
  "paymentMethod": "wallet"
}
```

---

## 📊 7. BUSINESS LOGIC

### 7.1. Logic tạo đơn hàng trả góp

```csharp
// CheckoutController.CreateOrder
CreateInstallmentOrder(userId, model)
{
    // 1. Validate & lấy giỏ hàng
    var cart = db.Cart.Where(c => c.UserId == userId && c.CartType == cartType);
    
    // 2. Tính tổng tiền
    var subTotal = cart.Sum(c => (c.Product.SalePrice ?? c.Product.Price) * c.Quantity);
    var shippingFee = CalculateShippingFee(model);
    var discount = 0m;
    var totalAmount = subTotal + shippingFee - discount;
    
    // 3. Tính trả góp
    var downPayment = totalAmount * model.DownPaymentPercent / 100;
    var installmentAmount = totalAmount - downPayment;
    var monthlyPayment = installmentAmount / model.InstallmentMonths;
    
    // 4. Xử lý thanh toán qua ví
    if (model.PaymentMethod == Enum_PaymentMethod.Wallet) {
        // Check số dư
        var balance = C_UserBalance.GetBalance(db, userId, model.WalletType);
        if (balance < totalAmount) return Error();
        
        // Trừ tiền
        C_UserBalance.Add_UserBalance(db, userId, userId, 
            Enum_TransactionType.TraGop, model.WalletType, 
            -totalAmount, 0, invoiceCode, DateTime.Now);
        
        paidStatus = Enum_PaidStatus.Paid;
        paidAmount = totalAmount;
    }
    
    // 5. Tạo Invoice
    var invoice = new Invoices {
        InvoiceCode = invoiceCode,
        UserId = userId,
        InvoiceType = model.CartType,
        TotalAmount = totalAmount,
        InstallmentMonths = model.InstallmentMonths,
        MonthlyPayment = monthlyPayment,
        DownPayment = downPayment,
        PaymentMethod = model.PaymentMethod,
        PaymentStatus = paidStatus,
        PaidAmount = paidAmount,
        OrderStatus = "Pending",
        CreatedDate = DateTime.Now
    };
    db.Invoices.Add(invoice);
    db.SaveChanges();
    
    // 6. Tạo InvoiceProducts
    foreach (var item in cart) {
        var invoiceProduct = new InvoiceProducts {
            InvoiceId = invoice.InvoiceId,
            ProductId = item.ProductId,
            Quantity = item.Quantity,
            UnitPrice = item.Product.SalePrice ?? item.Product.Price,
            TotalPrice = (item.Product.SalePrice ?? item.Product.Price) * item.Quantity
        };
        db.InvoiceProducts.Add(invoiceProduct);
    }
    
    // 7. Tạo 12 Installments
    for (int i = 1; i <= model.InstallmentMonths; i++) {
        var installment = new Installments {
            InvoiceId = invoice.InvoiceId,
            UserId = userId,
            InstallmentNumber = i,
            TotalInstallments = model.InstallmentMonths,
            Amount = monthlyPayment,
            DueDate = DateTime.Now.AddMonths(i),
            Status = Enum_PaidStatus.Unpaid,
            TransactionCode = $"{invoiceCode}_{i}",  // ⭐ KEY
            InvoiceCode = invoiceCode,
            CreatedDate = DateTime.Now
        };
        db.Installments.Add(installment);
    }
    
    // 8. Xóa giỏ hàng
    db.Cart.RemoveRange(cart);
    
    // 9. SaveChanges
    db.SaveChanges();
    
    return Success(invoice);
}
```

---

### 7.2. Logic thanh toán kỳ trả góp + Hoa hồng tự động

```csharp
// InstallmentController.PayInstallment
PayInstallment(userId, model)
{
    // 1. Lấy installment
    var installment = db.Installments.Find(model.InstallmentId);
    
    // 2. Validate
    if (installment.UserId != userId) return Error("Không có quyền");
    if (installment.Status == Enum_PaidStatus.Paid) return Error("Đã thanh toán");
    
    // 3. Check số dư
    var wallet = Enum_WalletType.ViTienMat;
    var balance = C_UserBalance.GetBalance(db, userId, wallet);
    if (balance < installment.Amount) return Error("Số dư không đủ");
    
    // 4. Trừ tiền ví
    C_UserBalance.Add_UserBalance(db, userId, userId,
        Enum_TransactionType.TraGop, wallet,
        -installment.Amount, 0,
        installment.TransactionCode, DateTime.Now);
    
    // 5. Cập nhật installment
    installment.Status = Enum_PaidStatus.Paid;
    installment.PaidAmount = installment.Amount;
    installment.PaidDate = DateTime.Now;
    installment.PaymentMethod = Enum_PaymentMethod.Wallet;
    
    // 6. ⭐ CHẠY HOA HỒNG TỰ ĐỘNG (5 loại)
    Task.Run(() => C_Commission.Add_CommissionTraGop(db, installment));
    //   → RefundBonus: 100% vào ViMuaHang (user)
    //   → ReferralBonus: 20% vào ViTienMat (sponsor)
    //   → OfficeBonus: 10% vào ViTienMat (office)
    //   → OfficeReferralBonus: 10% vào ViTienMat (office sponsor)
    //   → OfficeManageBonus: 10% của #4 (office manager)
    
    // 7. Check xem đã trả hết 12 kỳ chưa
    var invoice = db.Invoices.Find(installment.InvoiceId);
    var allInstallments = db.Installments.Where(i => i.InvoiceId == invoice.InvoiceId);
    
    if (allInstallments.All(i => i.Status == Enum_PaidStatus.Paid)) {
        invoice.OrderStatus = "Completed";
        invoice.PaymentStatus = Enum_PaidStatus.Paid;
        invoice.PaidAmount = invoice.TotalAmount;
    }
    
    // 8. SaveChanges
    db.SaveChanges();
    
    return Success();
}
```

---

### 7.3. Logic tính toán trả góp động

```csharp
// ProductController.CalculateProductInstallment
CalculateProductInstallment(productId)
{
    // 1. Lấy product
    var product = db.Products.Find(productId);
    if (product == null || product.IsInstallment != true) 
        return Error();
    
    // 2. Lấy giá
    var productPrice = product.SalePrice ?? product.Price;
    var installmentMonths = product.InstallmentMonths ?? 12;
    var minPercent = product.MinDownPaymentPercent ?? 40;
    var maxPercent = product.MaxDownPaymentPercent ?? 60;
    
    // 3. Tạo list options
    var options = new List<object>();
    
    for (int percent = minPercent; percent <= maxPercent; percent += 10) {
        var downPayment = productPrice * percent / 100;
        var remainingAmount = productPrice - downPayment;
        var monthlyPayment = remainingAmount / installmentMonths;
        var refundPerMonth = monthlyPayment; // 100% hoàn tiền
        
        options.Add(new {
            DownPaymentPercent = percent,
            DownPayment = downPayment,
            RemainingAmount = remainingAmount,
            MonthlyPayment = monthlyPayment,
            InstallmentMonths = installmentMonths,
            RefundPerMonth = refundPerMonth,
            TotalRefund = refundPerMonth * installmentMonths
        });
    }
    
    // 4. Return
    return Success(new {
        ProductId = product.ProductId,
        ProductName = product.ProductName,
        ProductPrice = productPrice,
        InstallmentMonths = installmentMonths,
        MinDownPaymentPercent = minPercent,
        MaxDownPaymentPercent = maxPercent,
        Options = options
    });
}
```

---

### 7.4. Logic kiểm tra trả góp quá hạn

```csharp
// Background Job - chạy hàng ngày
CheckOverdueInstallments()
{
    var today = DateTime.Now.Date;
    
    // Lấy các kỳ chưa thanh toán và quá hạn
    var overdueInstallments = db.Installments
        .Where(i => i.Status == Enum_PaidStatus.Unpaid && i.DueDate < today)
        .ToList();
    
    foreach (var installment in overdueInstallments) {
        // Gửi thông báo
        SendNotification(installment.UserId, 
            $"Kỳ trả góp số {installment.InstallmentNumber} đã quá hạn");
        
        // Cập nhật trạng thái invoice
        var invoice = db.Invoices.Find(installment.InvoiceId);
        if (invoice.OrderStatus != "Overdue") {
            invoice.OrderStatus = "Overdue";
        }
    }
    
    db.SaveChanges();
}
```

---

## ⚙️ 8. CONFIGURATION

### C_Config.cs
```csharp
public static string PassDb = "07122005Ab";
public static string KeyJWT = "895B58E4-EADC-4492-9493-6106256439EE";
public static string DefaultSponsor = "root";
public static bool RequiredVerifyEmail = false;
public static string Domain = "http://abc.com";
```

---

## ✅ 9. COMPLETED FEATURES

### Backend ✅
- [x] Hệ thống đăng ký/đăng nhập với JWT
- [x] Hệ thống referral (MLM) với Node Pattern
- [x] Hệ thống office (văn phòng) với Node Pattern
- [x] CRUD Products với 3 loại (Trả góp, Đổi điểm, Giá sỉ)
- [x] CRUD Cart với 3 CartType
- [x] Tạo đơn hàng trả góp với thanh toán qua ví
- [x] Thanh toán kỳ trả góp
- [x] **⭐ Hệ thống hoa hồng tự động 5 loại (C_Commission)**
- [x] **⭐ Quản lý ví & giao dịch (C_UserBalance)**
- [x] **⭐ API tính toán trả góp động (CalculateProductInstallment)**
- [x] KYC submission
- [x] Banner management
- [x] Notification system (mock data)

### Database ✅
- [x] 18 bảng với "soft" foreign keys
- [x] Node Pattern cho hierarchical data
- [x] **⭐ AspNetUsers: IsOffice, OfficeNode, OfficeSponsorId**
- [x] **⭐ Products: MinDownPaymentPercent, MaxDownPaymentPercent**
- [x] **⭐ Invoices: PaymentMethod, PaymentStatus, PaidAmount, OfficeId**
- [x] **⭐ Installments: Status, PaymentMethod, TransactionCode, InvoiceCode**
- [x] **⭐ UserTransactions: CommissionType**

---

## 📝 10. TODO - TASKS CẦN IMPLEMENT

### Backend (Pending)
- [ ] Background job kiểm tra trả góp quá hạn (scheduled task)
- [ ] API thanh toán nhiều kỳ cùng lúc
- [ ] API xem lịch sử hoa hồng theo loại
- [ ] API thống kê hoa hồng theo tháng/năm
- [ ] Validation cho MinDownPaymentPercent/MaxDownPaymentPercent
- [ ] Email notification khi quá hạn
- [ ] SMS notification khi gần đến hạn

### Frontend (Pending)
- [ ] Implement popup chọn % trả trước (call API CalculateProductInstallment)
- [ ] Logic ẩn/hiện nút dựa vào MaxDownPaymentPercent
- [ ] Trang quản lý đơn hàng với màu sắc theo trạng thái
- [ ] Trang chi tiết kỳ trả góp với button thanh toán
- [ ] Hiển thị lịch sử hoa hồng theo loại
- [ ] Dashboard thống kê hoa hồng

### Business Logic (Clarification Needed)
- [ ] Chính sách phạt khi trả góp quá hạn (LateFee calculation)
- [ ] Logic tích điểm từ đơn hàng (% points reward)
- [ ] Điều kiện mua giá sỉ (MinWholesaleQty enforcement)
- [ ] Logic gán Office cho Invoice (geography-based? manual?)

---

## 📞 11. CONTACT & NOTES

**Ngày tạo:** 2025-10-15  
**Người tạo:** AI Assistant  
**Phiên bản:** 2.0  

**Major Updates:**
- ✅ Hệ thống hoa hồng tự động 5 loại (C_Commission)
- ✅ Quản lý ví & giao dịch (C_UserBalance)
- ✅ Payment Methods & Status (3 phương thức, 2 trạng thái)
- ✅ Office System (3 cấp độ hoa hồng văn phòng)
- ✅ TransactionCode mechanism (tracking & anti-duplicate)
- ✅ Dynamic Installment Calculation API
- ✅ Updated database schema với tất cả fields mới

**Notes:**
- Document này đã được cập nhật với TẤT CẢ logic mới nhất
- Tất cả commission được chạy tự động khi thanh toán kỳ
- TransactionCode đảm bảo không chạy trùng hoa hồng
- Frontend cần call API CalculateProductInstallment để hiển thị popup động

---

## 📚 12. TÀI LIỆU THAM KHẢO

- **Database Schema:** `Backend/API/database/DATABASE_ASCII.txt`
- **API Documentation:** `Backend/API/API_DOCUMENTATION.md`
- **Enum Definitions:** `Backend/API/Core/Enum.cs`
- **Commission Helper:** `Backend/API/Core/C_Commission.cs`
- **Balance Helper:** `Backend/API/Core/C_UserBalance.cs`
- **Controllers:** `Backend/API/API/Controllers/`
- **Frontend Services:** `Frontend/Web/UTOTraGop/UTOTraGop/Services/`

---

**END OF DOCUMENT - VERSION 2.0**
