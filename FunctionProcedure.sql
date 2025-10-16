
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