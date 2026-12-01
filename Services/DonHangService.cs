using QuanAoShop.Data;
using QuanAoShop.Models;
using Microsoft.Data.SqlClient;

namespace QuanAoShop.Services
{
    public class DonHangService
    {
        private readonly Db _db;
        public DonHangService(Db db) { _db = db; }

        private const string Sel =
            "SELECT d.MaDH, d.MaTK, t.HoTen, d.NgayDat, d.TenNguoiNhan, d.SDT, d.DiaChi, d.GhiChu, d.TongTien, d.TrangThai " +
            "FROM DonHang d JOIN TaiKhoan t ON t.MaTK = d.MaTK ";

        private static DonHang Map(SqlDataReader r) => new DonHang
        {
            MaDH = r.GetInt32(0),
            MaTK = r.GetInt32(1),
            TenKhach = r.GetString(2),
            NgayDat = r.GetDateTime(3),
            TenNguoiNhan = r.GetString(4),
            SDT = r.GetString(5),
            DiaChi = r.GetString(6),
            GhiChu = r.IsDBNull(7) ? null : r.GetString(7),
            TongTien = r.GetDecimal(8),
            TrangThai = r.GetString(9)
        };

        /// <summary>
        /// Tạo đơn hàng trong một transaction: kiểm tra giá/tồn kho từ CSDL (không tin giá trong session),
        /// trừ tồn kho, ghi đơn và chi tiết. Ném InvalidOperationException (kèm thông báo) nếu không đặt được.
        /// </summary>
        public int TaoDonHang(int maTK, CheckoutVM vm, List<CartItem> items)
        {
            if (items.Count == 0) throw new InvalidOperationException("Giỏ hàng đang trống.");

            using var c = _db.Connect();
            using var tx = c.BeginTransaction();
            try
            {
                decimal tong = 0;
                var dong = new List<(CartItem item, decimal gia)>();

                foreach (var it in items)
                {
                    decimal gia;
                    using (var q = new SqlCommand("SELECT GiaBan FROM SanPham WHERE MaSanPham=@id AND Hien=1", c, tx))
                    {
                        q.Parameters.Add(Db.P("@id", it.MaSanPham));
                        var o = q.ExecuteScalar();
                        if (o == null) throw new InvalidOperationException($"Sản phẩm \"{it.TenSanPham}\" hiện không còn bán.");
                        gia = Convert.ToDecimal(o);
                    }

                    using (var upd = new SqlCommand(
                        "UPDATE SanPham SET SoLuongTon = SoLuongTon - @sl WHERE MaSanPham=@id AND SoLuongTon >= @sl", c, tx))
                    {
                        upd.Parameters.Add(Db.P("@sl", it.SoLuong));
                        upd.Parameters.Add(Db.P("@id", it.MaSanPham));
                        if (upd.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException($"Sản phẩm \"{it.TenSanPham}\" không đủ hàng trong kho.");
                    }

                    dong.Add((it, gia));
                    tong += gia * it.SoLuong;
                }

                int maDH;
                using (var ins = new SqlCommand(
                    "INSERT INTO DonHang(MaTK, NgayDat, TenNguoiNhan, SDT, DiaChi, GhiChu, TongTien, TrangThai) " +
                    "VALUES(@tk, GETDATE(), @ten, @sdt, @dc, @gc, @tong, @tt); SELECT CAST(SCOPE_IDENTITY() AS INT);", c, tx))
                {
                    ins.Parameters.Add(Db.P("@tk", maTK));
                    ins.Parameters.Add(Db.P("@ten", vm.TenNguoiNhan.Trim()));
                    ins.Parameters.Add(Db.P("@sdt", vm.SDT.Trim()));
                    ins.Parameters.Add(Db.P("@dc", vm.DiaChi.Trim()));
                    ins.Parameters.Add(Db.P("@gc", string.IsNullOrWhiteSpace(vm.GhiChu) ? null : vm.GhiChu.Trim()));
                    ins.Parameters.Add(Db.P("@tong", tong));
                    ins.Parameters.Add(Db.P("@tt", TrangThaiDH.ChoXuLy));
                    maDH = Convert.ToInt32(ins.ExecuteScalar());
                }

                foreach (var (it, gia) in dong)
                {
                    using var ct = new SqlCommand(
                        "INSERT INTO ChiTietDonHang(MaDH, MaSanPham, Size, SoLuong, DonGia) VALUES(@dh, @g, @sz, @sl, @gia)", c, tx);
                    ct.Parameters.Add(Db.P("@dh", maDH));
                    ct.Parameters.Add(Db.P("@g", it.MaSanPham));
                    ct.Parameters.Add(Db.P("@sz", it.Size));
                    ct.Parameters.Add(Db.P("@sl", it.SoLuong));
                    ct.Parameters.Add(Db.P("@gia", gia));
                    ct.ExecuteNonQuery();
                }

                tx.Commit();
                return maDH;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<DonHang> CuaToi(int maTK) =>
            _db.Query<DonHang>(Sel + "WHERE d.MaTK=@tk ORDER BY d.NgayDat DESC", Map, Db.P("@tk", maTK));

        public List<DonHang> TatCa(string? trangThai)
        {
            if (string.IsNullOrWhiteSpace(trangThai))
                return _db.Query<DonHang>(Sel + "ORDER BY d.NgayDat DESC", Map);
            return _db.Query<DonHang>(Sel + "WHERE d.TrangThai=@tt ORDER BY d.NgayDat DESC", Map, Db.P("@tt", trangThai));
        }

        public DonHang? LayTheoMa(int maDH)
        {
            var dh = _db.One<DonHang>(Sel + "WHERE d.MaDH=@id", Map, Db.P("@id", maDH));
            if (dh == null) return null;
            dh.ChiTiet = _db.Query<ChiTietDonHang>(
                "SELECT ct.MaSanPham, g.TenSanPham, g.AnhBia, ct.Size, ct.SoLuong, ct.DonGia " +
                "FROM ChiTietDonHang ct JOIN SanPham g ON g.MaSanPham = ct.MaSanPham WHERE ct.MaDH=@id",
                r => new ChiTietDonHang
                {
                    MaSanPham = r.GetInt32(0),
                    TenSanPham = r.GetString(1),
                    AnhBia = r.GetString(2),
                    Size = r.GetString(3),
                    SoLuong = r.GetInt32(4),
                    DonGia = r.GetDecimal(5)
                },
                Db.P("@id", maDH));
            return dh;
        }

        /// <summary>Đổi trạng thái đơn. Hủy đơn sẽ hoàn lại tồn kho. Trả về thông báo lỗi hoặc null nếu thành công.</summary>
        public string? CapNhatTrangThai(int maDH, string trangThai)
        {
            if (!TrangThaiDH.Tat.Contains(trangThai)) return "Trạng thái không hợp lệ.";

            using var c = _db.Connect();
            using var tx = c.BeginTransaction();
            try
            {
                string? cu;
                using (var q = new SqlCommand("SELECT TrangThai FROM DonHang WHERE MaDH=@id", c, tx))
                {
                    q.Parameters.Add(Db.P("@id", maDH));
                    cu = q.ExecuteScalar() as string;
                }

                if (cu == null) return "Không tìm thấy đơn hàng.";
                if (cu == trangThai) return null;
                if (cu == TrangThaiDH.DaHuy) return "Đơn đã hủy, không thể đổi trạng thái.";
                if (cu == TrangThaiDH.HoanThanh && trangThai == TrangThaiDH.DaHuy)
                    return "Đơn đã hoàn thành, không thể hủy.";

                if (trangThai == TrangThaiDH.DaHuy)
                {
                    using var hoan = new SqlCommand(
                        "UPDATE g SET g.SoLuongTon = g.SoLuongTon + ct.SoLuong " +
                        "FROM SanPham g JOIN ChiTietDonHang ct ON ct.MaSanPham = g.MaSanPham WHERE ct.MaDH=@id", c, tx);
                    hoan.Parameters.Add(Db.P("@id", maDH));
                    hoan.ExecuteNonQuery();
                }

                using (var upd = new SqlCommand("UPDATE DonHang SET TrangThai=@tt WHERE MaDH=@id", c, tx))
                {
                    upd.Parameters.Add(Db.P("@tt", trangThai));
                    upd.Parameters.Add(Db.P("@id", maDH));
                    upd.ExecuteNonQuery();
                }

                tx.Commit();
                return null;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        /// <summary>Khách chỉ được hủy đơn của chính mình khi còn "Chờ xử lý".</summary>
        public string? HuyDonCuaToi(int maDH, int maTK)
        {
            var dh = _db.One<DonHang>(Sel + "WHERE d.MaDH=@id AND d.MaTK=@tk", Map, Db.P("@id", maDH), Db.P("@tk", maTK));
            if (dh == null) return "Không tìm thấy đơn hàng.";
            if (dh.TrangThai != TrangThaiDH.ChoXuLy) return "Chỉ hủy được đơn đang ở trạng thái \"Chờ xử lý\".";
            return CapNhatTrangThai(maDH, TrangThaiDH.DaHuy);
        }

        public DashboardVM ThongKe()
        {
            return new DashboardVM
            {
                SoSanPham = Convert.ToInt32(_db.Scalar("SELECT COUNT(*) FROM SanPham")),
                SoDon = Convert.ToInt32(_db.Scalar("SELECT COUNT(*) FROM DonHang")),
                DonCho = Convert.ToInt32(_db.Scalar("SELECT COUNT(*) FROM DonHang WHERE TrangThai=@tt", Db.P("@tt", TrangThaiDH.ChoXuLy))),
                SoKhach = Convert.ToInt32(_db.Scalar("SELECT COUNT(*) FROM TaiKhoan WHERE VaiTro='KhachHang'")),
                DoanhThu = Convert.ToDecimal(_db.Scalar("SELECT ISNULL(SUM(TongTien),0) FROM DonHang WHERE TrangThai=@tt", Db.P("@tt", TrangThaiDH.HoanThanh))),
                DonMoi = _db.Query<DonHang>(Sel.Replace("SELECT ", "SELECT TOP (8) ") + "ORDER BY d.NgayDat DESC", Map)
            };
        }
    }
}
