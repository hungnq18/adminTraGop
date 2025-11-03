using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class C_Commission
    {
        // Đưa vào chỗ thanh toán kỳ
        // Task.Run(()=> C_Commission.Add_CommissionTraGop(de, iv));
        
        // ═══════════════════════════════════════════════════════════════════════════════
        // HỆ THỐNG HOA HỒNG TỰ ĐỘNG - CHẠY KHI THANH TOÁN KỲ TRẢ GÓP
        // ═══════════════════════════════════════════════════════════════════════════════
        // 
        // ⚠️ QUAN TRỌNG: Hoa hồng CHỈ tính trên số tiền trả góp mỗi kỳ (iv.PaidAmount),
        //                KHÔNG tính trên phần trả trước (down payment)
        //
        // Ví dụ:
        //   Đơn hàng: 25,500,000đ
        //   ├─> Trả trước 40%: 10,200,000đ ❌ KHÔNG có hoa hồng
        //   └─> Trả góp 12 tháng: 15,300,000đ ✅ CÓ hoa hồng
        //       └─> Mỗi kỳ: 1,275,000đ ← Base tính hoa hồng
        //
        // Sử dụng:
        //   Task.Run(() => C_Commission.Add_CommissionTraGop(de, installment));
        //
        // ═══════════════════════════════════════════════════════════════════════════════
        public static void Add_CommissionTraGop(DataEntities de, Installments iv)
        {
            if (iv.Status == Enum_PaidStatus.Unpaid) 
                return;

            RefundBonus(de, iv);
            ReferralBonus(de, iv);

            var od = de.Invoices.Single(p => p.InvoiceId == iv.InvoiceId);
            var office = de.AspNetUsers.AsNoTracking().FirstOrDefault(p => p.Id == od.OfficeId);
            if (office != null && office.IsOffice == true)
            {
                OfficeBonus(de, iv, office);
                OfficeReferralBonus(de, iv, office);
            }
        }

        // 1. HOÀN TIỀN 100% - Vào Ví mua hàng
        // Tính trên: iv.PaidAmount (số tiền kỳ đó)
        // Ví dụ: Kỳ 1 = 1,275,000đ → Hoàn 1,275,000đ
        public static void RefundBonus(DataEntities de, Installments iv)
        {
            if (de.UserTransactions.Any(p => p.Code == iv.TransactionCode && p.CommissionType == Enum_CommissionType.HoanTien))
                return;

            var percent = 1; // 100%
            var bonus = (iv.PaidAmount * percent); // CHỈ tính trên PaidAmount, KHÔNG tính trên DownPayment
            var wallet = Enum_WalletType.ViMuaHang;
            C_UserBalance.Add_UserBalance(de, iv.UserId, iv.UserId, Enum_TransactionType.HoaHong, wallet, bonus, 0, iv.TransactionCode, iv.PaidDate, typeCommission: Enum_CommissionType.HoanTien);
        }
        // 2. HOA HỒNG GIỚI THIỆU 20% - Vào Ví tiền mặt (Sponsor)
        // Tính trên: iv.PaidAmount (số tiền kỳ đó)
        // Ví dụ: Kỳ 1 = 1,275,000đ → Sponsor nhận 255,000đ
        public static void ReferralBonus(DataEntities de, Installments iv)
        {
            if (de.UserTransactions.Any(p => p.Code == iv.TransactionCode && p.CommissionType == Enum_CommissionType.GioiThieu))
                return;

            var user = de.AspNetUsers.AsNoTracking().Single(p => p.Id == iv.UserId);
            if (string.IsNullOrEmpty(user.SponsorId)) return;

            var percent = 0.2m; // 20%
            var bonus = (iv.PaidAmount * percent); // CHỈ tính trên PaidAmount, KHÔNG tính trên DownPayment
            var wallet = Enum_WalletType.ViTienMat;
            C_UserBalance.Add_UserBalance(de, user.SponsorId, iv.UserId, Enum_TransactionType.HoaHong, wallet, bonus, 0, iv.TransactionCode, iv.PaidDate, typeCommission: Enum_CommissionType.GioiThieu);
        }
        // 3. HOA HỒNG VĂN PHÒNG 10% - Vào Ví tiền mặt (Office)
        // Tính trên: iv.PaidAmount (số tiền kỳ đó)
        // Ví dụ: Kỳ 1 = 1,275,000đ → Office nhận 127,500đ
        public static void OfficeBonus(DataEntities de, Installments iv, AspNetUsers office)
        {
            if (de.UserTransactions.Any(p => p.Code == iv.TransactionCode && p.CommissionType == Enum_CommissionType.VanPhong))
                return;

            var percent = 0.1m; // 10%
            var bonus = (iv.PaidAmount * percent); // CHỈ tính trên PaidAmount, KHÔNG tính trên DownPayment
            var wallet = Enum_WalletType.ViTienMat;
            C_UserBalance.Add_UserBalance(de, office.Id, iv.UserId, Enum_TransactionType.HoaHong, wallet, bonus, 0, iv.TransactionCode, iv.PaidDate, typeCommission: Enum_CommissionType.VanPhong);
        }

        // 4. HOA HỒNG GIỚI THIỆU VĂN PHÒNG 10% - Vào Ví tiền mặt (Office Sponsor)
        // Tính trên: iv.PaidAmount (số tiền kỳ đó)
        // Ví dụ: Kỳ 1 = 1,275,000đ → Office Sponsor nhận 127,500đ
        public static void OfficeReferralBonus(DataEntities de, Installments iv, AspNetUsers office)
        {
            if (de.UserTransactions.Any(p => p.Code == iv.TransactionCode && p.CommissionType == Enum_CommissionType.GioiThieu))
                return;
            if (office.OfficeSponsorId == null) return;

            var percent = 0.1m; // 10%
            var bonus = (iv.PaidAmount * percent); // CHỈ tính trên PaidAmount, KHÔNG tính trên DownPayment
            var wallet = Enum_WalletType.ViTienMat;
            C_UserBalance.Add_UserBalance(de, office.OfficeSponsorId, iv.UserId, Enum_TransactionType.HoaHong, wallet, bonus, 0, iv.TransactionCode, iv.PaidDate, typeCommission: Enum_CommissionType.GioiThieu);

            // tiếp tục hoa hồng quản lý
            OfficeManageBonus(de, iv, office, bonus);
        }
        // 5. HOA HỒNG QUẢN LÝ 10% (của #4) - Vào Ví tiền mặt (Office Manager)
        // Tính trên: 10% của OfficeReferralBonus (= 1% của iv.PaidAmount)
        // Ví dụ: Kỳ 1 = 1,275,000đ → Office Manager nhận 12,750đ
        public static void OfficeManageBonus(DataEntities de, Installments iv, AspNetUsers office, decimal? amounnt)
        {
            if (de.UserTransactions.Any(p => p.Code == iv.TransactionCode && p.CommissionType == Enum_CommissionType.QuanLy))
                return;

            if (office.OfficeSponsorId == null) return;

            var user = de.AspNetUsers.AsNoTracking().FirstOrDefault(p => p.Id == office.OfficeSponsorId);
            if (user == null) return;

            var percent = 0.1m; // 10% của OfficeReferralBonus (= 1% của iv.PaidAmount)
            var bonus = (amounnt * percent); // amounnt = OfficeReferralBonus đã tính từ iv.PaidAmount
            var wallet = Enum_WalletType.ViTienMat;
            C_UserBalance.Add_UserBalance(de, user.OfficeSponsorId, iv.UserId, Enum_TransactionType.HoaHong, wallet, bonus, 0, iv.TransactionCode, iv.PaidDate, typeCommission: Enum_CommissionType.QuanLy);
        }
    }
}
