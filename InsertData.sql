-- ======================
-- 1) NGUOIDUNG (30 rows)
--   (chèn 30 người: 1..10 = nv01..nv10, 11..20 = kh01..kh10, 21..30 = user21..user30)
-- ======================

INSERT INTO NguoiDung (HoTen, GioTinh, NgSinh, DiaChi, SDT, Email, TK, MK) VALUES
(N'Nội Nguyễn','M','1985-01-05',N'1 Lê Lợi','0900000001','nv01@example.com','nv01', HASHBYTES('SHA2_256','pass1')),
(N'Trâm Trần','F','1990-03-15',N'2 Hai Bà Trưng','0900000002','nv02@example.com','nv02', HASHBYTES('SHA2_256','pass2')),
(N'An Anh','M','1988-07-20',N'3 Nguyễn Huệ','0900000003','nv03@example.com','nv03', HASHBYTES('SHA2_256','pass3')),
(N'Bích Bùi','F','1992-11-11',N'4 Phan Chu Trinh','0900000004','nv04@example.com','nv04', HASHBYTES('SHA2_256','pass4')),
(N'Quang Quách','M','1983-05-30',N'5 Trần Hưng Đạo','0900000005','nv05@example.com','nv05', HASHBYTES('SHA2_256','pass5')),
(N'Lan Lê','F','1995-09-09',N'6 Lý Thường Kiệt','0900000006','nv06@example.com','nv06', HASHBYTES('SHA2_256','pass6')),
(N'Hùng Hoàng','M','1987-02-02',N'7 Phố Huế','0900000007','nv07@example.com','nv07', HASHBYTES('SHA2_256','pass7')),
(N'Mai Mai','F','1991-12-12',N'8 Tô Hiến Thành','0900000008','nv08@example.com','nv08', HASHBYTES('SHA2_256','pass8')),
(N'Phong Phạm','M','1989-06-06',N'9 Bạch Mai','0900000009','nv09@example.com','nv09', HASHBYTES('SHA2_256','pass9')),
(N'Vy Võ','F','1993-04-04',N'10 Cầu Giấy','0900000010','nv10@example.com','nv10', HASHBYTES('SHA2_256','pass10')),

(N'Khách A','M','1996-01-01',N'11 Đường A','0910000001','kh01@example.com','kh01', HASHBYTES('SHA2_256','passk1')),
(N'Khách B','F','1997-02-02',N'12 Đường B','0910000002','kh02@example.com','kh02', HASHBYTES('SHA2_256','passk2')),
(N'Khách C','M','1998-03-03',N'13 Đường C','0910000003','kh03@example.com','kh03', HASHBYTES('SHA2_256','passk3')),
(N'Khách D','F','1999-04-04',N'14 Đường D','0910000004','kh04@example.com','kh04', HASHBYTES('SHA2_256','passk4')),
(N'Khách E','M','2000-05-05',N'15 Đường E','0910000005','kh05@example.com','kh05', HASHBYTES('SHA2_256','passk5')),
(N'Khách F','F','1994-06-06',N'16 Đường F','0910000006','kh06@example.com','kh06', HASHBYTES('SHA2_256','passk6')),
(N'Khách G','M','1992-07-07',N'17 Đường G','0910000007','kh07@example.com','kh07', HASHBYTES('SHA2_256','passk7')),
(N'Khách H','F','1991-08-08',N'18 Đường H','0910000008','kh08@example.com','kh08', HASHBYTES('SHA2_256','passk8')),
(N'Khách I','M','1986-09-09',N'19 Đường I','0910000009','kh09@example.com','kh09', HASHBYTES('SHA2_256','passk9')),
(N'Khách J','F','1984-10-10',N'20 Đường J','0910000010','kh10@example.com','kh10', HASHBYTES('SHA2_256','passk10')),

(N'Người 21','M','1990-01-21',N'21 Đường X','0920000021','user21@example.com','user21', HASHBYTES('SHA2_256','pass21')),
(N'Người 22','F','1990-02-22',N'22 Đường X','0920000022','user22@example.com','user22', HASHBYTES('SHA2_256','pass22')),
(N'Người 23','M','1990-03-23',N'23 Đường X','0920000023','user23@example.com','user23', HASHBYTES('SHA2_256','pass23')),
(N'Người 24','F','1990-04-24',N'24 Đường X','0920000024','user24@example.com','user24', HASHBYTES('SHA2_256','pass24')),
(N'Người 25','M','1990-05-25',N'25 Đường X','0920000025','user25@example.com','user25', HASHBYTES('SHA2_256','pass25')),
(N'Người 26','F','1990-06-26',N'26 Đường X','0920000026','user26@example.com','user26', HASHBYTES('SHA2_256','pass26')),
(N'Người 27','M','1990-07-27',N'27 Đường X','0920000027','user27@example.com','user27', HASHBYTES('SHA2_256','pass27')),
(N'Người 28','F','1990-08-28',N'28 Đường X','0920000028','user28@example.com','user28', HASHBYTES('SHA2_256','pass28')),
(N'Người 29','M','1990-09-29',N'29 Đường X','0920000029','user29@example.com','user29', HASHBYTES('SHA2_256','pass29')),
(N'Người 30','F','1990-10-30',N'30 Đường X','0920000030','user30@example.com','user30', HASHBYTES('SHA2_256','pass30'));

-- ======================
-- 2) NhaCungCap (10 rows)
-- ======================
INSERT INTO NhaCungCap (Ten, DiaChi, SDT, Email) VALUES
(N'Beauty Supplier 1', N'100 Supplier St', '0981000001', 'ncc1@example.com'),
(N'Beauty Supplier 2', N'101 Supplier St', '0981000002', 'ncc2@example.com'),
(N'Beauty Supplier 3', N'102 Supplier St', '0981000003', 'ncc3@example.com'),
(N'Beauty Supplier 4', N'103 Supplier St', '0981000004', 'ncc4@example.com'),
(N'Beauty Supplier 5', N'104 Supplier St', '0981000005', 'ncc5@example.com'),
(N'Beauty Supplier 6', N'105 Supplier St', '0981000006', 'ncc6@example.com'),
(N'Beauty Supplier 7', N'106 Supplier St', '0981000007', 'ncc7@example.com'),
(N'Beauty Supplier 8', N'107 Supplier St', '0981000008', 'ncc8@example.com'),
(N'Beauty Supplier 9', N'108 Supplier St', '0981000009', 'ncc9@example.com'),
(N'Beauty Supplier 10', N'109 Supplier St', '0981000010', 'ncc10@example.com');

-- ======================
-- 3) LoaiHang (10 rows)
-- ======================
INSERT INTO LoaiHang (TenLoaiHang) VALUES
(N'Chăm sóc da'),
(N'Trang điểm'),
(N'Sản phẩm tóc'),
(N'Dụng cụ làm đẹp'),
(N'Nước hoa'),
(N'Tẩy trang'),
(N'Sản phẩm cơ thể'),
(N'Suncare'),
(N'Supplement'),
(N'Accessory');

-- ======================
-- 4) HangHoa (15 rows) -- sử dụng LoaiHangID 1..10 và NCCID 1..10 (giả định)
-- ======================
INSERT INTO HangHoa (TenHang, LoaiHangID, NCCID, DVT, HSD, GiaNhap, GiaBan, SoLuongTon, GhiChu) VALUES
(N'Kem dưỡng ẩm A', 1, 1, N'tuyp', '2027-12-31', 50.00, 80.00, 100, N'Bán chạy'),
(N'Son lì B', 2, 2, N'tuyp', NULL, 30.00, 55.00, 200, NULL),
(N'Dầu gội C', 3, 3, N'chai', '2026-06-30', 20.00, 40.00, 150, NULL),
(N'Bộ cọ trang điểm', 4, 4, N'box', NULL, 10.00, 25.00, 80, NULL),
(N'Xịt thơm D', 5, 5, N'chai', '2029-01-01', 70.00, 120.00, 60, NULL),
(N'Tẩy trang E', 6, 6, N'chai', '2026-08-01', 15.00, 30.00, 120, NULL),
(N'Sữa tắm F', 7, 7, N'chai', '2026-09-01', 12.00, 25.00, 140, NULL),
(N'Kem chống nắng G', 8, 8, N'tuyp', '2026-05-15', 45.00, 90.00, 90, NULL),
(N'Viên bổ sung H', 9, 9, N'hộp', '2027-03-03', 100.00, 150.00, 40, NULL),
(N'Túi đựng mỹ phẩm', 10, 10, N'túi', NULL, 5.00, 12.00, 300, NULL),
(N'Serum trị nám', 1, 1, N'tuyp', '2028-11-11', 120.00, 200.00, 25, NULL),
(N'Kem mắt', 1, 2, N'hộp', NULL, 60.00, 110.00, 30, NULL),
(N'Bột rửa mặt', 1, 3, N'hộp', '2026-02-02', 8.00, 20.00, 500, NULL),
(N'Serum vitamin C', 1, 4, N'tuyp', '2028-02-02', 90.00, 160.00, 60, NULL),
(N'Kem nền', 2, 5, N'tuyp', NULL, 35.00, 70.00, 180, NULL);

-- ======================
-- 5) NhanVien (10 rows) -- NhanVienID must equal NguoiDungID of nv01..nv10 (IDs 1..10)
--    NgThue, Luong, isActive, NgayNghiViec, quanLiID (set some managers)
-- ======================
INSERT INTO NhanVien (NhanVienID, NgThue, Luong, isActive, NgayNghiViec, quanLiID) VALUES
(1, '2015-01-10', 12000000, 1, NULL, NULL),
(2, '2016-03-05', 10000000, 1, NULL, 1),
(3, '2017-07-20', 9500000, 1, NULL, 1),
(4, '2018-09-01', 9000000, 1, NULL, 2),
(5, '2019-11-11', 8500000, 1, NULL, 2),
(6, '2020-06-15', 8000000, 1, NULL, 2),
(7, '2014-04-04', 13000000, 1, NULL, 1),
(8, '2013-12-12', 14000000, 1, NULL, 7),
(9, '2012-08-08', 15000000, 1, NULL, 7),
(10,'2021-02-02', 7500000, 1, NULL, 5);

-- ======================
-- 6) KhachHang (10 rows) -- KhachHangID = NguoiDungID 11..20
-- ======================
INSERT INTO KhachHang (KhachHangID, HangThanhVien, DiemTichLuy) VALUES
(11, N'Silver', 120),
(12, N'Gold', 300),
(13, N'Silver', 50),
(14, N'Bronze', 10),
(15, N'Gold', 500),
(16, N'Silver', 70),
(17, N'Bronze', 5),
(18, N'Gold', 200),
(19, N'Silver', 40),
(20, N'VIP', 1000);

-- ======================
-- 7) GiamGia (10 rows) -- MaKH refers to KhachHangID 11..20
-- ======================
INSERT INTO GiamGia (MaKH, PhanTram, MoTa) VALUES
(11, 10, N'Giảm cho KH 11'),
(12, 15, N'Giảm cho KH 12'),
(13, 5, N'Giảm cho KH 13'),
(14, 20, N'Giảm cho KH 14'),
(15, 12, N'Giảm cho KH 15'),
(16, 8, N'Giảm cho KH 16'),
(17, 7, N'Giảm cho KH 17'),
(18, 10, N'Giảm cho KH 18'),
(19, 6, N'Giảm cho KH 19'),
(20, 25, N'Giảm cho KH 20');

-- ======================
-- 8) Phieu_Nhap_Hang (12 rows) -- NhanVienID reference 1..10
-- ======================
INSERT INTO Phieu_Nhap_Hang (NhanVienID, NgayNhap, GhiChu) VALUES
(1, '2025-01-05 10:00:00', N'PNH 1'),
(2, '2025-01-06 11:00:00', N'PNH 2'),
(3, '2025-01-07 12:00:00', N'PNH 3'),
(4, '2025-01-08 09:30:00', N'PNH 4'),
(5, '2025-01-09 14:20:00', N'PNH 5'),
(6, '2025-01-10 08:00:00', N'PNH 6'),
(7, '2025-01-11 15:15:00', N'PNH 7'),
(8, '2025-01-12 16:45:00', N'PNH 8'),
(9, '2025-01-13 17:30:00', N'PNH 9'),
(10,'2025-01-14 13:10:00', N'PNH 10'),
(1, '2025-01-15 10:05:00', N'PNH 11'),
(2, '2025-01-16 09:55:00', N'PNH 12');

-- ======================
-- 9) HangNhap (at least 12 rows) -- PhieuNhap_ID expected 1..12, HangID 1..15
-- ======================
INSERT INTO HangNhap (PhieuNhap_ID, HangID, SoLuong, DonGiaNhap) VALUES
(1, 1, 50, 50.00),
(1, 2, 30, 30.00),
(2, 3, 40, 20.00),
(3, 4, 20, 10.00),
(4, 5, 10, 70.00),
(5, 6, 60, 15.00),
(6, 7, 70, 12.00),
(7, 8, 25, 45.00),
(8, 9, 15, 100.00),
(9, 10, 100, 5.00),
(10,11, 20, 120.00),
(11,12, 30, 60.00),
(12,13, 200, 8.00);

-- ======================
-- 10) HoaDon (15 rows) -- KhachHangID may be NULL or 11..20; NhanVienID 1..10
-- ======================
INSERT INTO HoaDon (KhachHangID, NhanVienID, NgayLapHD, TongTien, GiamGia, ThanhTien, GhiChu, xacNhan) VALUES
(11, 1, '2025-02-01 10:00:00', 0, 0, 0, N'HD 1', 1),
(12, 2, '2025-02-02 11:00:00', 0, 0, 0, N'HD 2', 0),
(NULL, 3, '2025-02-03 12:00:00', 0, 0, 0, N'HD 3', 1),
(13, 4, '2025-02-04 09:00:00', 0, 0, 0, N'HD 4', 0),
(14, 5, '2025-02-05 14:00:00', 0, 0, 0, N'HD 5', 1),
(15, 6, '2025-02-06 08:30:00', 0, 0, 0, N'HD 6', 0),
(16, 7, '2025-02-07 15:45:00', 0, 0, 0, N'HD 7', 1),
(17, 8, '2025-02-08 16:20:00', 0, 0, 0, N'HD 8', 0),
(18, 9, '2025-02-09 17:10:00', 0, 0, 0, N'HD 9', 1),
(19,10, '2025-02-10 13:55:00', 0, 0, 0, N'HD 10', 0),
(20, 1, '2025-02-11 10:30:00', 0, 0, 0, N'HD 11', 1),
(11, 2, '2025-02-12 11:15:00', 0, 0, 0, N'HD 12', 0),
(NULL, 3, '2025-02-13 12:40:00', 0, 0, 0, N'HD 13', 1),
(12, 4, '2025-02-14 09:50:00', 0, 0, 0, N'HD 14', 0),
(13, 5, '2025-02-15 14:25:00', 0, 0, 0, N'HD 15', 1);

-- ======================
-- 11) CTHD (thêm >=15 rows) -- HoaDonID 1..15, HangID 1..15
-- ======================
INSERT INTO CTHD (HoaDonID, HangID, SoLuong) VALUES
(1, 1, 2.000),
(1, 2, 1.000),
(2, 3, 3.000),
(3, 4, 1.000),
(4, 5, 2.000),
(5, 6, 1.000),
(6, 7, 1.000),
(7, 8, 2.000),
(8, 9, 1.000),
(9,10, 4.000),
(10,11, 1.000),
(11,12, 2.000),
(12,13, 3.000),
(13,14, 1.000),
(14,15, 2.000),
(15,1, 1.000);

-- ======================
-- KẾT THÚC
-- ======================
-- Nếu muốn bạn có thể sau đó chạy UPDATE HoaDon để tính lại TongTien/GiamGia/ThanhTien
-- hoặc cập nhật SoLuongTon cho HangHoa theo số nhập + bán (tách xử lý riêng nếu cần).
