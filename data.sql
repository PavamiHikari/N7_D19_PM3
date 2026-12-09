DROP DATABASE DGTT_Data
GO

CREATE DATABASE DGTT_Data
GO

USE DGTT_Data
GO

CREATE TABLE VaiTro
(
    MaVaiTro INT IDENTITY(1, 1) NOT NULL, -- Khóa tự tăng
    TenVaiTro NVARCHAR(50) NOT NULL, -- Admin / TacGia / DocGia
    MoTa NVARCHAR(255) NULL,

    CONSTRAINT PK_VaiTro PRIMARY KEY (MaVaiTro),
    CONSTRAINT UQ_VaiTro_TenVaiTro UNIQUE (TenVaiTro)
);
GO


CREATE TABLE NguoiDung
(
    MaNguoiDung INT IDENTITY(1, 1) NOT NULL,    -- Khóa tự tăng
    TenDangNhap VARCHAR(50) NOT NULL,   -- Không dấu, duy nhất
    MatKhau VARCHAR(50) NOT NULL,   -- Không dấu
    TenNguoiDung NVARCHAR(100) NOT NULL,
    AnhDaiDien NVARCHAR(MAX) NULL,
    MaVaiTro INT NOT NULL,
    TrangThai VARCHAR(20) NOT NULL CONSTRAINT DF_NguoiDung_TrangThai DEFAULT 'HoatDong',    -- HoatDong / BiKhoa
    NgayTao DATETIME NOT NULL CONSTRAINT DF_NguoiDung_NgayTao DEFAULT GETDATE(),
    LanDangNhapCuoi DATETIME NULL,

    CONSTRAINT PK_NguoiDung PRIMARY KEY (MaNguoiDung),
    CONSTRAINT UQ_NguoiDung_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT FK_NguoiDung_VaiTro FOREIGN KEY (MaVaiTro) REFERENCES VaiTro(MaVaiTro),
    CONSTRAINT CK_NguoiDung_TrangThai CHECK (TrangThai IN ('HoatDong', 'BiKhoa'))
);
GO

CREATE TABLE TacGia
(
    MaTacGia INT IDENTITY(1, 1) NOT NULL,   -- Khóa tự tăng
    MaNguoiDung INT NULL,   -- Liên kết tài khoản người dùng. Tác giả chưa có tài khoản người dùng là null
    ButDanh NVARCHAR(100) NOT NULL,
    GioiThieu NVARCHAR(MAX) NULL,
    AnhDaiDien NVARCHAR(MAX) NULL,
    TrangThai VARCHAR(20) NOT NULL CONSTRAINT DF_TacGia_TrangThai DEFAULT 'HoatDong',   -- HoatDong / TamNgung / BiKhoa
    NgayTao DATETIME NOT NULL CONSTRAINT DF_TacGia_NgayTao DEFAULT GETDATE(),

    CONSTRAINT PK_TacGia PRIMARY KEY (MaTacGia),
    CONSTRAINT UQ_TacGia_ButDanh UNIQUE (ButDanh),
    CONSTRAINT FK_TacGia_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT CK_TacGia_TrangThai CHECK (TrangThai IN ('HoatDong', 'TamNgung', 'BiKhoa'))
);
GO

-- 1 người dùng chỉ gắn 1 tác giả
CREATE UNIQUE INDEX UX_TacGia_MaNguoiDung ON TacGia(MaNguoiDung)
WHERE MaNguoiDung IS NOT NULL;
GO

CREATE TABLE TheLoai
(
    MaTheLoai INT IDENTITY(1, 1) NOT NULL,  -- Khóa tự tăng
    TenTheLoai NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500) NULL,

    CONSTRAINT PK_TheLoai PRIMARY KEY (MaTheLoai),
    CONSTRAINT UQ_TheLoai_TenTheLoai UNIQUE (TenTheLoai)
);
GO

CREATE TABLE Truyen
(
    MaTruyen INT IDENTITY(1, 1) NOT NULL,   -- Khóa tự tăng
    MaTacGia INT NOT NULL,
    TenTruyen NVARCHAR(255) NOT NULL,
    MoTa NVARCHAR(MAX),
    AnhBia NVARCHAR(MAX) NULL,
    TrangThaiPhatHanh VARCHAR(20) NOT NULL CONSTRAINT DF_Truyen_TrangThaiPhatHanh DEFAULT 'DangTienHanh',   -- DangTienHanh / HoanThanh / TamNgung
    TrangThaiDuyet VARCHAR(20) NOT NULL CONSTRAINT DF_Truyen_TrangThaiDuyet DEFAULT 'ChoDuyet',     -- ChoDuyet / DaDuyet / TuChoi / YeuCauChinhSua
    LenTop BIT NOT NULL CONSTRAINT DF_Tuyen_LenTop DEFAULT 0,   -- 0: Thường / 1: Lên top
    LuotDoc BIGINT NOT NULL CONSTRAINT DF_Truyen_LuotDoc DEFAULT 0,
    NgayTao DATETIME NOT NULL CONSTRAINT DF_Truyen_NgayTao DEFAULT GETDATE(),
    CapNhatGanNhat DATETIME NOT NULL CONSTRAINT DF_Truyen_CapNhatGanNhat DEFAULT GETDATE(),

    CONSTRAINT PK_Truyen PRIMARY KEY (MaTruyen),
    CONSTRAINT FK_Truyen_TacGia FOREIGN KEY (MaTacGia) REFERENCES TacGia(MaTacGia),
    CONSTRAINT CK_Truyen_TrangThaiPhatHanh CHECK (TrangThaiPhatHanh IN ('DangTienHanh', 'HoanThanh', 'TamNgung')),
    CONSTRAINT CK_Truyen_TrangThaiDuyet CHECK (TrangThaiDuyet IN ('ChoDuyet', 'DaDuyet', 'TuChoi', 'YeuCauChinhSua')),
    CONSTRAINT CK_Truyen_LuotDoc CHECK (LuotDoc >= 0)
);
GO

CREATE TABLE Truyen_TheLoai
(
    MaTruyen INT NOT NULL,
    MaTheLoai INT NOT NULL,

    CONSTRAINT PK_Truyen_TheLoai PRIMARY KEY (MaTruyen, MaTheLoai),
    CONSTRAINT FK_TruyenTheLoai_Truyen FOREIGN KEY (MaTruyen) REFERENCES Truyen(MaTruyen) ON DELETE CASCADE,
    CONSTRAINT FK_TruyenTheLoai_TheLoai FOREIGN KEY (MaTheLoai) REFERENCES TheLoai(MaTheLoai) ON DELETE CASCADE
);
GO

CREATE TABLE Tap
(
    MaTap INT IDENTITY(1, 1) NOT NULL,
    MaTruyen INT NOT NULL,
    SoTap INT NOT NULL,
    TieuDe NVARCHAR(255) NULL,
    AnhBia NVARCHAR(500) NULL,
    MoTa NVARCHAR(MAX) NULL,
    TrangThaiXuatBan VARCHAR(20) NOT NULL CONSTRAINT DF_Tap_TrangThaiXuatBan DEFAULT 'BanNhap', -- BanNhap / DaXuatBan / An
    NgayTao DATETIME NOT NULL CONSTRAINT DF_Tap_NgayTao DEFAULT GETDATE(),
    NgayCapNhat DATETIME NOT NULL CONSTRAINT DF_Tap_NgayCapNhat DEFAULT GETDATE(),

    CONSTRAINT PK_Tap PRIMARY KEY (MaTap),
    CONSTRAINT UQ_Tap_Truyen_SoTap UNIQUE (MaTruyen, SoTap),
    CONSTRAINT FK_Tap_Truyen FOREIGN KEY (MaTruyen) REFERENCES Truyen(MaTruyen) ON DELETE CASCADE,
    CONSTRAINT CK_Tap_SoTap CHECK (SoTap > 0),
    CONSTRAINT CK_Tap_TrangThaiXuatBan CHECK (TrangThaiXuatBan IN ('BanNhap', 'DaXuatBan', 'An'))
);
GO

CREATE TABLE Chuong
(
    MaChuong INT IDENTITY(1, 1) NOT NULL,
    MaTruyen INT NOT NULL,
    MaTap INT NULL,
    SoChuong INT NOT NULL,
    TieuDe NVARCHAR(255) NULL,
    NoiDung NVARCHAR(MAX) NOT NULL,
    TrangThaiXuatBan VARCHAR(20) NOT NULL CONSTRAINT DF_Chuong_TrangThaiXuatBan DEFAULT 'BanNhap', -- BanNhap / DaXuatBan / An
    LuotDoc BIGINT NOT NULL CONSTRAINT DF_Chuong_LuotDoc DEFAULT 0,
    NgayTao DATETIME NOT NULL CONSTRAINT DF_Chuong_NgayTao DEFAULT GETDATE(),
    NgayCapNhat DATETIME NOT NULL CONSTRAINT DF_Chuong_NgayCapNhat DEFAULT GETDATE(),

    CONSTRAINT PK_Chuong PRIMARY KEY (MaChuong),
    CONSTRAINT UQ_Chuong_Truyen_SoChuong UNIQUE (MaTruyen, SoChuong),
    CONSTRAINT FK_Chuong_Truyen FOREIGN KEY (MaTruyen) REFERENCES Truyen(MaTruyen) ON DELETE CASCADE,
    CONSTRAINT FK_Chuong_Tap FOREIGN KEY (MaTap) REFERENCES Tap(MaTap),
    CONSTRAINT CK_Chuong_SoChuong CHECK (SoChuong > 0),
    CONSTRAINT CK_Chuong_TrangThaiXuatBan CHECK (TrangThaiXuatBan IN ('BanNhap', 'DaXuatBan', 'An')),
    CONSTRAINT CK_Chuong_LuotDoc CHECK (LuotDoc >= 0)
);
GO



CREATE TABLE KiemDuyetTruyen
(
    MaKiemDuyet INT IDENTITY(1, 1) NOT NULL,
    MaTruyen INT NOT NULL,
    MaAdmin INT NOT NULL,
    KetQua VARCHAR(20) NOT NULL,    -- DaDuyet / TuChoi / YeuCauChinhSua
    LiDo NVARCHAR(1000) NULL,
    NgayDuyet DATETIME NOT NULL CONSTRAINT DF_KiemDuyetTruyen_NgayDuyet DEFAULT GETDATE(),

    CONSTRAINT PK_KiemDuyetTruyen PRIMARY KEY (MaKiemDuyet),
    CONSTRAINT FK_KiemDuyetTruyen_Truyen FOREIGN KEY (MaTruyen) REFERENCES Truyen(MaTruyen) ON DELETE CASCADE,
    CONSTRAINT FK_KiemDuyetTruyen_Admin FOREIGN KEY (MaAdmin) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT CK_KiemDuyetTruyen_KetQua CHECK (KetQua IN ('DaDuyet', 'TuChoi', 'YeuCauChinhSua'))
);
GO

CREATE TABLE BinhLuan
(
    MaBinhLuan INT IDENTITY(1, 1) NOT NULL,
    MaNguoiDung INT NOT NULL,
    MaTruyen INT NOT NULL,
    MaTap INT NULL,
    MaChuong INT NULL,
    NoiDung NVARCHAR(2000) NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_BinhLuan_TrangThai DEFAULT 'HienThi', -- HienThi / An / DaXoa
    NgayTao DATETIME NOT NULL CONSTRAINT DF_BinhLuan_NgayTao DEFAULT GETDATE(),

    CONSTRAINT PK_BinhLuan PRIMARY KEY (MaBinhLuan),
    CONSTRAINT FK_BinhLuan_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT FK_BinhLuan_Truyen FOREIGN KEY (MaTruyen) REFERENCES Truyen(MaTruyen) ON DELETE CASCADE,
    CONSTRAINT FK_BinhLuan_Tap FOREIGN KEY (MaTap) REFERENCES Tap(MaTap),
    CONSTRAINT FK_BinhLuan_Chuong FOREIGN KEY (MaChuong) REFERENCES Chuong(MaChuong),
    CONSTRAINT CK_BinhLuan_TrangThai CHECK (TrangThai IN ('HienThi', 'An', 'DaXoa'))
);
GO

CREATE TABLE ViPham
(
    MaBaoCao INT IDENTITY(1, 1) NOT NULL,
    MaNguoiBaoCao INT NOT NULL,
    LoaiDoiTuong VARCHAR(20) NOT NULL, -- Truyen / Tap / Chuong / NguoiDung / TacGia / BinhLuan
    MaTruyen INT NULL,
    MaTap INT NULL,
    MaChuong INT NULL,
    MaTaiKhoanBiBaoCao INT NULL,
    MaTacGia INT NULL,
    MaBinhLuan INT NULL,
    LiDo NVARCHAR(1000) NOT NULL,
    TrangThai VARCHAR(20) NOT NULL CONSTRAINT DF_BaoCaoViPham_TrangThai DEFAULT 'ChoXuLy', -- ChoXuLy / DangXuLy / DaXuLy / TuChoi
    MaAdminXuLy INT NULL,
    GhiChuXuLy NVARCHAR(1000) NULL,
    NgayBaoCao DATETIME NOT NULL CONSTRAINT DF_ViPham_NgayBaoCao DEFAULT GETDATE(),
    NgayXuLy DATETIME NULL,

    CONSTRAINT PK_BaoCaoViPham PRIMARY KEY (MaBaoCao),
    CONSTRAINT FK_BaoCao_NguoiBaoCao FOREIGN KEY (MaNguoiBaoCao) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT FK_BaoCao_Truyen FOREIGN KEY (MaTruyen) REFERENCES Truyen(MaTruyen),
    CONSTRAINT FK_BaoCao_Tap FOREIGN KEY (MaTap) REFERENCES Tap(MaTap),
    CONSTRAINT FK_BaoCao_Chuong FOREIGN KEY (MaChuong) REFERENCES Chuong(MaChuong),
    CONSTRAINT FK_BaoCao_TaiKhoanBiBaoCao FOREIGN KEY (MaTaiKhoanBiBaoCao) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT FK_BaoCao_TacGia FOREIGN KEY (MaTacGia) REFERENCES TacGia(MaTacGia),
    CONSTRAINT FK_BaoCao_BinhLuan FOREIGN KEY (MaBinhLuan) REFERENCES BinhLuan(MaBinhLuan),
    CONSTRAINT FK_BaoCao_AdminXuLy FOREIGN KEY (MaAdminXuLy) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT CK_BaoCao_LoaiDoiTuong CHECK (LoaiDoiTuong IN ('Truyen', 'Tap', 'Chuong', 'NguoiDung', 'TacGia', 'BinhLuan')),
    CONSTRAINT CK_BaoCao_TrangThai CHECK (TrangThai IN ('ChoXuLy', 'DangXuLy', 'DaXuLy', 'TuChoi')),
    CONSTRAINT CK_BaoCao_DoiTuong CHECK
    (
        (LoaiDoiTuong = 'Truyen' AND MaTruyen IS NOT NULL AND MaTap IS NULL AND MaChuong IS NULL AND MaTaiKhoanBiBaoCao IS NULL AND MaTacGia IS NULL AND MaBinhLuan IS NULL)
        OR
        (LoaiDoiTuong = 'Tap' AND MaTruyen IS NULL AND MaTap IS NOT NULL AND MaChuong IS NULL AND MaTaiKhoanBiBaoCao IS NULL AND MaTacGia IS NULL AND MaBinhLuan IS NULL)
        OR
        (LoaiDoiTuong = 'Chuong' AND MaTruyen IS NULL AND MaTap IS NULL AND MaChuong IS NOT NULL AND MaTaiKhoanBiBaoCao IS NULL AND MaTacGia IS NULL AND MaBinhLuan IS NULL)
        OR
        (LoaiDoiTuong = 'NguoiDung' AND MaTruyen IS NULL AND MaTap IS NULL AND MaChuong IS NULL AND MaTaiKhoanBiBaoCao IS NOT NULL AND MaTacGia IS NULL AND MaBinhLuan IS NULL)
        OR
        (LoaiDoiTuong = 'TacGia' AND MaTruyen IS NULL AND MaTap IS NULL AND MaChuong IS NULL AND MaTaiKhoanBiBaoCao IS NULL AND MaTacGia IS NOT NULL AND MaBinhLuan IS NULL)
        OR
        (LoaiDoiTuong = 'BinhLuan' AND MaTruyen IS NULL AND MaTap IS NULL AND MaChuong IS NULL AND MaTaiKhoanBiBaoCao IS NULL AND MaTacGia IS NULL AND MaBinhLuan IS NOT NULL)
    )
);
GO

CREATE TABLE Banner
(
    MaBanner INT IDENTITY(1, 1) NOT NULL,
    TieuDe NVARCHAR(200) NOT NULL,
    HinhAnh NVARCHAR(500) NULL, -- Hỗ trợ cả URL lẫn đường dẫn tệp Unicode trên máy
    ViTriHienThi VARCHAR(50) NOT NULL CONSTRAINT DF_Banner_ViTri DEFAULT 'TrangChu',
    ThuTuHienThi INT NOT NULL CONSTRAINT DF_Banner_ThuTu DEFAULT 0,
    NgayBatDau DATETIME NULL,
    NgayKetThuc DATETIME NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_Banner_TrangThai DEFAULT 1,    -- Hiển thị: 1 / Ẩn: 0
    MaAdminTao INT NOT NULL,
    NgayTao DATETIME NOT NULL CONSTRAINT DF_Banner_NgayTao DEFAULT GETDATE(),

    CONSTRAINT PK_Banner PRIMARY KEY (MaBanner),
    CONSTRAINT FK_Banner_AdminTao FOREIGN KEY (MaAdminTao) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT CK_Banner_ThuTu CHECK (ThuTuHienThi >= 0),
    CONSTRAINT CK_Banner_ThoiGian CHECK (NgayKetThuc IS NULL OR NgayBatDau IS NULL OR NgayKetThuc >= NgayBatDau)
);
GO

CREATE TABLE ThongBao
(
    MaThongBao INT IDENTITY(1, 1) NOT NULL,
    TieuDe NVARCHAR(255) NOT NULL,
    NoiDung NVARCHAR(MAX) NOT NULL,
    LoaiThongBao VARCHAR(30) NOT NULL CONSTRAINT DF_ThongBao_Loai DEFAULT 'HeThong',    -- HeThong / SuKien / BaoTri / Khac
    HienThiTrangChu BIT NOT NULL CONSTRAINT DF_ThongBao_HienThiTrangChu DEFAULT 0,  -- Ghim lên trang chủ: 0: Không / 1: Có
    MaAdminTao INT NOT NULL,
    NgayTao DATETIME NOT NULL CONSTRAINT DF_ThongBao_NgayTao DEFAULT GETDATE(),
    NgayHetHan DATETIME NULL,

    CONSTRAINT PK_ThongBao PRIMARY KEY (MaThongBao),
    CONSTRAINT FK_ThongBao_AdminTao FOREIGN KEY (MaAdminTao) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT CK_ThongBao_Loai CHECK (LoaiThongBao IN ('HeThong', 'SuKien', 'BaoTri', 'Khac')),
    CONSTRAINT CK_ThongBao_NgayHetHan CHECK (NgayHetHan IS NULL OR NgayHetHan >= NgayTao)
);
GO

CREATE TABLE LichSuDoc
(
    MaLichSu BIGINT IDENTITY(1, 1) NOT NULL,
    MaNguoiDung INT NULL,
    MaTruyen INT NOT NULL,
    MaChuong INT NOT NULL,
    ThoiGianDoc DATETIME NOT NULL CONSTRAINT DF_LichSuDoc_ThoiGianDoc DEFAULT GETDATE(),

    CONSTRAINT PK_LichSuDoc PRIMARY KEY (MaLichSu),
    CONSTRAINT FK_LichSuDoc_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT FK_LichSuDoc_Truyen FOREIGN KEY (MaTruyen) REFERENCES Truyen(MaTruyen) ON DELETE CASCADE,
    CONSTRAINT FK_LichSuDoc_Chuong FOREIGN KEY (MaChuong) REFERENCES Chuong(MaChuong)
);
GO

-- CREATE TABLE NhatKyHoatDong
-- (
--     MaNhatKy BIGINT IDENTITY(1, 1) NOT NULL,
--     MaNguoiDung INT NULL,
--     HanhDong 
-- )

CREATE TABLE CauHinh
(
    MaCauHinh INT IDENTITY(1, 1) NOT NULL,
    TenCauHinh NVARCHAR(100) NOT NULL,
    ThietLap NVARCHAR(MAX) NULL,
    GiaTriMacDinh NVARCHAR(MAX) NULL,
    NhomCauHinh NVARCHAR(50) NOT NULL CONSTRAINT DF_CauHinh_Nhom DEFAULT N'Chung',  -- Phân loại cấu hình
    MoTa NVARCHAR(500) NULL,
    MaAdminCapNhat INT NULL,
    NgayCapNhat DATETIME NOT NULL CONSTRAINT DF_CauHinh_NgayCapNhat DEFAULT GETDATE(),

    CONSTRAINT PK_CauHinh PRIMARY KEY (MaCauHinh),
    CONSTRAINT UQ_CauHinh_Ten UNIQUE (TenCauHinh),
    CONSTRAINT FK_CauHinh_Admin FOREIGN KEY (MaAdminCapNhat) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT CK_CauHinh_Nhom CHECK (NhomCauHinh IN (N'Chung', N'Web', N'Giới Hạn', N'Quy Định', N'Trạng Thái'))
)
GO