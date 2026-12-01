-- =====================================================
-- QuanAoShop - Script tạo cơ sở dữ liệu (SQL Server)
-- Chạy file này TRƯỚC, sau đó chạy data_database.sql
-- =====================================================
USE master;
GO

IF DB_ID(N'QuanAoShop') IS NULL
    CREATE DATABASE QuanAoShop;
GO

USE QuanAoShop;
GO

-- Xóa bảng cũ (theo thứ tự khóa ngoại) để có thể chạy lại script
IF OBJECT_ID(N'dbo.ChiTietDonHang', N'U') IS NOT NULL DROP TABLE dbo.ChiTietDonHang;
IF OBJECT_ID(N'dbo.DonHang', N'U')        IS NOT NULL DROP TABLE dbo.DonHang;
IF OBJECT_ID(N'dbo.SanPham', N'U')           IS NOT NULL DROP TABLE dbo.SanPham;
IF OBJECT_ID(N'dbo.DanhMuc', N'U')        IS NOT NULL DROP TABLE dbo.DanhMuc;
IF OBJECT_ID(N'dbo.TaiKhoan', N'U')       IS NOT NULL DROP TABLE dbo.TaiKhoan;
GO

CREATE TABLE DanhMuc (
    MaDanhMuc  INT IDENTITY(1,1) PRIMARY KEY,
    TenDanhMuc NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE SanPham (
    MaSanPham     INT IDENTITY(1,1) PRIMARY KEY,
    TenSanPham    NVARCHAR(200) NOT NULL,
    ThuongHieu NVARCHAR(100) NOT NULL,
    GiaBan     DECIMAL(18,0) NOT NULL CHECK (GiaBan >= 0),
    AnhBia     NVARCHAR(300) NOT NULL DEFAULT N'no-image.svg',
    MoTa       NVARCHAR(MAX) NULL,
    Sizes      NVARCHAR(100) NOT NULL,              -- ví dụ: S,M,L,XL
    SoLuongTon INT NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    Moi        BIT NOT NULL DEFAULT 0,              -- 1 = hiện ở mục "Hàng mới về"
    Hien       BIT NOT NULL DEFAULT 1,              -- 0 = ẩn khỏi cửa hàng
    MaDanhMuc  INT NOT NULL,
    NgayTao    DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc)
);
GO

CREATE TABLE TaiKhoan (
    MaTK        INT IDENTITY(1,1) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    Email       NVARCHAR(150) NOT NULL UNIQUE,
    SDT         NVARCHAR(20) NULL,
    MatKhauHash NVARCHAR(200) NOT NULL,
    VaiTro      NVARCHAR(20) NOT NULL DEFAULT N'KhachHang',  -- 'Admin' hoặc 'KhachHang'
    NgayTao     DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE DonHang (
    MaDH         INT IDENTITY(1,1) PRIMARY KEY,
    MaTK         INT NOT NULL,
    NgayDat      DATETIME NOT NULL DEFAULT GETDATE(),
    TenNguoiNhan NVARCHAR(100) NOT NULL,
    SDT          NVARCHAR(20) NOT NULL,
    DiaChi       NVARCHAR(300) NOT NULL,
    GhiChu       NVARCHAR(500) NULL,
    TongTien     DECIMAL(18,0) NOT NULL,
    TrangThai    NVARCHAR(30) NOT NULL DEFAULT N'Chờ xử lý',
    CONSTRAINT FK_DonHang_TaiKhoan FOREIGN KEY (MaTK) REFERENCES TaiKhoan(MaTK)
);
GO

CREATE TABLE ChiTietDonHang (
    MaCT    INT IDENTITY(1,1) PRIMARY KEY,
    MaDH    INT NOT NULL,
    MaSanPham  INT NOT NULL,
    Size    NVARCHAR(10) NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia  DECIMAL(18,0) NOT NULL,
    CONSTRAINT FK_CT_DonHang FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH) ON DELETE CASCADE,
    CONSTRAINT FK_CT_SanPham    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
);
GO
