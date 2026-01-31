namespace WarehouseWeb.Models
{
    // Model for sp_BanHang
    public class BanHangModel
    {
        public string MADH { get; set; } = "";
        public string MAKH { get; set; } = "";
        public string MAKHO { get; set; } = "";
        public string MASP { get; set; } = "";
        public int SOLUONG { get; set; }
        public decimal GIABAN { get; set; }
    }

    // Model for sp_HuyDonBan
    public class HuyDonBanModel
    {
        public string MADH { get; set; } = "";
    }

    // Model for sp_TaoDonMua
    public class TaoDonMuaModel
    {
        public string MADM { get; set; } = "";
        public string MANCC { get; set; } = "";
        public string MAKHO { get; set; } = "";
        public string MASP { get; set; } = "";
        public int SOLUONG { get; set; }
        public decimal GIAMUA { get; set; }
    }

    // Model for sp_DieuChinhKho
    public class DieuChinhKhoModel
    {
        public string MAKHO { get; set; } = "";
        public string MASP { get; set; } = "";
        public int SOLUONG { get; set; }
    }

    // Model for sp_ChuyenKho
    public class ChuyenKhoModel
    {
        public string KHO_DI { get; set; } = "";
        public string KHO_DEN { get; set; } = "";
        public string MASP { get; set; } = "";
        public int SOLUONG { get; set; }
    }
}
