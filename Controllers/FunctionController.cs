using Microsoft.AspNetCore.Mvc;
using WarehouseWeb.Models;
using WarehouseWeb.Services;

namespace WarehouseWeb.Controllers
{
    public class FunctionController : Controller
    {
        private readonly DatabaseService _dbService;

        public FunctionController(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public async Task<IActionResult> Index()
        {
            // Load dropdown data
            ViewBag.Kho = await _dbService.GetKhoHang();
            ViewBag.SanPham = await _dbService.GetSanPham();
            ViewBag.DonHang = await _dbService.GetDonHang();
            ViewBag.DonMua = await _dbService.GetDonMua();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> TongTienDonBan(TongTienDonBanModel model)
        {
            var sqlCommand = $"SELECT dbo.fn_TongTienDonBan('{model.MADH}')";
            var result = await _dbService.ExecuteTongTienDonBan(model.MADH);
            
            TempData["Success"] = result.success;
            TempData["Message"] = result.message;
            TempData["SqlCommand"] = sqlCommand;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> TongTienDonMua(TongTienDonMuaModel model)
        {
            var sqlCommand = $"SELECT dbo.fn_TongTienDonMua('{model.MADM}')";
            var result = await _dbService.ExecuteTongTienDonMua(model.MADM);
            
            TempData["Success"] = result.success;
            TempData["Message"] = result.message;
            TempData["SqlCommand"] = sqlCommand;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> KiemTraTonKho(KiemTraTonKhoModel model)
        {
            var sqlCommand = $"SELECT dbo.fn_KiemTraTonKho('{model.MAKHO}', '{model.MASP}')";
            var result = await _dbService.ExecuteKiemTraTonKho(model.MAKHO, model.MASP);
            
            TempData["Success"] = result.success;
            TempData["Message"] = result.message;
            TempData["SqlCommand"] = sqlCommand;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DoanhThuNgay(DoanhThuNgayModel model)
        {
            var sqlCommand = $"SELECT dbo.fn_DoanhThuNgay('{model.Ngay:yyyy-MM-dd}')";
            var result = await _dbService.ExecuteDoanhThuNgay(model.Ngay);
            
            TempData["Success"] = result.success;
            TempData["Message"] = result.message;
            TempData["SqlCommand"] = sqlCommand;
            return RedirectToAction("Index");
        }
    }
}
