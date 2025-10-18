CREATE DATABASE CNPM;
GO

USE CNPM;
GO

--------------------------------------------------------
-- BẢNG NGƯỜI DÙNG (DÙNG CHUNG CHO NHÂN VIÊN & KHÁCH HÀNG)
--------------------------------------------------------
CREATE TABLE NguoiDung (
    NguoiDungID INT IDENTITY PRIMARY KEY,
    HoTen NVARCHAR(200) NOT NULL,
    GioTinh CHAR(1) NULL CHECK (GioTinh IN ('M','F')),
    NgSinh DATE NULL,
    DiaChi NVARCHAR(300) NULL,
    SDT NVARCHAR(30) NOT NULL UNIQUE,
    Email NVARCHAR(30) NOT NULL UNIQUE,
    TK NVARCHAR(100) NOT NULL UNIQUE,
    MK VARBINARY(256) NOT NULL,
	isDeleted BIT NOT NULL CONSTRAINT DF_NhanVien_isDeleted DEFAULT (0)
);
GO

--------------------------------------------------------
-- BẢNG NHÂN VIÊN
--------------------------------------------------------
CREATE TABLE NhanVien (
    NhanVienID INT PRIMARY KEY,
    NgThue DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    Luong DECIMAL(18,2) NOT NULL DEFAULT 0,
	isActive BIT NOT NULL CONSTRAINT DF_NhanVien_isActive DEFAULT (1),
	NgayNghiViec DATE NULL,
    CONSTRAINT FK_NV_User FOREIGN KEY (NhanVienID)
        REFERENCES NguoiDung(NguoiDungID)
);
GO

--------------------------------------------------------
-- BẢNG KHÁCH HÀNG
--------------------------------------------------------
CREATE TABLE KhachHang (
    KhachHangID INT PRIMARY KEY,
    HangThanhVien VARCHAR(50) NULL,
    DiemTichLuy INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_KH_User FOREIGN KEY (KhachHangID)
        REFERENCES NguoiDung(NguoiDungID)
);
GO

--------------------------------------------------------
-- BẢNG GIẢM GIÁ (CHO KHÁCH HÀNG)
--------------------------------------------------------
CREATE TABLE GiamGia (
    MaGiam INT IDENTITY PRIMARY KEY,
    MaKH INT NOT NULL,
    PhanTram INT CHECK (PhanTram >= 0 AND PhanTram <= 100),
    MoTa NVARCHAR(50),
    CONSTRAINT FK_KH_GiamGia FOREIGN KEY (MaKH)
        REFERENCES KhachHang(KhachHangID)
);
GO

--------------------------------------------------------
-- BẢNG NHÀ CUNG CẤP
--------------------------------------------------------
CREATE TABLE NhaCungCap (
    NCCID INT IDENTITY PRIMARY KEY,
    Ten NVARCHAR(300) NOT NULL,
    DiaChi NVARCHAR(300) NULL,
    SDT NVARCHAR(30) NULL,
    Email NVARCHAR(200) NULL
);
GO

--------------------------------------------------------
-- BẢNG HÀNG HÓA (CÓ GIÁ NHẬP, GIÁ BÁN & TỒN KHO)
--------------------------------------------------------
CREATE TABLE HangHoa (
    HangID INT IDENTITY PRIMARY KEY,
    TenHang NVARCHAR(300) NOT NULL,
    LoaiHang NVARCHAR(50) NULL,
    NCCID INT NOT NULL,
    DVT NVARCHAR(20) NULL,
    HSD DATE NULL,
    GiaNhap DECIMAL(18,2) NOT NULL CHECK (GiaNhap >= 0),  
    GiaBan DECIMAL(18,2) NOT NULL CHECK (GiaBan >= 0),    
    SoLuongTon INT NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    GhiChu NVARCHAR(300) NULL,
    CONSTRAINT FK_Hang_NCC FOREIGN KEY (NCCID)
        REFERENCES NhaCungCap(NCCID)
);
GO

--------------------------------------------------------
-- PHIẾU NHẬP HÀNG
--------------------------------------------------------
CREATE TABLE Phieu_Nhap_Hang (
    ID INT IDENTITY PRIMARY KEY,
    NhanVienID INT NOT NULL,
    NgayNhap DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    GhiChu NVARCHAR(300) NULL,
    CONSTRAINT FK_PN_NV FOREIGN KEY (NhanVienID)
        REFERENCES NhanVien(NhanVienID)
);
GO

--------------------------------------------------------
-- CHI TIẾT HÀNG NHẬP
--------------------------------------------------------
CREATE TABLE HangNhap (
    ID INT IDENTITY PRIMARY KEY,
    PhieuNhap_ID INT NOT NULL,
    HangID INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGiaNhap DECIMAL(18,2) NOT NULL CHECK (DonGiaNhap >= 0),
    CONSTRAINT FK_HN_PN FOREIGN KEY (PhieuNhap_ID)
        REFERENCES Phieu_Nhap_Hang(ID),
    CONSTRAINT FK_HN_Hang FOREIGN KEY (HangID)
        REFERENCES HangHoa(HangID)
);
GO

--------------------------------------------------------
-- HÓA ĐƠN BÁN HÀNG 
--------------------------------------------------------
CREATE TABLE HoaDon (
    HoaDonID INT IDENTITY PRIMARY KEY,
    KhachHangID INT NULL,
    NhanVienID INT NOT NULL,
    NgayLapHD DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    TongTien DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiamGia DECIMAL(5,2) NOT NULL DEFAULT 0,  
    ThanhTien DECIMAL(18,2) NOT NULL DEFAULT 0,  
    GhiChu NVARCHAR(300) NULL,
    CONSTRAINT FK_HD_KH FOREIGN KEY (KhachHangID)
        REFERENCES KhachHang(KhachHangID),
    CONSTRAINT FK_HD_NV FOREIGN KEY (NhanVienID)
        REFERENCES NhanVien(NhanVienID)
);
GO

--------------------------------------------------------
-- CHI TIẾT HÓA ĐƠN 
--------------------------------------------------------
CREATE TABLE CTHD (
    CTHDID INT IDENTITY PRIMARY KEY,
    HoaDonID INT NOT NULL,
    HangID INT NOT NULL,
    SoLuong DECIMAL(18,3) NOT NULL CHECK (SoLuong > 0),
    CONSTRAINT FK_CTHD_HD FOREIGN KEY (HoaDonID)
        REFERENCES HoaDon(HoaDonID),
    CONSTRAINT FK_CTHD_Hang FOREIGN KEY (HangID)
        REFERENCES HangHoa(HangID)
);
GO

ALTER TABLE HoaDon
ADD xacNhan BIT NOT NULL CONSTRAINT DF_HoaDon_xacNhan DEFAULT (0);
GO

ALTER TABLE NhanVien
ADD quanLiID INT NULL;
GO

ALTER TABLE NhanVien
    ADD CONSTRAINT FK_NhanVien_QuanLi
        FOREIGN KEY (quanLiID) REFERENCES NhanVien(NhanVienID)
GO

CREATE TABLE LoaiHang (
	LoaiHangID INT IDENTITY PRIMARY KEY,
	TenLoaiHang NVARCHAR(200) NOT NULL
);
GO

ALTER TABLE HangHoa DROP COLUMN LoaiHang;
ALTER TABLE HangHoa ADD LoaiHangID INT NULL;
ALTER TABLE dbo.HangHoa
	ADD CONSTRAINT FK_HangHoa_LoaiHang
		FOREIGN KEY (LoaiHangID) REFERENCES LoaiHang(LoaiHangID)
GO
CREATE TABLE Audit_HangHoa (
    AuditID INT IDENTITY PRIMARY KEY,
    HangID INT NOT NULL,
    ActionType NVARCHAR(10) NOT NULL, -- UPDATE/ADJUST
    ActionTime DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ActionBy NVARCHAR(200) NULL,      -- user login
    OldSoLuong INT NULL,
    NewSoLuong INT NULL,
    LyDo NVARCHAR(300) NULL
);
GO