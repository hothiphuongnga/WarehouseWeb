using Microsoft.AspNetCore.Mvc;
using WarehouseWeb.Models;
using WarehouseWeb.Services;

namespace WarehouseWeb.Controllers
{
    public class StoredProcedureController : Controller
    {
        private readonly DatabaseService _dbService;

        public StoredProcedureController(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.KhoHang = await _dbService.GetKhoHang();
            ViewBag.SanPham = await _dbService.GetSanPham();
            ViewBag.KhachHang = await _dbService.GetKhachHang();
            ViewBag.NhaCungCap = await _dbService.GetNhaCungCap();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BanHang(BanHangModel model)
        {
            var sqlCommand = $"EXEC sp_BanHang @MADH='{model.MADH}', @MAKH='{model.MAKH}', @MAKHO='{model.MAKHO}', @MASP='{model.MASP}', @SOLUONG={model.SOLUONG}, @GIABAN={model.GIABAN}";
            var result = await _dbService.ExecuteBanHang(
                model.MADH, model.MAKH, model.MAKHO, model.MASP, model.SOLUONG, model.GIABAN);
            
            TempData["Success"] = result.success;
            TempData["Message"] = result.message;
            TempData["SqlCommand"] = sqlCommand;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> HuyDonBan(HuyDonBanModel model)
        {
            var sqlCommand = $"EXEC sp_HuyDonBan @MADH='{model.MADH}'";
            var result = await _dbService.ExecuteHuyDonBan(model.MADH);
            
            TempData["Success"] = result.success;
            TempData["Message"] = result.message;
            TempData["SqlCommand"] = sqlCommand;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> TaoDonMua(TaoDonMuaModel model)
        {
            var sqlCommand = $"EXEC sp_TaoDonMua @MADM='{model.MADM}', @MANCC='{model.MANCC}', @MAKHO='{model.MAKHO}', @MASP='{model.MASP}', @SOLUONG={model.SOLUONG}, @GIAMUA={model.GIAMUA}";
            var result = await _dbService.ExecuteTaoDonMua(
                model.MADM, model.MANCC, model.MAKHO, model.MASP, model.SOLUONG, model.GIAMUA);
            
            TempData["Success"] = result.success;
            TempData["Message"] = result.message;
            TempData["SqlCommand"] = sqlCommand;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DieuChinhKho(DieuChinhKhoModel model)
        {
            var sqlCommand = $"EXEC sp_DieuChinhKho @MAKHO='{model.MAKHO}', @MASP='{model.MASP}', @SOLUONG={model.SOLUONG}";
            var result = await _dbService.ExecuteDieuChinhKho(
                model.MAKHO, model.MASP, model.SOLUONG);
            
            TempData["Success"] = result.success;
            TempData["Message"] = result.message;
            TempData["SqlCommand"] = sqlCommand;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ChuyenKho(ChuyenKhoModel model)
        {
            var sqlCommand = $"EXEC sp_ChuyenKho @KHO_DI='{model.KHO_DI}', @KHO_DEN='{model.KHO_DEN}', @MASP='{model.MASP}', @SOLUONG={model.SOLUONG}";
            var result = await _dbService.ExecuteChuyenKho(
                model.KHO_DI, model.KHO_DEN, model.MASP, model.SOLUONG);
            
            TempData["Success"] = result.success;
            TempData["Message"] = result.message;
            TempData["SqlCommand"] = sqlCommand;
            return RedirectToAction("Index");
        }
    }
}
