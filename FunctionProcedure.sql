USE CNPM
Go
-- Transaction Audit Nhan Vien
CREATE TABLE Audit_NhanVien (
    AuditID INT IDENTITY PRIMARY KEY,
    NhanVienID INT NULL,
    ActionType NVARCHAR(10) NOT NULL, -- INSERT/UPDATE/DELETE
    ActionTime DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ActionBy NVARCHAR(200) NULL,      -- có thể lưu user login
    OldValue NVARCHAR(MAX) NULL,
    NewValue NVARCHAR(MAX) NULL
);

GO
CREATE TRIGGER trg_Audit_NhanVien
ON NhanVien
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @user NVARCHAR(200) = SUSER_SNAME();

    -- INSERT
    INSERT INTO Audit_NhanVien (NhanVienID, ActionType, ActionBy, OldValue, NewValue)
    SELECT i.NhanVienID, 'INSERT', @user, NULL,
           CONCAT('NgThue=', CONVERT(NVARCHAR(30), i.NgThue), ';Luong=', CONVERT(NVARCHAR(50), i.Luong))
    FROM inserted i;

    -- DELETE
    INSERT INTO Audit_NhanVien (NhanVienID, ActionType, ActionBy, OldValue, NewValue)
    SELECT d.NhanVienID, 'DELETE', @user,
           CONCAT('NgThue=', CONVERT(NVARCHAR(30), d.NgThue), ';Luong=', CONVERT(NVARCHAR(50), d.Luong)),
           NULL
    FROM deleted d;

    -- UPDATE: join deleted & inserted to show diff
    INSERT INTO Audit_NhanVien (NhanVienID, ActionType, ActionBy, OldValue, NewValue)
    SELECT i.NhanVienID, 'UPDATE', @user,
           CONCAT('NgThue=', CONVERT(NVARCHAR(30), d.NgThue), ';Luong=', CONVERT(NVARCHAR(50), d.Luong)),
           CONCAT('NgThue=', CONVERT(NVARCHAR(30), i.NgThue), ';Luong=', CONVERT(NVARCHAR(50), i.Luong))
    FROM inserted i
    JOIN deleted d ON i.NhanVienID = d.NhanVienID;
END;
GO


-- Transaction xử lý sa thải nhân viên
CREATE PROCEDURE sp_OffboardNhanVien
    @NhanVienID INT,
    @LyDo NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        UPDATE NhanVien
        SET IsActive = 0, NgayNghiViec = CAST(GETDATE() AS DATE)
        WHERE NhanVienID = @NhanVienID;

        INSERT INTO Audit_NhanVien (NhanVienID, ActionType, ActionBy, OldValue, NewValue)
        SELECT @NhanVienID, 'OFFBOARD', SUSER_SNAME(),
               NULL, CONCAT('IsActive=0;NgayNghiViec=', CONVERT(NVARCHAR(30), CAST(GETDATE() AS DATE)), ';LyDo=', @LyDo);

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO


-- Function lấy thông tin chi tiết nhân viên
CREATE FUNCTION fn_GetNhanVienInfo()
RETURNS TABLE
AS
RETURN
(
    SELECT 
        nv.NhanVienID, 
        nd.HoTen, 
        nd.GioTinh, 
        nd.NgSinh, 
        nd.DiaChi, 
        nd.SDT, 
        nd.TK, 
        nv.NgThue, 
        nv.Luong, 
        nv.QUANLIID,
		nv.IsActive
    FROM NguoiDung nd
    INNER JOIN NhanVien nv ON nd.NguoiDungID = nv.NhanVienID
);
GO

-- Trigger audit cho HangHoa (khi update SoLuongTon)
CREATE TRIGGER trg_Audit_HangHoa
ON HangHoa
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @user NVARCHAR(200) = SUSER_SNAME();

    INSERT INTO Audit_HangHoa (HangID, ActionType, ActionBy, OldSoLuong, NewSoLuong)
    SELECT i.HangID, 'UPDATE', @user, d.SoLuongTon, i.SoLuongTon
    FROM inserted i
    JOIN deleted d ON i.HangID = d.HangID
    WHERE i.SoLuongTon <> d.SoLuongTon;  -- chỉ audit nếu SL thay đổi
END;
GO

-- Procedure điều chỉnh tồn kho 
CREATE PROCEDURE sp_AdjustTonKho
    @HangID INT,
    @NewSoLuong INT,
    @LyDo NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @OldSoLuong INT;
        SELECT @OldSoLuong = SoLuongTon FROM HangHoa WHERE HangID = @HangID;

        UPDATE HangHoa
        SET SoLuongTon = @NewSoLuong
        WHERE HangID = @HangID;

        INSERT INTO Audit_HangHoa (HangID, ActionType, ActionBy, OldSoLuong, NewSoLuong, LyDo)
        VALUES (@HangID, 'ADJUST', SUSER_SNAME(), @OldSoLuong, @NewSoLuong, @LyDo);

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO

-- Function lấy hàng sắp hết 
CREATE FUNCTION fn_GetHangSapHet()
RETURNS TABLE
AS
RETURN
(
    SELECT h.HangID, h.TenHang, h.SoLuongTon, ncc.Ten AS NCC
    FROM HangHoa h
    INNER JOIN NhaCungCap ncc ON h.NCCID = ncc.NCCID
    WHERE h.SoLuongTon <= 10
);
GO

-- Function lấy hàng sắp hết hạn 
CREATE FUNCTION fn_GetHangSapHetHan()
RETURNS TABLE
AS
RETURN
(
    SELECT h.HangID, h.TenHang, h.HSD, ncc.Ten AS NCC
    FROM HangHoa h
    INNER JOIN NhaCungCap ncc ON h.NCCID = ncc.NCCID
    WHERE h.HSD IS NOT NULL AND h.HSD <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE))
);
GO

-- Procedure thống kê kho 
CREATE PROCEDURE sp_ThongKeKho
    @NCCID INT = NULL,
    @LoaiHangID INT = NULL,
    @TuNgay DATE = NULL,
    @DenNgay DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT h.HangID, h.TenHang, lh.TenLoaiHang, h.SoLuongTon, h.GiaNhap, h.GiaBan,
           (h.SoLuongTon * h.GiaNhap) AS GiaTriTon
    FROM HangHoa h
    LEFT JOIN LoaiHang lh ON h.LoaiHangID = lh.LoaiHangID
    LEFT JOIN NhaCungCap ncc ON h.NCCID = ncc.NCCID
    LEFT JOIN HangNhap hn ON h.HangID = hn.HangID
    LEFT JOIN Phieu_Nhap_Hang p ON hn.PhieuNhap_ID = p.ID 
        AND (@TuNgay IS NULL OR p.NgayNhap >= @TuNgay)
        AND (@DenNgay IS NULL OR p.NgayNhap <= @DenNgay)
    WHERE (@NCCID IS NULL OR h.NCCID = @NCCID)
      AND (@LoaiHangID IS NULL OR h.LoaiHangID = @LoaiHangID);
END;
GO