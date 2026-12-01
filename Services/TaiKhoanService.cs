using QuanAoShop.Data;
using QuanAoShop.Helpers;
using QuanAoShop.Models;
using Microsoft.Data.SqlClient;

namespace QuanAoShop.Services
{
    public class TaiKhoanService
    {
        private readonly Db _db;
        public TaiKhoanService(Db db) { _db = db; }

        private const string Sel = "SELECT MaTK, HoTen, Email, SDT, MatKhauHash, VaiTro FROM TaiKhoan ";

        private static TaiKhoan Map(SqlDataReader r) => new TaiKhoan
        {
            MaTK = r.GetInt32(0),
            HoTen = r.GetString(1),
            Email = r.GetString(2),
            SDT = r.IsDBNull(3) ? "" : r.GetString(3),
            MatKhauHash = r.GetString(4),
            VaiTro = r.GetString(5)
        };

        public TaiKhoan? LayTheoMa(int id) =>
            _db.One<TaiKhoan>(Sel + "WHERE MaTK=@id", Map, Db.P("@id", id));

        public TaiKhoan? DangNhap(string email, string matKhau)
        {
            var tk = _db.One<TaiKhoan>(Sel + "WHERE Email=@e", Map, Db.P("@e", email.Trim().ToLowerInvariant()));
            return tk != null && PasswordHasher.Verify(matKhau, tk.MatKhauHash) ? tk : null;
        }

        public bool TonTaiEmail(string email) =>
            Convert.ToInt32(_db.Scalar("SELECT COUNT(*) FROM TaiKhoan WHERE Email=@e",
                Db.P("@e", email.Trim().ToLowerInvariant()))) > 0;

        public int DangKy(RegisterVM vm)
        {
            var o = _db.Scalar(
                "INSERT INTO TaiKhoan(HoTen, Email, SDT, MatKhauHash, VaiTro, NgayTao) " +
                "VALUES(@ten, @e, @sdt, @mk, 'KhachHang', GETDATE()); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@ten", vm.HoTen.Trim()),
                Db.P("@e", vm.Email.Trim().ToLowerInvariant()),
                Db.P("@sdt", string.IsNullOrWhiteSpace(vm.SDT) ? null : vm.SDT.Trim()),
                Db.P("@mk", PasswordHasher.Hash(vm.MatKhau)));
            return Convert.ToInt32(o);
        }

        /// <summary>Tạo admin mặc định: admin@quanaoshop.vn / Admin@123 (nên đổi sau khi chạy).</summary>
        public void TaoAdminMacDinh()
        {
            var n = Convert.ToInt32(_db.Scalar("SELECT COUNT(*) FROM TaiKhoan WHERE VaiTro='Admin'"));
            if (n > 0) return;
            _db.Exec(
                "INSERT INTO TaiKhoan(HoTen, Email, SDT, MatKhauHash, VaiTro, NgayTao) " +
                "VALUES(N'Quản trị viên', @e, NULL, @mk, 'Admin', GETDATE())",
                Db.P("@e", "admin@quanaoshop.vn"),
                Db.P("@mk", PasswordHasher.Hash("Admin@123")));
        }
    }
}
