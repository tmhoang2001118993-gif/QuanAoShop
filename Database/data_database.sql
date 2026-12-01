-- =====================================================
-- QuanAoShop - Dữ liệu mẫu (chạy sau script_database.sql)
-- Tài khoản admin sẽ được ứng dụng tự tạo khi chạy lần đầu:
--   admin@quanaoshop.vn / Admin@123
-- =====================================================
USE QuanAoShop;
GO

INSERT INTO DanhMuc (TenDanhMuc) VALUES
(N'Áo thun'),          -- 1
(N'Áo sơ mi'),         -- 2
(N'Quần'),             -- 3
(N'Váy & Đầm'),        -- 4
(N'Áo khoác'),         -- 5
(N'Thời trang trẻ em');-- 6
GO

-- Giá và tên sản phẩm chỉ mang tính minh họa
INSERT INTO SanPham (TenSanPham, ThuongHieu, GiaBan, AnhBia, MoTa, Sizes, SoLuongTon, Moi, MaDanhMuc) VALUES
(N'Áo thun cotton basic cổ tròn',    N'Routine',  199000, N'sp-01.svg', N'Vải cotton 100% co giãn nhẹ, thấm hút mồ hôi, form regular dễ phối đồ.',      N'S,M,L,XL,XXL', 60, 1, 1),
(N'Áo sơ mi Oxford dài tay',         N'Owen',     420000, N'sp-02.svg', N'Chất vải Oxford dày dặn, ít nhăn, phù hợp đi làm và đi chơi.',                  N'S,M,L,XL', 35, 0, 2),
(N'Quần jean slim fit',              N'Levi''s',  890000, N'sp-03.svg', N'Denim co giãn nhẹ, ôm vừa phải, bền màu sau nhiều lần giặt.',                   N'28,29,30,31,32,34', 25, 1, 3),
(N'Đầm xòe hoa nhí',                 N'Yame',     520000, N'sp-04.svg', N'Chất voan mềm, cổ vuông, eo thun thoải mái, phù hợp đi chơi và dự tiệc nhẹ.', N'S,M,L', 18, 1, 4),
(N'Áo khoác bomber nam',             N'Coolmate', 650000, N'sp-05.svg', N'Áo khoác dù chống gió nhẹ, lót lưới, bo tay và bo gấu chắc chắn.',            N'M,L,XL,XXL', 20, 0, 5),
(N'Áo thun dài tay form rộng',       N'Routine',  259000, N'sp-06.svg', N'Chất cotton dày vừa, tay dài, form rộng thoải mái phong cách đường phố.',        N'S,M,L,XL', 40, 0, 1),
(N'Áo sơ mi trắng công sở',          N'Owen',     380000, N'sp-07.svg', N'Chất vải thoáng, ít nhăn, cổ đứng gọn gàng.',                                    N'S,M,L,XL,XXL', 30, 0, 2),
(N'Quần short kaki',                 N'Coolmate', 299000, N'sp-08.svg', N'Kaki mềm, co giãn nhẹ, có túi hai bên, mặc thoải mái ngày hè.',                  N'S,M,L,XL', 45, 0, 3),
(N'Áo thun in hình graphic',         N'Yame',     229000, N'sp-09.svg', N'Họa tiết in bền màu, cotton mềm mịn, phù hợp mặc hằng ngày.',                    N'S,M,L,XL', 50, 1, 1),
(N'Áo khoác gió hai lớp',            N'Uniqlo',   790000, N'sp-10.svg', N'Chống nước nhẹ, gọn nhẹ, có mũ trùm, dễ gấp bỏ túi.',                            N'S,M,L,XL', 15, 1, 5),
(N'Váy liền dáng chữ A',             N'Yame',     450000, N'sp-11.svg', N'Dáng chữ A tôn eo, chất liệu mềm, có lớp lót chống lộ.',                         N'S,M,L', 22, 0, 4),
(N'Áo thun trẻ em cotton',           N'Canifa',   149000, N'sp-12.svg', N'Cotton mềm an toàn cho da bé, màu sắc tươi sáng, dễ giặt.',                      N'2,4,6,8,10,12', 55, 1, 6);
GO
