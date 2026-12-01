using System.ComponentModel.DataAnnotations;

namespace QuanAoShop.Models
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Vui lòng nhập email"), EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        public string MatKhau { get; set; } = "";

        public string? ReturnUrl { get; set; }
    }

    public class RegisterVM
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên"), StringLength(100)]
        public string HoTen { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập email"), EmailAddress(ErrorMessage = "Email không hợp lệ"), StringLength(150)]
        public string Email { get; set; } = "";

        [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? SDT { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu"), MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
        public string MatKhau { get; set; } = "";

        [Compare(nameof(MatKhau), ErrorMessage = "Mật khẩu nhập lại không khớp")]
        public string NhapLai { get; set; } = "";
    }

    public class CheckoutVM
    {
        [Required(ErrorMessage = "Vui lòng nhập tên người nhận"), StringLength(100)]
        public string TenNguoiNhan { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại"),
         RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ")]
        public string SDT { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng"), StringLength(300)]
        public string DiaChi { get; set; } = "";

        [StringLength(500)]
        public string? GhiChu { get; set; }
    }

    public class HomeVM
    {
        public List<SanPham> Moi { get; set; } = new();
        public List<SanPham> BanChay { get; set; } = new();
    }

    public class SanPhamListVM
    {
        public List<SanPham> Items { get; set; } = new();
        public int? MaDanhMuc { get; set; }
        public string? Keyword { get; set; }
        public string? Sort { get; set; }
        public string? TenDanhMuc { get; set; }
    }

    public class DashboardVM
    {
        public int SoSanPham { get; set; }
        public int SoDon { get; set; }
        public int DonCho { get; set; }
        public int SoKhach { get; set; }
        public decimal DoanhThu { get; set; }
        public List<DonHang> DonMoi { get; set; } = new();
    }
}
