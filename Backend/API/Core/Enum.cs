using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Enum_Database
    {
        public static int Main = 0;
        public static List<string> Label = new List<string> { "UTOTraGop"};
    }
    public class Enum_CartType
    {
        public static int TraGop = 0;
        public static int DoiDiem = 1;
        public static int GiaSi = 2;
        public static List<string> Label = new List<string> { "Trả góp","Đổi điểm", "Giá sỉ" };
    }
    public class Enum_TransactionType
    {
        public static int NapTien = 0;
        public static int RutTien = 1;
        public static int ChuyenTien = 2;
        public static int HoaHong = 3;
        public static int TraGop = 4;
        public static List<string> Label = new List<string> { 
            "Nạp tiền", "Rút tiền","Chuyển tiền", "Hoa hồng" , "Trả góp"
        };
    }
    public class Enum_WalletType
    {
        public static int ViTienMat = 0;
        public static int ViMuaHang = 1;
        public static int ViDiem = 2;
        public static List<string> Label = new List<string> { "Ví tiền mặt", "Ví mua hàng", "Ví điểm" };
        public static List<bool> IsNapTien = new List<bool> { true, false, false };
        public static List<bool> IsRutTien = new List<bool> { true, false, false };
        public static List<bool> IsChuyenTien = new List<bool> { true, false, false };
        public static List<bool> IsMuaHang = new List<bool> { true, true, true };
        public static List<bool> IsTraGop = new List<bool> { true,false ,false};
    }
    public class Enum_PaymentMethod
    {
        public static int COD = 0;
        public static int Banking = 1;
        public static int Wallet = 2;
        public static List<string> Label = new List<string> { "Thanh toán khi nhận hàng (COD)", "Chuyển khoản ngân hàng", "Thanh toán qua ví" };
    }
    public class Enum_PaidStatus
    {
        public static int Unpaid = 0;
        public static int Paid = 1;
        public static List<string> Label = new List<string> { "Chưa thanh toán", "Đã thanh toán" };
    }
    public class Enum_CommissionType
    {
        public static int HoanTien = 0;
        public static int GioiThieu = 1;
        public static int VanPhong = 2;
        public static int VanPhongGioiThieu = 3;
        public static int QuanLy = 4;
        public static List<string> Label = new List<string> { 
            "Hoàn tiền mua sắm", "Hoa hồng giới thiệu", "Hoa hồng văn phòng", "Giới thiệu văn phòng" , "Hoa hồng quản lý"
        };
    }
}
