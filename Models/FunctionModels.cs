namespace WarehouseWeb.Models
{
    // Model for fn_TongTienDonBan
    public class TongTienDonBanModel
    {
        public string MADH { get; set; } = "";
    }

    // Model for fn_TongTienDonMua
    public class TongTienDonMuaModel
    {
        public string MADM { get; set; } = "";
    }

    // Model for fn_KiemTraTonKho
    public class KiemTraTonKhoModel
    {
        public string MAKHO { get; set; } = "";
        public string MASP { get; set; } = "";
    }

    // Model for fn_DoanhThuNgay
    public class DoanhThuNgayModel
    {
        public DateTime Ngay { get; set; } = DateTime.Today;
    }

    // Result Models
    public class ExecutionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public object? Data { get; set; }
    }
}
