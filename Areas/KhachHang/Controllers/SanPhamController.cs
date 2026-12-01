using QuanAoShop.Models;
using QuanAoShop.Services;
using Microsoft.AspNetCore.Mvc;

namespace QuanAoShop.Areas.KhachHang.Controllers
{
    [Area("KhachHang")]
    public class SanPhamController : Controller
    {
        private readonly SanPhamService _sanPham;
        private readonly DanhMucService _dm;

        public SanPhamController(SanPhamService sanPham, DanhMucService dm)
        {
            _sanPham = sanPham;
            _dm = dm;
        }

        // Danh sách sản phẩm: lọc theo danh mục, từ khóa, sắp xếp
        [HttpGet]
        public IActionResult Index(int? maDanhMuc, string? keyword, string? sort)
        {
            var vm = new SanPhamListVM
            {
                MaDanhMuc = maDanhMuc,
                Keyword = keyword,
                Sort = sort,
                TenDanhMuc = maDanhMuc.HasValue ? _dm.LayTheoMa(maDanhMuc.Value)?.TenDanhMuc : null,
                Items = _sanPham.DanhSach(maDanhMuc, keyword, sort)
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var g = _sanPham.LayTheoMa(id);
            if (g == null || !g.Hien) return NotFound();
            ViewBag.LienQuan = _sanPham.LienQuan(g.MaDanhMuc, g.MaSanPham, 4);
            return View(g);
        }
    }
}
