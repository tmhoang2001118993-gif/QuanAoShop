using QuanAoShop.Data;
using QuanAoShop.Helpers;
using QuanAoShop.Models;
using Microsoft.Data.SqlClient;

namespace QuanAoShop.Services
{
    public class SanPhamService
    {
        private readonly Db _db;
        public SanPhamService(Db db) { _db = db; }

        private const string Sel =
            "SELECT g.MaSanPham, g.TenSanPham, g.ThuongHieu, g.GiaBan, g.AnhBia, g.MoTa, g.Sizes, " +
            "g.SoLuongTon, g.Moi, g.Hien, g.MaDanhMuc, d.TenDanhMuc, g.NgayTao " +
            "FROM SanPham g JOIN DanhMuc d ON d.MaDanhMuc = g.MaDanhMuc ";

        private static SanPham Map(SqlDataReader r) => new SanPham
        {
            MaSanPham = r.GetInt32(0),
            TenSanPham = r.GetString(1),
            ThuongHieu = r.GetString(2),
            GiaBan = r.GetDecimal(3),
            AnhBia = r.GetString(4),
            MoTa = r.IsDBNull(5) ? null : r.GetString(5),
            Sizes = r.GetString(6),
            SoLuongTon = r.GetInt32(7),
            Moi = r.GetBoolean(8),
            Hien = r.GetBoolean(9),
            MaDanhMuc = r.GetInt32(10),
            TenDanhMuc = r.GetString(11),
            NgayTao = r.GetDateTime(12)
        };

        /// <summary>Lọc theo danh mục, từ khóa (tên/thương hiệu) và sắp xếp.</summary>
        public List<SanPham> DanhSach(int? maDanhMuc, string? keyword, string? sort, bool chiHienThi = true)
        {
            var where = new List<string>();
            var ps = new List<SqlParameter>();

            if (chiHienThi) where.Add("g.Hien = 1");
            if (maDanhMuc.HasValue)
            {
                where.Add("g.MaDanhMuc = @dm");
                ps.Add(Db.P("@dm", maDanhMuc.Value));
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                where.Add("(g.TenSanPham LIKE @kw OR g.ThuongHieu LIKE @kw)");
                ps.Add(Db.P("@kw", "%" + keyword.Trim() + "%"));
            }

            var order = sort switch
            {
                "gia-tang" => "g.GiaBan ASC",
                "gia-giam" => "g.GiaBan DESC",
                "ten" => "g.TenSanPham ASC",
                _ => "g.NgayTao DESC, g.MaSanPham DESC"
            };

            var sql = Sel + (where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "") + " ORDER BY " + order;
            return _db.Query<SanPham>(sql, Map, ps.ToArray());
        }

        public List<SanPham> Moi(int soLuong) =>
            _db.Query<SanPham>(Sel.Replace("SELECT ", "SELECT TOP (@n) ") +
                "WHERE g.Hien = 1 AND g.Moi = 1 ORDER BY g.NgayTao DESC, g.MaSanPham DESC",
                Map, Db.P("@n", soLuong));

        public List<SanPham> BanChay(int soLuong) =>
            _db.Query<SanPham>(Sel.Replace("SELECT ", "SELECT TOP (@n) ") +
                "WHERE g.Hien = 1 AND EXISTS (SELECT 1 FROM ChiTietDonHang ct WHERE ct.MaSanPham = g.MaSanPham) " +
                "ORDER BY (SELECT SUM(ct.SoLuong) FROM ChiTietDonHang ct WHERE ct.MaSanPham = g.MaSanPham) DESC",
                Map, Db.P("@n", soLuong));

        public List<SanPham> LienQuan(int maDanhMuc, int loaiTru, int soLuong) =>
            _db.Query<SanPham>(Sel.Replace("SELECT ", "SELECT TOP (@n) ") +
                "WHERE g.Hien = 1 AND g.MaDanhMuc = @dm AND g.MaSanPham <> @id ORDER BY g.NgayTao DESC",
                Map, Db.P("@n", soLuong), Db.P("@dm", maDanhMuc), Db.P("@id", loaiTru));

        public SanPham? LayTheoMa(int id) =>
            _db.One<SanPham>(Sel + "WHERE g.MaSanPham = @id", Map, Db.P("@id", id));

        private static List<SqlParameter> Params(SanPham g) => new()
        {
            Db.P("@ten", g.TenSanPham.Trim()),
            Db.P("@th", g.ThuongHieu.Trim()),
            Db.P("@gia", g.GiaBan),
            Db.P("@anh", string.IsNullOrWhiteSpace(g.AnhBia) ? "no-image.svg" : g.AnhBia),
            Db.P("@mt", string.IsNullOrWhiteSpace(g.MoTa) ? null : g.MoTa.Trim()),
            Db.P("@sz", Fmt.NormalizeSizes(g.Sizes)),
            Db.P("@sl", g.SoLuongTon),
            Db.P("@moi", g.Moi),
            Db.P("@hien", g.Hien),
            Db.P("@dm", g.MaDanhMuc)
        };

        public int Them(SanPham g)
        {
            var o = _db.Scalar(
                "INSERT INTO SanPham(TenSanPham, ThuongHieu, GiaBan, AnhBia, MoTa, Sizes, SoLuongTon, Moi, Hien, MaDanhMuc, NgayTao) " +
                "VALUES(@ten, @th, @gia, @anh, @mt, @sz, @sl, @moi, @hien, @dm, GETDATE()); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Params(g).ToArray());
            return Convert.ToInt32(o);
        }

        public void Sua(SanPham g)
        {
            var ps = Params(g);
            ps.Add(Db.P("@id", g.MaSanPham));
            _db.Exec(
                "UPDATE SanPham SET TenSanPham=@ten, ThuongHieu=@th, GiaBan=@gia, AnhBia=@anh, MoTa=@mt, Sizes=@sz, " +
                "SoLuongTon=@sl, Moi=@moi, Hien=@hien, MaDanhMuc=@dm WHERE MaSanPham=@id",
                ps.ToArray());
        }

        /// <summary>Ẩn/hiện sản phẩm (không xóa cứng để giữ lịch sử đơn hàng).</summary>
        public void DoiHien(int id) =>
            _db.Exec("UPDATE SanPham SET Hien = CASE WHEN Hien = 1 THEN 0 ELSE 1 END WHERE MaSanPham=@id", Db.P("@id", id));
    }
}
