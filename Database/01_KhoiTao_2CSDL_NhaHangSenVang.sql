-- ============================================================================
-- KHỞI TẠO 2 CƠ SỞ DỮ LIỆU SQL SERVER — NHÀ HÀNG SEN VÀNG
-- Phục vụ tích hợp ADO.NET + XML (SQL Server <-> XML <-> Đồng bộ 2 CSDL)
-- Lưu file vật lý LocalDB (.mdf/.ldf) ngay trong thư mục Database\
-- ============================================================================

IF DB_ID(N'QLNV_SenVang_Primary') IS NULL
BEGIN
    CREATE DATABASE [QLNV_SenVang_Primary];
END;
GO

USE [QLNV_SenVang_Primary];
GO

IF OBJECT_ID(N'dbo.PhanCa', N'U') IS NULL
BEGIN
    -- Đảm bảo tạo bảng cha trước
    IF OBJECT_ID(N'dbo.BoPhan', N'U') IS NULL
    CREATE TABLE dbo.BoPhan (
        MaBP NVARCHAR(10) NOT NULL PRIMARY KEY,
        TenBoPhan NVARCHAR(100) NOT NULL,
        MoTa NVARCHAR(300) NULL,
        MaTruongBoPhan NVARCHAR(10) NULL
    );

    IF OBJECT_ID(N'dbo.CaLam', N'U') IS NULL
    CREATE TABLE dbo.CaLam (
        MaCa NVARCHAR(10) NOT NULL PRIMARY KEY,
        TenCa NVARCHAR(100) NOT NULL,
        GioBatDau NVARCHAR(10) NOT NULL,
        GioKetThuc NVARCHAR(10) NOT NULL,
        HeSoLuong DECIMAL(5,2) NOT NULL DEFAULT(1.0),
        SoNguoiToiDa INT NOT NULL DEFAULT(10),
        MauHienThi NVARCHAR(20) NOT NULL DEFAULT(N'#F59E0B'),
        MoTa NVARCHAR(300) NULL
    );

    IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
    CREATE TABLE dbo.NhanVien (
        MaNV NVARCHAR(10) NOT NULL PRIMARY KEY,
        MaBP NVARCHAR(10) NOT NULL,
        HoTen NVARCHAR(120) NOT NULL,
        GioiTinh NVARCHAR(10) NOT NULL,
        NgaySinh DATE NOT NULL,
        CCCD NVARCHAR(20) NOT NULL,
        SoDienThoai NVARCHAR(20) NOT NULL,
        Email NVARCHAR(120) NULL,
        DiaChi NVARCHAR(250) NULL,
        ChucVu NVARCHAR(100) NOT NULL,
        LoaiHinh NVARCHAR(30) NOT NULL,
        NgayVaoLam DATE NOT NULL,
        LuongCoBan DECIMAL(18,0) NOT NULL DEFAULT(0),
        LuongTheoGio DECIMAL(18,0) NOT NULL DEFAULT(0),
        PhuCap DECIMAL(18,0) NOT NULL DEFAULT(0),
        TrangThai NVARCHAR(30) NOT NULL DEFAULT(N'DangLam'),
        GhiChu NVARCHAR(400) NULL,
        NgayCapNhat DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_Primary_NhanVien_BoPhan FOREIGN KEY (MaBP) REFERENCES dbo.BoPhan(MaBP)
    );

    CREATE TABLE dbo.PhanCa (
        MaPC NVARCHAR(20) NOT NULL PRIMARY KEY,
        MaNV NVARCHAR(10) NOT NULL,
        MaCa NVARCHAR(10) NOT NULL,
        Ngay DATE NOT NULL,
        GhiChu NVARCHAR(300) NULL,
        CONSTRAINT FK_Primary_PhanCa_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV),
        CONSTRAINT FK_Primary_PhanCa_CaLam FOREIGN KEY (MaCa) REFERENCES dbo.CaLam(MaCa)
    );
END;
GO

-- ============================================================================
-- CSDL THỨ 2: CHI NHÁNH 2 (QLNV_SenVang_BranchSync) — DÙNG CHO ĐỒNG BỘ QUA XML
-- ============================================================================
IF DB_ID(N'QLNV_SenVang_BranchSync') IS NULL
BEGIN
    CREATE DATABASE [QLNV_SenVang_BranchSync];
END;
GO

USE [QLNV_SenVang_BranchSync];
GO

IF OBJECT_ID(N'dbo.BoPhan', N'U') IS NULL
CREATE TABLE dbo.BoPhan (
    MaBP NVARCHAR(10) NOT NULL PRIMARY KEY,
    TenBoPhan NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(300) NULL,
    MaTruongBoPhan NVARCHAR(10) NULL
);
GO

IF OBJECT_ID(N'dbo.CaLam', N'U') IS NULL
CREATE TABLE dbo.CaLam (
    MaCa NVARCHAR(10) NOT NULL PRIMARY KEY,
    TenCa NVARCHAR(100) NOT NULL,
    GioBatDau NVARCHAR(10) NOT NULL,
    GioKetThuc NVARCHAR(10) NOT NULL,
    HeSoLuong DECIMAL(5,2) NOT NULL DEFAULT(1.0),
    SoNguoiToiDa INT NOT NULL DEFAULT(10),
    MauHienThi NVARCHAR(20) NOT NULL DEFAULT(N'#F59E0B'),
    MoTa NVARCHAR(300) NULL
);
GO

IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
CREATE TABLE dbo.NhanVien (
    MaNV NVARCHAR(10) NOT NULL PRIMARY KEY,
    MaBP NVARCHAR(10) NOT NULL,
    HoTen NVARCHAR(120) NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL,
    NgaySinh DATE NOT NULL,
    CCCD NVARCHAR(20) NOT NULL,
    SoDienThoai NVARCHAR(20) NOT NULL,
    Email NVARCHAR(120) NULL,
    DiaChi NVARCHAR(250) NULL,
    ChucVu NVARCHAR(100) NOT NULL,
    LoaiHinh NVARCHAR(30) NOT NULL,
    NgayVaoLam DATE NOT NULL,
    LuongCoBan DECIMAL(18,0) NOT NULL DEFAULT(0),
    LuongTheoGio DECIMAL(18,0) NOT NULL DEFAULT(0),
    PhuCap DECIMAL(18,0) NOT NULL DEFAULT(0),
    TrangThai NVARCHAR(30) NOT NULL DEFAULT(N'DangLam'),
    GhiChu NVARCHAR(400) NULL,
    NgayCapNhat DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),
    CONSTRAINT FK_Branch_NhanVien_BoPhan FOREIGN KEY (MaBP) REFERENCES dbo.BoPhan(MaBP)
);
GO

IF OBJECT_ID(N'dbo.LichSuDongBo', N'U') IS NULL
CREATE TABLE dbo.LichSuDongBo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ThoiGian DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),
    ChieuDongBo NVARCHAR(100) NOT NULL,
    DuongDanXml NVARCHAR(400) NOT NULL,
    SoBoPhan INT NOT NULL,
    SoNhanVien INT NOT NULL,
    SoCaLam INT NOT NULL,
    GhiChu NVARCHAR(400) NULL
);
GO
