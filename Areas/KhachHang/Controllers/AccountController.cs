using QuanAoShop.Models;
using QuanAoShop.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace QuanAoShop.Areas.KhachHang.Controllers
{
    [Area("KhachHang")]
    public class AccountController : Controller
    {
        private readonly TaiKhoanService _tk;

        public AccountController(TaiKhoanService tk) { _tk = tk; }

        private void DatSession(TaiKhoan u)
        {
            HttpContext.Session.SetInt32("UserId", u.MaTK);
            HttpContext.Session.SetString("UserName", u.HoTen);
            HttpContext.Session.SetString("Role", u.VaiTro);
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null) =>
            View(new LoginVM { ReturnUrl = returnUrl });

        [HttpPost]
        public IActionResult Login(LoginVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var u = _tk.DangNhap(vm.Email, vm.MatKhau);
            if (u == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
                return View(vm);
            }

            DatSession(u);

            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                return Redirect(vm.ReturnUrl);

            return u.VaiTro == "Admin"
                ? RedirectToAction("Index", "Admin", new { area = "Admin" })
                : RedirectToAction("Index", "Home", new { area = "KhachHang" });
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterVM());

        [HttpPost]
        public IActionResult Register(RegisterVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            if (_tk.TonTaiEmail(vm.Email))
            {
                ModelState.AddModelError(nameof(vm.Email), "Email này đã được đăng ký.");
                return View(vm);
            }

            var id = _tk.DangKy(vm);
            DatSession(new TaiKhoan { MaTK = id, HoTen = vm.HoTen.Trim(), VaiTro = "KhachHang" });
            TempData["Msg"] = "Đăng ký thành công. Chào mừng bạn đến với QuanAoShop!";
            return RedirectToAction("Index", "Home", new { area = "KhachHang" });
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home", new { area = "KhachHang" });
        }
    }
}
