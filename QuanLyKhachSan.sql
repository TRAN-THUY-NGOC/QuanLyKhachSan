------------------------------------------------------------
-- 🏨 QUẢN LÝ KHÁCH SẠN — PHIÊN BẢN HOÀN CHỈNH
-- Tác giả: Bạn + ChatGPT hỗ trợ tối ưu
-- Mục đích: Tạo toàn bộ CSDL, dữ liệu mẫu, trigger, view
------------------------------------------------------------

-- =========================================================
-- 🔹 1. XÓA DATABASE CŨ (NẾU CÓ) & TẠO MỚI
-- =========================================================
IF DB_ID('QuanLyKhachSan') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyKhachSan SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyKhachSan;
END
GO

CREATE DATABASE QuanLyKhachSan;
GO

USE QuanLyKhachSan;
GO

-- =========================================================
-- 🔹 2. TẠO BẢNG CHÍNH
-- =========================================================

CREATE TABLE LoaiPhong (
    MaLoai NVARCHAR(12) PRIMARY KEY NOT NULL,
    TenLoai NVARCHAR(255) NOT NULL,
    SoNguoiChuan INT NOT NULL,
    SoNguoiToiDa INT NOT NULL,
    DonGia FLOAT NOT NULL,
    GhiChu NVARCHAR(255)
);

CREATE TABLE Phong (
    MaPhong NVARCHAR(12) PRIMARY KEY NOT NULL,
    TenPhong NVARCHAR(255) NOT NULL,
    MaLoai NVARCHAR(12) NOT NULL,
    TinhTrang NVARCHAR(20) NOT NULL CHECK (TinhTrang IN (N'Trống', N'Đang thuê', N'Đã đặt', N'Đang bảo trì')),
    FOREIGN KEY (MaLoai) REFERENCES LoaiPhong(MaLoai)
);



CREATE TABLE KhachHang (
    MaKhachHang INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    TenKhachHang NVARCHAR(255) NOT NULL,
    CMND NVARCHAR(13) NOT NULL,
    DiaChi NVARCHAR(255) NOT NULL,
    SoDienThoai NVARCHAR(13) NOT NULL
);

CREATE TABLE DichVu (
    MaDichVu NVARCHAR(12) PRIMARY KEY NOT NULL,
    LoaiDichVu NVARCHAR(255) NOT NULL,
    TenDichVu NVARCHAR(255) NOT NULL,
    DonGia FLOAT NOT NULL
);

CREATE TABLE NhanVien (
    MaNhanVien NVARCHAR(12) PRIMARY KEY NOT NULL,
    TenNhanVien NVARCHAR(255) NOT NULL,
    GioiTinh NVARCHAR(5) NOT NULL,
    NgaySinh DATE NOT NULL,
    DiaChi NVARCHAR(255) NOT NULL,
    SoDienThoai NVARCHAR(13) NOT NULL,
    ChucVu NVARCHAR(100) NOT NULL
);

CREATE TABLE Account (
    MaNhanVien NVARCHAR(12) PRIMARY KEY NOT NULL,
    TaiKhoan NVARCHAR(255) NOT NULL,
    MatKhau NVARCHAR(255) NOT NULL,
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);

CREATE TABLE DatPhong(
	MaDatPhong INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
	MaKhachHang INT NOT NULL,
    MaPhong NVARCHAR(12) NOT NULL,
	NgayDat DATE NOT NULL,
    NgayVao DATE NOT NULL, 
    NgayRa DATE NOT NULL,
    DatCoc FLOAT NOT NULL,
    TrangThai NVARCHAR(50) NULL,
	FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
	FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong)
);

CREATE TABLE ThuePhong (
    MaThue INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    MaKhachHang INT NOT NULL,
    MaPhong NVARCHAR(12) NOT NULL,
    NgayVao DATE NOT NULL, 
    NgayRa DATE NOT NULL,
    DatCoc FLOAT NOT NULL,
    TrangThai NVARCHAR(50) NULL,
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong)
);

CREATE TABLE SuDungDichVu (
    MaSuDung INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    MaThue INT NOT NULL,
    MaDichVu NVARCHAR(12) NOT NULL,
    Ngay DATE NOT NULL,
    SoLuong INT NOT NULL,
    DonGia FLOAT NOT NULL,
    FOREIGN KEY (MaThue) REFERENCES ThuePhong(MaThue),
    FOREIGN KEY (MaDichVu) REFERENCES DichVu(MaDichVu)
);

CREATE TABLE ThanhToan (
    MaThanhToan INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    MaThue INT NOT NULL,
    MaKhachHang INT NOT NULL,
    MaPhong NVARCHAR(12) NOT NULL,
    NgayVao DATE NOT NULL,
    NgayRa DATE NOT NULL,
    DatCoc FLOAT NOT NULL,
    Thu FLOAT NOT NULL,
    ThanhTien FLOAT NOT NULL,
    NgayLap DATE NOT NULL DEFAULT GETDATE(),
    NguoiLap NVARCHAR(255),
    TenKhachHang NVARCHAR(255),
    FOREIGN KEY (MaThue) REFERENCES ThuePhong(MaThue),
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong)
);
-- Dùng ALTER TABLE để thêm 2 cột mới vào bảng ThanhToan
ALTER TABLE ThanhToan ADD GiaPhong FLOAT NULL;
ALTER TABLE ThanhToan ADD PhiDichVu FLOAT NULL;
GO

-- Cập nhật dữ liệu mẫu cũ (vì dữ liệu mẫu đã có sẵn)
-- Lấy đơn giá phòng (LoaiPhong.DonGia) và tổng tiền dịch vụ (TienDichVu)
-- Giả sử GiaPhong = DonGia * SoNgayThue (NgayRa - NgayVao)
-- Giả sử PhiDichVu = Tổng tiền dịch vụ của MaThue đó

UPDATE tt
SET 
    -- GiaPhong = Đơn giá loại phòng * Số ngày thuê
    tt.GiaPhong = DATEDIFF(DAY, tt.NgayVao, tt.NgayRa) * lp.DonGia,
    -- PhiDichVu = Tổng tiền dịch vụ đã sử dụng
    tt.PhiDichVu = ISNULL(T.TongTienDichVu, 0)
FROM ThanhToan tt
JOIN ThuePhong tp ON tt.MaThue = tp.MaThue
JOIN Phong p ON tp.MaPhong = p.MaPhong
JOIN LoaiPhong lp ON p.MaLoai = lp.MaLoai
LEFT JOIN (
    SELECT MaThue, SUM(SoLuong * DonGia) AS TongTienDichVu
    FROM SuDungDichVu
    GROUP BY MaThue
) AS T ON tt.MaThue = T.MaThue;
GO

-- CẬP NHẬT LẠI GIÁ TRỊ CỦA CỘT THU VÀ THANHTIEN
-- Thu (mới) = GiaPhong + PhiDichVu
-- ThanhTien = Thu (mới) - DatCoc
UPDATE ThanhToan
SET
    Thu = GiaPhong + PhiDichVu,
    ThanhTien = (GiaPhong + PhiDichVu) - DatCoc
WHERE MaThanhToan IN (1, 2); -- Áp dụng cho các bản ghi mẫu
GO
CREATE TABLE TroGiup (
    MaTroGiup INT IDENTITY(1,1) PRIMARY KEY,
    TieuDe NVARCHAR(255) NOT NULL,
    NoiDung NVARCHAR(MAX) NOT NULL
);
GO

-- =========================================================
-- 🔹 3. DỮ LIỆU MẪU
-- =========================================================

-- Loại phòng
-- Xóa dữ liệu cũ (nếu cần)
DELETE FROM LoaiPhong;

INSERT INTO LoaiPhong (MaLoai, TenLoai, SoNguoiChuan, SoNguoiToiDa, DonGia, GhiChu)
VALUES
(N'T1', N'Thường 1', 1, 2, 500000, N'Phòng 1 giường'),
(N'T2', N'Thường 2', 2, 4, 1000000, N'Phòng 2 giường'),
(N'V1', N'VIP 1', 1, 2, 1200000, N'Phòng VIP 1 giường'),
(N'V2', N'VIP 2', 2, 4, 1800000, N'Phòng VIP 2 giường');


-- Phòng
INSERT INTO Phong VALUES
(N'P101', N'Phòng 101', N'T1', N'Trống'),
(N'P102', N'Phòng 102', N'T1', N'Trống'),
(N'P201', N'Phòng 201', N'T2', N'Trống'),
(N'P202', N'Phòng 202', N'T2', N'Trống'),
(N'P301', N'Phòng 301', N'V1', N'Trống'),
(N'P302', N'Phòng 302', N'V2', N'Trống'),
(N'P401', N'Phòng 401', N'V2', N'Trống');

-- Khách hàng
INSERT INTO KhachHang (TenKhachHang, CMND, DiaChi, SoDienThoai) VALUES
(N'Nguyễn Văn An', N'123456789', N'TPHCM', N'0909123456'),
(N'Lê Thị Bình', N'987654321', N'Hà Nội', N'0912345678'),
(N'Trần Văn Cường', N'456789123', N'Đà Nẵng', N'0988888888');

-- Dịch vụ
INSERT INTO DichVu VALUES
(N'Coca01', N'Nước uống', N'Nước ngọt Coca 390ml', 10000),
(N'Pepsi01', N'Nước uống', N'Nước ngọt Pepsi 330ml', 12000),
(N'Bia01', N'Nước uống', N'Bia Heineken lon', 20000),
(N'GiatUi', N'Dịch vụ', N'Giặt ủi quần áo', 30000);

-- Nhân viên
INSERT INTO NhanVien VALUES
(N'admin', N'Lê Đình Khang', N'Nam', '2001-07-06', N'TPHCM', N'0777749922', N'Admin'),
(N'QLDV01', N'Nguyễn Văn A', N'Nam', '2001-02-20', N'TPHCM', N'07674376636', N'Quản lý dịch vụ'),
(N'QLP01', N'Nguyễn Văn B', N'Nam', '2001-01-01', N'TPHCM', N'0288826636', N'Quản lý phòng'),
(N'QLNV01', N'Trần Văn A', N'Nam', '2001-05-19', N'TPHCM', N'0888405052', N'Quản lý nhân viên'),
(N'QLKH01', N'Nguyễn Thị C', N'Nữ', '2001-03-20', N'TPHCM', N'07674376636', N'Quản lý khách hàng'),
(N'LT01', N'Lê Văn D', N'Nam', '2001-09-01', N'TPHCM', N'0288826636', N'Lễ tân'),
(N'KT01', N'Nguyễn Thị E', N'Nữ', '2001-01-02', N'TPHCM', N'0288826636', N'Kế toán');

-- Tài khoản
INSERT INTO Account VALUES
(N'admin', N'admin01', N'123'),
(N'QLDV01', N'QLDV01', N'123'),
(N'QLP01', N'QLP01', N'123'),
(N'QLNV01', N'QLNV01', N'123'),
(N'QLKH01', N'QLKH01', N'123'),
(N'LT01', N'LT01', N'123'),
(N'KT01', N'KT01', N'123');

-- Thuê phòng
INSERT INTO ThuePhong (MaKhachHang, MaPhong, NgayVao, NgayRa, DatCoc)
VALUES
(1, N'P101', '2025-11-01', '2025-11-05', 500000),
(2, N'P201', '2025-11-03', '2025-11-06', 400000),
(3, N'P301', '2025-11-02', '2025-11-07', 600000);

-- Dịch vụ sử dụng
INSERT INTO SuDungDichVu (MaThue, MaKhachHang, MaDichVu, Ngay, SoLuong, DonGia)
VALUES
(1, 1, N'Coca01', '2025-11-02', 3, 10000),
(1, 1, N'Pepsi01', '2025-11-03', 2, 12000),
(2, 2, N'GiatUi', '2025-11-04', 1, 30000),
(3, 3, N'Bia01', '2025-11-05', 5, 20000);

-- Thanh toán
INSERT INTO ThanhToan (MaThue, MaKhachHang, MaPhong, NgayVao, NgayRa, DatCoc, Thu, ThanhTien, NguoiLap, TenKhachHang)
VALUES
(1, 1, N'P101', '2025-11-01', '2025-11-05', 500000, 2000000, 2000000 + (3*10000 + 2*12000) - 500000, N'Lê Văn D', N'Nguyễn Văn An'),
(2, 2, N'P201', '2025-11-03', '2025-11-06', 400000, 3000000, 3000000 + 30000 - 400000, N'Lê Văn D', N'Lê Thị Bình');
GO

-- =========================================================
-- 🔹 4. TRIGGER QUẢN LÝ TÌNH TRẠNG PHÒNG
-- =========================================================

CREATE TRIGGER trg_Phong_DangThue
ON ThuePhong
AFTER INSERT
AS
BEGIN
    UPDATE p SET p.TinhTrang = N'Đang thuê'
    FROM Phong p
    INNER JOIN inserted i ON p.MaPhong = i.MaPhong;
END;
GO

CREATE TRIGGER trg_Phong_TroLaiTrong
ON ThuePhong
AFTER DELETE
AS
BEGIN
    UPDATE p SET p.TinhTrang = N'Trống'
    FROM Phong p
    INNER JOIN deleted d ON p.MaPhong = d.MaPhong;
END;
GO

CREATE TRIGGER trg_Phong_SauThanhToan
ON ThanhToan
AFTER INSERT
AS
BEGIN
    UPDATE p SET p.TinhTrang = N'Trống'
    FROM Phong p
    INNER JOIN ThuePhong tp ON p.MaPhong = tp.MaPhong
    INNER JOIN inserted i ON tp.MaThue = i.MaThue;
END;
GO

-- =========================================================
-- 🔹 5. VIEW HỖ TRỢ IN HÓA ĐƠN
-- =========================================================

CREATE VIEW v_HoaDonChiTiet AS
SELECT 
    tt.MaThanhToan,
    kh.TenKhachHang,
    kh.CMND,
    p.TenPhong,
    lp.TenLoai AS LoaiPhong,
    tp.NgayVao,
    tp.NgayRa,
    tp.DatCoc,
    tt.Thu AS TienPhong,
    ISNULL(SUM(sd.SoLuong * sd.DonGia), 0) AS TienDichVu,
    tt.ThanhTien AS TongTien,
    tt.NgayLap,
    tt.NguoiLap
FROM ThanhToan tt
JOIN ThuePhong tp ON tt.MaThue = tp.MaThue
JOIN KhachHang kh ON tp.MaKhachHang = kh.MaKhachHang
JOIN Phong p ON tp.MaPhong = p.MaPhong
JOIN LoaiPhong lp ON p.MaLoai = lp.MaLoai
LEFT JOIN SuDungDichVu sd ON tp.MaThue = sd.MaThue
GROUP BY tt.MaThanhToan, kh.TenKhachHang, kh.CMND, p.TenPhong, lp.TenLoai,
         tp.NgayVao, tp.NgayRa, tp.DatCoc, tt.Thu, tt.ThanhTien, tt.NgayLap, tt.NguoiLap;
GO
-- Sửa lại View v_HoaDonChiTiet để lấy GiaPhong và PhiDichVu trực tiếp từ ThanhToan

-- 3. Sửa lại View v_HoaDonChiTiet
ALTER VIEW v_HoaDonChiTiet AS
SELECT 
    tt.MaThanhToan,
    p.MaPhong,
    tt.MaKhachHang,
    kh.TenKhachHang AS HoTenKhachHang,
    tt.NgayLap,
    tt.NguoiLap,
    tt.NgayVao,
    tt.NgayRa,
    tt.GiaPhong,
    tt.DatCoc,
    tt.PhiDichVu,
    tt.Thu AS TongTienTruocCoc, -- Đổi tên Thu thành TongTienTruocCoc (Tổng tiền phải thu)
    tt.ThanhTien AS TongTienSauCoc -- Đổi tên ThanhTien thành TongTienSauCoc (Tổng tiền thực nhận)
FROM ThanhToan tt
JOIN KhachHang kh ON tt.MaKhachHang = kh.MaKhachHang
JOIN Phong p ON tt.MaPhong = p.MaPhong;
GO

-- =========================================================
-- 🔹 6. KIỂM TRA DỮ LIỆU
-- =========================================================

SELECT * FROM v_HoaDonChiTiet ORDER BY NgayLap DESC;
SELECT MaPhong, TinhTrang FROM Phong;
PRINT N'✅ Cơ sở dữ liệu QuanLyKhachSan đã được tạo thành công!';
GO

