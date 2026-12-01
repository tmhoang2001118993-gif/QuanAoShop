using QuanAoShop.Filters;
using QuanAoShop.Models;
using QuanAoShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace QuanAoShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminOnly]
    public class AdminController : Controller
    {
        private static readonly string[] DuoiAnh = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        private const long MaxAnh = 3 * 1024 * 1024; // 3 MB

        private readonly SanPhamService _sanPham;
        private readonly DanhMucService _dm;
        private readonly DonHangService _dh;
        private readonly IWebHostEnvironment _env;

        public AdminController(SanPhamService sanPham, DanhMucService dm, DonHangService dh, IWebHostEnvironment env)
        {
            _sanPham = sanPham;
            _dm = dm;
            _dh = dh;
            _env = env;
        }

        // ---------- Tổng quan ----------
        [HttpGet]
        public IActionResult Index() => View(_dh.ThongKe());

        // ---------- Sản phẩm ----------
        [HttpGet]
        public IActionResult SanPhamList(string? keyword)
        {
            ViewBag.Keyword = keyword;
            return View(_sanPham.DanhSach(null, keyword, null, chiHienThi: false));
        }

        private void NapDanhMuc(int? chon = null) =>
            ViewBag.DanhMuc = new SelectList(_dm.DanhSach(), "MaDanhMuc", "TenDanhMuc", chon);

        [HttpGet]
        public IActionResult SanPhamCreate()
        {
            NapDanhMuc();
            ViewBag.TieuDe = "Thêm sản phẩm mới";
            return View("SanPhamForm", new SanPham { Sizes = "S,M,L,XL", Hien = true });
        }

        [HttpPost]
        public IActionResult SanPhamCreate(SanPham g, IFormFile? anh)
        {
            var loiAnh = KiemTraAnh(anh);
            if (loiAnh != null) ModelState.AddModelError("", loiAnh);

            if (!ModelState.IsValid)
            {
                NapDanhMuc(g.MaDanhMuc);
                ViewBag.TieuDe = "Thêm sản phẩm mới";
                return View("SanPhamForm", g);
            }

            g.AnhBia = LuuAnh(anh) ?? "no-image.svg";
            _sanPham.Them(g);
            TempData["Msg"] = "Đã thêm sản phẩm mới.";
            return RedirectToAction(nameof(SanPhamList));
        }

        [HttpGet]
        public IActionResult SanPhamEdit(int id)
        {
            var g = _sanPham.LayTheoMa(id);
            if (g == null) return NotFound();
            NapDanhMuc(g.MaDanhMuc);
            ViewBag.TieuDe = "Sửa sản phẩm";
            return View("SanPhamForm", g);
        }

        [HttpPost]
        public IActionResult SanPhamEdit(SanPham g, IFormFile? anh)
        {
            var loiAnh = KiemTraAnh(anh);
            if (loiAnh != null) ModelState.AddModelError("", loiAnh);

            if (!ModelState.IsValid)
            {
                NapDanhMuc(g.MaDanhMuc);
                ViewBag.TieuDe = "Sửa sản phẩm";
                return View("SanPhamForm", g);
            }

            var moi = LuuAnh(anh);
            if (moi != null) g.AnhBia = moi; // nếu không chọn ảnh mới thì giữ ảnh cũ (hidden field)
            _sanPham.Sua(g);
            TempData["Msg"] = "Đã cập nhật sản phẩm.";
            return RedirectToAction(nameof(SanPhamList));
        }

        [HttpPost]
        public IActionResult SanPhamDoiHien(int id)
        {
            _sanPham.DoiHien(id);
            TempData["Msg"] = "Đã đổi trạng thái hiển thị.";
            return RedirectToAction(nameof(SanPhamList));
        }

        private static string? KiemTraAnh(IFormFile? anh)
        {
            if (anh == null || anh.Length == 0) return null;
            if (anh.Length > MaxAnh) return "Ảnh quá lớn (tối đa 3 MB).";
            var duoi = Path.GetExtension(anh.FileName).ToLowerInvariant();
            if (!DuoiAnh.Contains(duoi)) return "Chỉ chấp nhận ảnh .jpg, .png, .webp, .gif.";
            return null;
        }

        private string? LuuAnh(IFormFile? anh)
        {
            if (anh == null || anh.Length == 0) return null;
            var duoi = Path.GetExtension(anh.FileName).ToLowerInvariant();
            var ten = Guid.NewGuid().ToString("N") + duoi;
            var thuMuc = Path.Combine(_env.WebRootPath, "images", "sanpham");
            Directory.CreateDirectory(thuMuc);
            using var fs = new FileStream(Path.Combine(thuMuc, ten), FileMode.Create);
            anh.CopyTo(fs);
            return ten;
        }

        // ---------- Danh mục ----------
        [HttpGet]
        public IActionResult DanhMucList() => View(_dm.DanhSach());

        [HttpPost]
        public IActionResult DanhMucSave(int maDanhMuc, string? tenDanhMuc)
        {
            if (string.IsNullOrWhiteSpace(tenDanhMuc))
            {
                TempData["Err"] = "Vui lòng nhập tên danh mục.";
                return RedirectToAction(nameof(DanhMucList));
            }

            if (maDanhMuc == 0) _dm.Them(tenDanhMuc);
            else _dm.Sua(maDanhMuc, tenDanhMuc);

            TempData["Msg"] = "Đã lưu danh mục.";
            return RedirectToAction(nameof(DanhMucList));
        }

        [HttpPost]
        public IActionResult DanhMucDelete(int id)
        {
            var loi = _dm.Xoa(id);
            if (loi == null) TempData["Msg"] = "Đã xóa danh mục.";
            else TempData["Err"] = loi;
            return RedirectToAction(nameof(DanhMucList));
        }

        // ---------- Đơn hàng ----------
        [HttpGet]
        public IActionResult DonHangList(string? trangThai)
        {
            ViewBag.TrangThai = trangThai;
            return View(_dh.TatCa(trangThai));
        }

        [HttpGet]
        public IActionResult DonHangDetail(int id)
        {
            var dh = _dh.LayTheoMa(id);
            if (dh == null) return NotFound();
            return View(dh);
        }

        [HttpPost]
        public IActionResult DonHangCapNhat(int id, string trangThai)
        {
            var loi = _dh.CapNhatTrangThai(id, trangThai);
            if (loi == null) TempData["Msg"] = "Đã cập nhật trạng thái đơn hàng.";
            else TempData["Err"] = loi;
            return RedirectToAction(nameof(DonHangDetail), new { id });
        }
    }
}
