using QuanAoShop.Helpers;
using QuanAoShop.Models;
using QuanAoShop.Services;
using Microsoft.AspNetCore.Mvc;

namespace QuanAoShop.Areas.KhachHang.Controllers
{
    [Area("KhachHang")]
    public class CartController : Controller
    {
        private readonly CartService _cart;
        private readonly SanPhamService _sanPham;

        public CartController(CartService cart, SanPhamService sanPham)
        {
            _cart = cart;
            _sanPham = sanPham;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Add(int maSanPham, string? size, int soLuong = 1)
        {
            var g = _sanPham.LayTheoMa(maSanPham);
            if (g == null || !g.Hien)
            {
                TempData["Err"] = "Sản phẩm không tồn tại hoặc đã ngừng bán.";
                return RedirectToAction("Index", "SanPham");
            }

            if (string.IsNullOrWhiteSpace(size) || !Fmt.SizeList(g.Sizes).Contains(size))
            {
                TempData["Err"] = "Vui lòng chọn size.";
                return RedirectToAction("Details", "SanPham", new { id = maSanPham });
            }

            soLuong = Math.Clamp(soLuong, 1, 20);
            var daCo = _cart.Items().Where(x => x.MaSanPham == maSanPham).Sum(x => x.SoLuong);
            if (daCo + soLuong > g.SoLuongTon)
            {
                TempData["Err"] = $"Chỉ còn {g.SoLuongTon} sản phẩm trong kho (giỏ của bạn đã có {daCo}).";
                return RedirectToAction("Details", "SanPham", new { id = maSanPham });
            }

            _cart.Add(new CartItem
            {
                MaSanPham = g.MaSanPham,
                TenSanPham = g.TenSanPham,
                AnhBia = g.AnhBia,
                Size = size,
                SoLuong = soLuong,
                DonGia = g.GiaBan
            });

            TempData["Msg"] = "Đã thêm vào giỏ hàng.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Update(int index, int soLuong)
        {
            _cart.SetQty(index, soLuong);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Remove(int index)
        {
            _cart.Remove(index);
            return RedirectToAction(nameof(Index));
        }
    }
}
