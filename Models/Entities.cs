using System.ComponentModel.DataAnnotations;

namespace QuanAoShop.Models
{
    public class DanhMuc
    {
        public int MaDanhMuc { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        public string TenDanhMuc { get; set; } = "";
        public int SoSanPham { get; set; }
    }

    public class SanPham
    {
        public int MaSanPham { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm"), StringLength(200)]
        public string TenSanPham { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập thương hiệu"), StringLength(100)]
        public string ThuongHieu { get; set; } = "";

        [Range(1000, 100000000, ErrorMessage = "Giá bán không hợp lệ")]
        public decimal GiaBan { get; set; }

        public string AnhBia { get; set; } = "no-image.svg";

        public string? MoTa { get; set; }

        [Required(ErrorMessage = "Nhập các size, cách nhau bằng dấu phẩy (S,M,L,XL)"),
         RegularExpression(@"^\s*[A-Za-z0-9]{1,4}(\s*,\s*[A-Za-z0-9]{1,4})*\s*$", ErrorMessage = "Size dạng: S,M,L,XL (hoặc 28,29,30)")]
        public string Sizes { get; set; } = "";

        [Range(0, 100000, ErrorMessage = "Số lượng tồn không hợp lệ")]
        public int SoLuongTon { get; set; }

        public bool Moi { get; set; }
        public bool Hien { get; set; } = true;

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục")]
        public int MaDanhMuc { get; set; }

        public string TenDanhMuc { get; set; } = "";
        public DateTime NgayTao { get; set; }
    }

    public class TaiKhoan
    {
        public int MaTK { get; set; }
        public string HoTen { get; set; } = "";
        public string Email { get; set; } = "";
        public string SDT { get; set; } = "";
        public string MatKhauHash { get; set; } = "";
        public string VaiTro { get; set; } = "KhachHang";
    }

    public static class TrangThaiDH
    {
        public const string ChoXuLy = "Chờ xử lý";
        public const string DangGiao = "Đang giao";
        public const string HoanThanh = "Hoàn thành";
        public const string DaHuy = "Đã hủy";
        public static readonly string[] Tat = { ChoXuLy, DangGiao, HoanThanh, DaHuy };
    }

    public class DonHang
    {
        public int MaDH { get; set; }
        public int MaTK { get; set; }
        public string TenKhach { get; set; } = "";
        public DateTime NgayDat { get; set; }
        public string TenNguoiNhan { get; set; } = "";
        public string SDT { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public string? GhiChu { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = TrangThaiDH.ChoXuLy;
        public List<ChiTietDonHang> ChiTiet { get; set; } = new();
    }

    public class ChiTietDonHang
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; } = "";
        public string AnhBia { get; set; } = "";
        public string Size { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
    }

    public class CartItem
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; } = "";
        public string AnhBia { get; set; } = "";
        public string Size { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
    }
}
