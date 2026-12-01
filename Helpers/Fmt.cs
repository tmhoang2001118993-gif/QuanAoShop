using System.Globalization;

namespace QuanAoShop.Helpers
{
    public static class Fmt
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

        public static string Vnd(decimal v) => v.ToString("N0", Vi) + " ₫";

        public static string Date(DateTime d) => d.ToString("dd/MM/yyyy HH:mm");

        public static string Img(string? file) =>
            "/images/sanpham/" + (string.IsNullOrWhiteSpace(file) ? "no-image.svg" : file);

        public static string[] SizeList(string? sizes) =>
            (sizes ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        public static string NormalizeSizes(string? sizes) => string.Join(",", SizeList(sizes));

        public static string StatusClass(string trangThai) => trangThai switch
        {
            "Chờ xử lý" => "st-wait",
            "Đang giao" => "st-ship",
            "Hoàn thành" => "st-done",
            "Đã hủy" => "st-cancel",
            _ => ""
        };
    }
}
