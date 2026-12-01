using QuanAoShop.Data;
using QuanAoShop.Models;
using Microsoft.Data.SqlClient;

namespace QuanAoShop.Services
{
    public class DanhMucService
    {
        private readonly Db _db;
        public DanhMucService(Db db) { _db = db; }

        private static DanhMuc Map(SqlDataReader r) => new DanhMuc
        {
            MaDanhMuc = r.GetInt32(0),
            TenDanhMuc = r.GetString(1),
            SoSanPham = r.GetInt32(2)
        };

        private const string Sel =
            "SELECT d.MaDanhMuc, d.TenDanhMuc, " +
            "(SELECT COUNT(*) FROM SanPham g WHERE g.MaDanhMuc = d.MaDanhMuc AND g.Hien = 1) " +
            "FROM DanhMuc d ";

        public List<DanhMuc> DanhSach() =>
            _db.Query<DanhMuc>(Sel + "ORDER BY d.TenDanhMuc", Map);

        public DanhMuc? LayTheoMa(int id) =>
            _db.One<DanhMuc>(Sel + "WHERE d.MaDanhMuc = @id", Map, Db.P("@id", id));

        public void Them(string ten) =>
            _db.Exec("INSERT INTO DanhMuc(TenDanhMuc) VALUES(@ten)", Db.P("@ten", ten.Trim()));

        public void Sua(int id, string ten) =>
            _db.Exec("UPDATE DanhMuc SET TenDanhMuc=@ten WHERE MaDanhMuc=@id",
                Db.P("@ten", ten.Trim()), Db.P("@id", id));

        /// <summary>Trả về thông báo lỗi nếu không xóa được, null nếu thành công.</summary>
        public string? Xoa(int id)
        {
            var n = Convert.ToInt32(_db.Scalar("SELECT COUNT(*) FROM SanPham WHERE MaDanhMuc=@id", Db.P("@id", id)));
            if (n > 0) return "Danh mục còn sản phẩm nên không thể xóa.";
            _db.Exec("DELETE FROM DanhMuc WHERE MaDanhMuc=@id", Db.P("@id", id));
            return null;
        }
    }
}
