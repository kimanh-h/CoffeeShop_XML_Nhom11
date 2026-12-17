/* MOC COFFEE - DATABASE SETUP / MIGRATION
   SQL Server - Windows Authentication. Script idempotent: không DROP database, không xóa dữ liệu.
*/
USE master;
GO
IF DB_ID(N'ShopCafeDB') IS NULL CREATE DATABASE ShopCafeDB;
GO
USE ShopCafeDB;
GO
IF OBJECT_ID(N'dbo.Mon',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.Mon(ID_Mon INT IDENTITY(1,1) PRIMARY KEY,TenMon NVARCHAR(100) NOT NULL,Gia DECIMAL(18,2) NOT NULL CHECK(Gia>=0),LoaiMon NVARCHAR(50) NOT NULL);
END;
IF OBJECT_ID(N'dbo.NhanVien',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.NhanVien(ID_NhanVien INT IDENTITY(1,1) PRIMARY KEY,TenNhanVien NVARCHAR(100) NOT NULL,ChucVu NVARCHAR(50) NOT NULL,MatKhau NVARCHAR(100) NOT NULL);
END;
IF OBJECT_ID(N'dbo.KhachHang',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.KhachHang(ID_KhachHang INT IDENTITY(1,1) PRIMARY KEY,TenKhachHang NVARCHAR(100) NOT NULL,SoDienThoai NVARCHAR(15) NOT NULL,DiemTichLuy INT NOT NULL CONSTRAINT DF_KhachHang_Diem DEFAULT(0) CHECK(DiemTichLuy>=0));
END;
IF OBJECT_ID(N'dbo.HoaDon',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.HoaDon(ID_HoaDon INT IDENTITY(1,1) PRIMARY KEY,NgayLap DATETIME NOT NULL CONSTRAINT DF_HoaDon_Ngay DEFAULT(GETDATE()),TongTien DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_Tong DEFAULT(0) CHECK(TongTien>=0),ID_NhanVien INT NULL,CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY(ID_NhanVien) REFERENCES dbo.NhanVien(ID_NhanVien));
END;
IF OBJECT_ID(N'dbo.ChiTietHoaDon',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.ChiTietHoaDon(ID_CTHD INT IDENTITY(1,1) PRIMARY KEY,ID_HoaDon INT NOT NULL,ID_Mon INT NOT NULL,SoLuong INT NOT NULL CHECK(SoLuong>0),ThanhTien DECIMAL(18,2) NOT NULL CHECK(ThanhTien>=0),ID_KhachHang INT NULL,CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY(ID_HoaDon) REFERENCES dbo.HoaDon(ID_HoaDon),CONSTRAINT FK_CTHD_Mon FOREIGN KEY(ID_Mon) REFERENCES dbo.Mon(ID_Mon),CONSTRAINT FK_CTHD_KhachHang FOREIGN KEY(ID_KhachHang) REFERENCES dbo.KhachHang(ID_KhachHang));
END;
IF COL_LENGTH('dbo.ChiTietHoaDon','ID_KhachHang') IS NULL ALTER TABLE dbo.ChiTietHoaDon ADD ID_KhachHang INT NULL;
IF OBJECT_ID(N'dbo.FK_CTHD_KhachHang',N'F') IS NULL AND COL_LENGTH('dbo.ChiTietHoaDon','ID_KhachHang') IS NOT NULL
 ALTER TABLE dbo.ChiTietHoaDon ADD CONSTRAINT FK_CTHD_KhachHang FOREIGN KEY(ID_KhachHang) REFERENCES dbo.KhachHang(ID_KhachHang);
GO
/* Tài khoản ứng dụng: mật khẩu lưu SHA-256, phân quyền ADMIN / QUANLY / NHANVIEN. */
IF OBJECT_ID(N'dbo.TaiKhoan',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.TaiKhoan(
  ID_TaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
  TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
  MatKhauHash CHAR(64) NOT NULL,
  VaiTro NVARCHAR(20) NOT NULL CHECK(VaiTro IN(N'ADMIN',N'QUANLY',N'NHANVIEN')),
  ID_NhanVien INT NULL,
  TrangThai BIT NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT(1),
  CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY(ID_NhanVien) REFERENCES dbo.NhanVien(ID_NhanVien)
 );
END;
GO
/* Dữ liệu mẫu chỉ thêm khi bảng tương ứng đang rỗng. */
IF NOT EXISTS(SELECT 1 FROM dbo.Mon)
 INSERT dbo.Mon(TenMon,Gia,LoaiMon) VALUES
 (N'Cà phê đen',20000,N'Cà phê'),(N'Cà phê sữa',25000,N'Cà phê'),(N'Bạc xỉu',28000,N'Cà phê'),
 (N'Trà đào cam sả',35000,N'Trà'),(N'Matcha Latte',38000,N'Trà'),(N'Cold Brew',35000,N'Cà phê'),
 (N'Croissant bơ',22000,N'Bánh ngọt'),(N'Tiramisu',42000,N'Bánh ngọt');
IF NOT EXISTS(SELECT 1 FROM dbo.NhanVien)
 INSERT dbo.NhanVien(TenNhanVien,ChucVu,MatKhau) VALUES(N'Nguyễn Minh Anh',N'Quản lý',N'123456'),(N'Trần Gia Huy',N'Nhân viên',N'123456'),(N'Lê Ngọc Mai',N'Nhân viên',N'123456');
IF NOT EXISTS(SELECT 1 FROM dbo.KhachHang)
 INSERT dbo.KhachHang(TenKhachHang,SoDienThoai,DiemTichLuy) VALUES(N'Lê Minh',N'0901234567',10),(N'Hoàng Anh',N'0987654321',5),(N'Phạm Gia Hân',N'0912345678',18);
IF NOT EXISTS(SELECT 1 FROM dbo.HoaDon)
 INSERT dbo.HoaDon(NgayLap,TongTien,ID_NhanVien) VALUES(GETDATE(),45000,(SELECT MIN(ID_NhanVien) FROM dbo.NhanVien));
IF NOT EXISTS(SELECT 1 FROM dbo.ChiTietHoaDon) AND EXISTS(SELECT 1 FROM dbo.HoaDon) AND EXISTS(SELECT 1 FROM dbo.Mon)
BEGIN
 DECLARE @SeedInvoiceId INT=(SELECT MIN(ID_HoaDon) FROM dbo.HoaDon);
 INSERT dbo.ChiTietHoaDon(ID_HoaDon,ID_Mon,SoLuong,ThanhTien,ID_KhachHang)
 SELECT TOP 2 @SeedInvoiceId,m.ID_Mon,1,m.Gia,(SELECT MIN(ID_KhachHang) FROM dbo.KhachHang)
 FROM dbo.Mon m ORDER BY m.ID_Mon;
 UPDATE dbo.HoaDon SET TongTien=(SELECT ISNULL(SUM(ThanhTien),0) FROM dbo.ChiTietHoaDon WHERE ID_HoaDon=@SeedInvoiceId) WHERE ID_HoaDon=@SeedInvoiceId;
END;
/* Hash SHA-256 của chuỗi 123456: 8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92 */
IF NOT EXISTS(SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap=N'admin')
 INSERT dbo.TaiKhoan(TenDangNhap,MatKhauHash,VaiTro,ID_NhanVien) VALUES(N'admin',N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92',N'ADMIN',NULL);
IF NOT EXISTS(SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap=N'quanly')
 INSERT dbo.TaiKhoan(TenDangNhap,MatKhauHash,VaiTro,ID_NhanVien) SELECT N'quanly',N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92',N'QUANLY',COALESCE((SELECT MIN(ID_NhanVien) FROM dbo.NhanVien WHERE ChucVu=N'Quản lý'),(SELECT MIN(ID_NhanVien) FROM dbo.NhanVien));
IF NOT EXISTS(SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap=N'nhanvien')
 INSERT dbo.TaiKhoan(TenDangNhap,MatKhauHash,VaiTro,ID_NhanVien) SELECT N'nhanvien',N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92',N'NHANVIEN',COALESCE((SELECT MIN(ID_NhanVien) FROM dbo.NhanVien WHERE ChucVu=N'Nhân viên'),(SELECT MAX(ID_NhanVien) FROM dbo.NhanVien));
GO
SELECT N'ShopCafeDB đã sẵn sàng' AS ThongBao;
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME;
GO
