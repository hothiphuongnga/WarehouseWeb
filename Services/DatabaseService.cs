using Microsoft.Data.SqlClient;
using Dapper;

namespace WarehouseWeb.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? "Server=localhost;Database=QUANLYTONKHO;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // Execute Stored Procedures
        public async Task<(bool success, string message)> ExecuteBanHang(string madh, string makh, string makho, string masp, int soluong, decimal giaban)
        {
            try
            {
                using var connection = GetConnection();
                await connection.ExecuteAsync("sp_BanHang", 
                    new { MADH = madh, MAKH = makh, MAKHO = makho, MASP = masp, SOLUONG = soluong, GIABAN = giaban },
                    commandType: System.Data.CommandType.StoredProcedure);
                return (true, "Thực thi sp_BanHang thành công!");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<(bool success, string message)> ExecuteHuyDonBan(string madh)
        {
            try
            {
                using var connection = GetConnection();
                await connection.ExecuteAsync("sp_HuyDonBan", 
                    new { MADH = madh },
                    commandType: System.Data.CommandType.StoredProcedure);
                return (true, "Thực thi sp_HuyDonBan thành công!");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<(bool success, string message)> ExecuteTaoDonMua(string madm, string mancc, string makho, string masp, int soluong, decimal giamua)
        {
            try
            {
                using var connection = GetConnection();
                await connection.ExecuteAsync("sp_TaoDonMua", 
                    new { MADM = madm, MANCC = mancc, MAKHO = makho, MASP = masp, SOLUONG = soluong, GIAMUA = giamua },
                    commandType: System.Data.CommandType.StoredProcedure);
                return (true, "Thực thi sp_TaoDonMua thành công!");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<(bool success, string message)> ExecuteDieuChinhKho(string makho, string masp, int soluong)
        {
            try
            {
                using var connection = GetConnection();
                await connection.ExecuteAsync("sp_DieuChinhKho", 
                    new { MAKHO = makho, MASP = masp, SOLUONG = soluong },
                    commandType: System.Data.CommandType.StoredProcedure);
                return (true, "Thực thi sp_DieuChinhKho thành công!");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<(bool success, string message)> ExecuteChuyenKho(string khoDi, string khoDen, string masp, int soluong)
        {
            try
            {
                using var connection = GetConnection();
                await connection.ExecuteAsync("sp_ChuyenKho", 
                    new { KHO_DI = khoDi, KHO_DEN = khoDen, MASP = masp, SOLUONG = soluong },
                    commandType: System.Data.CommandType.StoredProcedure);
                return (true, "Thực thi sp_ChuyenKho thành công!");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}");
            }
        }

        // Execute Functions
        public async Task<(bool success, string message, decimal? result)> ExecuteTongTienDonBan(string madh)
        {
            try
            {
                using var connection = GetConnection();
                var result = await connection.QueryFirstOrDefaultAsync<decimal>(
                    "SELECT dbo.fn_TongTienDonBan(@MADH)", 
                    new { MADH = madh });
                return (true, $"Tổng tiền đơn bán {madh}: {result:N0} VNĐ", result);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}", null);
            }
        }

        public async Task<(bool success, string message, decimal? result)> ExecuteTongTienDonMua(string madm)
        {
            try
            {
                using var connection = GetConnection();
                var result = await connection.QueryFirstOrDefaultAsync<decimal>(
                    "SELECT dbo.fn_TongTienDonMua(@MADM)", 
                    new { MADM = madm });
                return (true, $"Tổng tiền đơn mua {madm}: {result:N0} VNĐ", result);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}", null);
            }
        }

        public async Task<(bool success, string message, int? result)> ExecuteKiemTraTonKho(string makho, string masp)
        {
            try
            {
                using var connection = GetConnection();
                var result = await connection.QueryFirstOrDefaultAsync<int>(
                    "SELECT dbo.fn_KiemTraTonKho(@MAKHO, @MASP)", 
                    new { MAKHO = makho, MASP = masp });
                return (true, $"Tồn kho sản phẩm {masp} tại kho {makho}: {result} đơn vị", result);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}", null);
            }
        }

        public async Task<(bool success, string message, decimal? result)> ExecuteDoanhThuNgay(DateTime ngay)
        {
            try
            {
                using var connection = GetConnection();
                var result = await connection.QueryFirstOrDefaultAsync<decimal>(
                    "SELECT dbo.fn_DoanhThuNgay(@Ngay)", 
                    new { Ngay = ngay });
                return (true, $"Doanh thu ngày {ngay:dd/MM/yyyy}: {result:N0} VNĐ", result);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}", null);
            }
        }

        // Get data for dropdowns
        public async Task<IEnumerable<dynamic>> GetKhoHang()
        {
            using var connection = GetConnection();
            return await connection.QueryAsync("SELECT MAKHO, TENKHO FROM KHOHANG");
        }

        public async Task<IEnumerable<dynamic>> GetSanPham()
        {
            using var connection = GetConnection();
            return await connection.QueryAsync("SELECT MASP, TENSP FROM SANPHAM");
        }

        public async Task<IEnumerable<dynamic>> GetKhachHang()
        {
            using var connection = GetConnection();
            return await connection.QueryAsync("SELECT MAKH, TENKH FROM KHACHHANG");
        }

        public async Task<IEnumerable<dynamic>> GetNhaCungCap()
        {
            using var connection = GetConnection();
            return await connection.QueryAsync("SELECT MANCC, TENNCC FROM NHACUNGCAP");
        }

        public async Task<IEnumerable<dynamic>> GetDonHang()
        {
            using var connection = GetConnection();
            return await connection.QueryAsync("SELECT MADH FROM DONBAN ORDER BY MADH");
        }

        public async Task<IEnumerable<dynamic>> GetDonMua()
        {
            using var connection = GetConnection();
            return await connection.QueryAsync("SELECT MADM FROM DONMUA ORDER BY MADM");
        }
    }
}
