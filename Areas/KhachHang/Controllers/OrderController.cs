using QuanAoShop.Filters;
using QuanAoShop.Models;
using QuanAoShop.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace QuanAoShop.Areas.KhachHang.Controllers
{
    [LoginRequired]
    [Area("KhachHang")]
    public class OrderController : Controller
    {
        private readonly CartService _cart;
        private readonly DonHangService _dh;
        private readonly TaiKhoanService _tk;

        public OrderController(CartService cart, DonHangService dh, TaiKhoanService tk)
        {
            _cart = cart;
            _dh = dh;
            _tk = tk;
        }

        private int UserId => HttpContext.Session.GetInt32("UserId") ?? 0;

        [HttpGet]
        public IActionResult Checkout()
        {
            if (_cart.Items().Count == 0)
            {
                TempData["Err"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index", "Cart");
            }

            var u = _tk.LayTheoMa(UserId);
            return View(new CheckoutVM
            {
                TenNguoiNhan = u?.HoTen ?? "",
                SDT = u?.SDT ?? ""
            });
        }

        [HttpPost]
        public IActionResult Checkout(CheckoutVM vm)
        {
            var items = _cart.Items();
            if (items.Count == 0)
            {
                TempData["Err"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid) return View(vm);

            try
            {
                var maDH = _dh.TaoDonHang(UserId, vm, items);
                _cart.Clear();
                return RedirectToAction(nameof(Success), new { id = maDH });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(vm);
            }
        }

        [HttpGet]
        public IActionResult Success(int id)
        {
            var dh = _dh.LayTheoMa(id);
            if (dh == null || dh.MaTK != UserId) return NotFound();
            return View(dh);
        }

        [HttpGet]
        public IActionResult History() => View(_dh.CuaToi(UserId));

        [HttpGet]
        public IActionResult Detail(int id)
        {
            var dh = _dh.LayTheoMa(id);
            if (dh == null || dh.MaTK != UserId) return NotFound();
            return View(dh);
        }

        [HttpPost]
        public IActionResult Cancel(int id)
        {
            var loi = _dh.HuyDonCuaToi(id, UserId);
            if (loi == null) TempData["Msg"] = "Đã hủy đơn hàng.";
            else TempData["Err"] = loi;
            return RedirectToAction(nameof(Detail), new { id });
        }
    }
}
