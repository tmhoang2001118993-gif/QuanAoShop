using QuanAoShop.Models;
using QuanAoShop.Services;
using Microsoft.AspNetCore.Mvc;

namespace QuanAoShop.Areas.KhachHang.Controllers
{
    [Area("KhachHang")]
    public class HomeController : Controller
    {
        private readonly SanPhamService _sanPham;

        public HomeController(SanPhamService sanPham) { _sanPham = sanPham; }

        // Trang chủ: giới thiệu shop + banner ảnh động (không liệt kê sản phẩm)
        [HttpGet]
        public IActionResult Index() => View();

        // Tìm kiếm theo tên / thương hiệu (form GET -> /Home/Search)
        [HttpGet]
        public IActionResult Search(string? keyword)
        {
            ViewBag.Keyword = keyword ?? "";
            var ds = string.IsNullOrWhiteSpace(keyword)
                ? new List<SanPham>()
                : _sanPham.DanhSach(null, keyword, null);
            return View(ds);
        }

        [HttpGet]
        public IActionResult Contact() => View();

        [HttpPost]
        public IActionResult Contact(string email, string noidung)
        {
            ViewBag.Email = email;
            ViewBag.NoiDung = noidung;
            ViewBag.DaGui = true;
            return View();
        }

        public IActionResult Error() => View();
    }
}
