USE DGTT_Data;
GO

-- =============================================
-- 1. VaiTro (Đủ 3 vai trò: Admin / TacGia / DocGia, kèm MoTa NULL)
-- =============================================
INSERT INTO VaiTro (TenVaiTro, MoTa) VALUES
(N'Admin',  N'Quản trị viên hệ thống, kiểm duyệt truyện và xử lý vi phạm'), -- MaVaiTro = 1
(N'TacGia', N'Tác giả hoặc dịch giả đăng tải Light Novel'),                -- MaVaiTro = 2
(N'DocGia', NULL);                                                         -- MaVaiTro = 3 (MoTa NULL)
GO

-- =============================================
-- 2. NguoiDung (Đủ HoatDong / BiKhoa, đủ 3 vai trò, có/không AnhDaiDien & LanDangNhapCuoi)
-- =============================================
INSERT INTO NguoiDung (TenDangNhap, MatKhau, TenNguoiDung, AnhDaiDien, MaVaiTro, TrangThai, NgayTao, LanDangNhapCuoi) VALUES
('admin_chinh',   'Admin@123',   N'Nguyễn Quản Trị',  N'https://cdn.example.com/avt/admin1.png', 1, 'HoatDong', '2026-01-01T08:00:00', '2026-12-03T20:15:00'), -- ID = 1
('mod_duyet',     'Mod@123',     N'Trần Kiểm Duyệt',  N'https://cdn.example.com/avt/admin2.png', 1, 'HoatDong', '2026-01-05T09:00:00', '2026-12-03T18:30:00'), -- ID = 2
('tacgia_saeki',  'Pass@123',    N'Saekisan VN',      N'https://cdn.example.com/avt/tg1.png',    2, 'HoatDong', '2026-02-10T10:00:00', '2026-12-02T21:00:00'), -- ID = 3
('tacgia_takata', 'Pass@123',    N'Takata Studio',    N'https://cdn.example.com/avt/tg2.png',    2, 'HoatDong', '2026-03-12T11:30:00', '2026-11-28T14:20:00'), -- ID = 4
('tacgia_bikhoa', 'Pass@123',    N'Kurogane Trans',   NULL,                                      2, 'BiKhoa',   '2026-04-01T08:00:00', '2026-09-15T10:00:00'), -- ID = 5 (Tác giả bị khóa)
('docgia_minh',   'User@123',    N'Lê Hoàng Minh',    N'https://cdn.example.com/avt/dg1.png',    3, 'HoatDong', '2026-05-20T15:00:00', '2026-12-03T22:00:00'), -- ID = 6
('docgia_moi',    'User@123',    N'Phạm Thảo Vy',     NULL,                                      3, 'HoatDong', '2026-12-03T12:00:00', NULL),                  -- ID = 7 (Chưa đăng nhập lần nào, không avatar)
('docgia_spam',   'User@123',    N'Tài Khoản Spam',   NULL,                                      3, 'BiKhoa',   '2026-06-11T09:45:00', '2026-11-22T14:00:00'); -- ID = 8 (Độc giả bị khóa)
GO

-- =============================================
-- 3. TacGia (Đủ HoatDong / TamNgung / BiKhoa; có MaNguoiDung và MaNguoiDung IS NULL; có/không GioiThieu & AnhDaiDien)
-- =============================================
INSERT INTO TacGia (MaNguoiDung, ButDanh, GioiThieu, AnhDaiDien, TrangThai, NgayTao) VALUES
(3,    N'Saekisan',         N'Tác giả chuyên dòng Rom-Com nhẹ nhàng, ngọt ngào.', N'https://cdn.example.com/author/saekisan.jpg', 'HoatDong', '2026-02-10T10:05:00'), -- ID = 1
(4,    N'Takata',           NULL,                                                 N'https://cdn.example.com/author/takata.jpg',   'TamNgung', '2026-03-12T11:35:00'), -- ID = 2 (GioiThieu NULL, TamNgung)
(5,    N'Kurogane',         N'Nhóm dịch tạm khóa do vi phạm quy định đăng tải.',  NULL,                                           'BiKhoa',   '2026-04-01T08:10:00'), -- ID = 3 (BiKhoa, AnhDaiDien NULL)
(NULL, N'Koushi Tachibana', N'Tác giả Light Novel nổi tiếng tại Nhật Bản.',       N'https://cdn.example.com/author/koushi.jpg',   'HoatDong', '2026-05-01T09:00:00'), -- ID = 4 (Chưa có tài khoản người dùng)
(NULL, N'Fumiaki Maruto',   N'Tác giả nhiều tác phẩm học đường kinh điển.',       NULL,                                           'TamNgung', '2026-05-02T09:00:00'); -- ID = 5 (Chưa có tài khoản người dùng, TamNgung)
GO

-- =============================================
-- 4. TheLoai (Kèm trường hợp MoTa NULL)
-- =============================================
INSERT INTO TheLoai (TenTheLoai, MoTa) VALUES
(N'Romance',       N'Tình cảm lãng mạn'),                         -- ID = 1
(N'Comedy',        N'Hài hước, giải trí'),                        -- ID = 2
(N'Slice of Life', N'Đời thường nhẹ nhàng'),                      -- ID = 3
(N'School Life',   N'Bối cảnh học đường'),                        -- ID = 4
(N'Fantasy',       N'Giả tưởng, phép thuật'),                     -- ID = 5
(N'Isekai',        N'Chuyển sinh hoặc xuyên không sang dị giới'), -- ID = 6
(N'Action',        N'Hành động, chiến đấu'),                      -- ID = 7
(N'Drama',         NULL);                                         -- ID = 8 (MoTa NULL)
GO

-- =============================================
-- 5. Truyen (Danh sách Light Novel - Đủ TrangThaiPhatHanh, TrangThaiDuyet, LenTop 0/1, LuotDoc = 0/>0, MoTa/AnhBia NULL)
-- =============================================
INSERT INTO Truyen (MaTacGia, TenTruyen, MoTa, AnhBia, TrangThaiPhatHanh, TrangThaiDuyet, LenTop, LuotDoc, NgayTao, CapNhatGanNhat) VALUES
-- ID = 1: DangTienHanh + DaDuyet + LenTop = 1
(1, N'Thiên Sứ Nhà Bên',
 N'Amane Fujimiya tình cờ cho Mahiru Shiina - cô bạn hàng xóm hoàn hảo được mệnh danh là Thiên Sứ - mượn chiếc ô trong ngày mưa, mở đầu cho những bữa cơm ấm áp mỗi ngày.',
 N'https://cdn.example.com/cover/thien-su-nha-ben.jpg',
 'DangTienHanh', 'DaDuyet', 1, 154200, '2026-02-15T08:00:00', '2026-12-01T20:00:00'),

-- ID = 2: DangTienHanh + DaDuyet + LenTop = 1
(2, N'Làm Bạn Với Cô Nàng Dễ Thương Nhì Lớp',
 N'Maehara Maki kết bạn với Umi Asanagi, cô gái dễ thương nhì lớp luôn giữ khoảng cách ngoài mặt nhưng lại cực kỳ hợp cạ mỗi chiều thứ Sáu.',
 N'https://cdn.example.com/cover/co-nang-de-thuong-nhi-lop.jpg',
 'DangTienHanh', 'DaDuyet', 1, 89500, '2026-03-20T10:00:00', '2026-11-25T19:00:00'),

-- ID = 3: HoanThanh + DaDuyet + LenTop = 0 (Tác giả chưa có tài khoản)
(4, N'Date A Live',
 N'Shido Itsuka phải hẹn hò và khiến các Tinh Linh phải lòng mình để phong ấn sức mạnh của họ, ngăn chặn những trận không chấn hủy diệt thế giới.',
 N'https://cdn.example.com/cover/date-a-live.jpg',
 'HoanThanh', 'DaDuyet', 0, 210000, '2026-05-05T09:00:00', '2026-10-10T12:00:00'),

-- ID = 4: HoanThanh + DaDuyet + LenTop = 0
(5, N'Saekano - Cách Nuôi Dạy Một Nữ Chính Nhàm Chán',
 N'Tomoya Aki quyết tâm lập nhóm làm game galge với nữ chính lấy cảm hứng từ Megumi Kato, cô bạn cùng lớp mờ nhạt nhưng đầy bất ngờ.',
 N'https://cdn.example.com/cover/saekano.jpg',
 'HoanThanh', 'DaDuyet', 0, 67300, '2026-05-10T14:00:00', '2026-09-20T16:00:00'),

-- ID = 5: TamNgung + DaDuyet + LenTop = 0
(4, N'Tinh Linh Huyễn Tưởng Ký',
 N'Cậu bé mồ côi Rio bỗng thức tỉnh ký ức của chàng sinh viên Nhật Bản Haruto Amakawa cùng nguồn ma lực đặc biệt giữa thế giới kiếm và phép thuật.',
 N'https://cdn.example.com/cover/tinh-linh-huyen-tuong-ky.jpg',
 'TamNgung', 'DaDuyet', 0, 42100, '2026-06-01T10:00:00', '2026-10-30T11:00:00'),

-- ID = 6: DangTienHanh + ChoDuyet + LuotDoc = 0 + AnhBia NULL
(1, N'Nàng Idol Đói Bụng Gặp Chàng Nội Trợ Đảm Đang',
 N'Câu chuyện ấm lòng xoay quanh chàng trai có tài nấu ăn thượng hạng và những bữa cơm tiếp thêm năng lượng cho nữ thần tượng bận rộn.',
 NULL,
 'DangTienHanh', 'ChoDuyet', 0, 0, '2026-12-02T18:00:00', '2026-12-02T18:00:00'),

-- ID = 7: DangTienHanh + YeuCauChinhSua + LuotDoc = 0 + MoTa NULL
(2, N'Ác Nữ Cấp Độ 99',
 NULL,
 N'https://cdn.example.com/cover/ac-nu-lv99.jpg',
 'DangTienHanh', 'YeuCauChinhSua', 0, 0, '2026-11-28T09:00:00', '2026-11-29T10:00:00'),

-- ID = 8: TamNgung + TuChoi + LuotDoc = 0 (Truyện bị từ chối, không có chương & không gắn thể loại)
(3, N'Lãnh Chúa Nhàn Nhã Và Công Cuộc Phòng Thủ Lãnh Địa',
 N'Chàng quý tộc bị đày ra vùng biên ải dùng ma pháp sản xuất để biến ngôi làng nghèo thành pháo đài bất khả xâm phạm.',
 NULL,
 'TamNgung', 'TuChoi', 0, 0, '2026-09-10T10:00:00', '2026-09-12T15:00:00');
GO

-- =============================================
-- 6. Truyen_TheLoai (Mỗi truyện có nhiều thể loại; Truyện 8 không gắn thể loại)
-- =============================================
INSERT INTO Truyen_TheLoai (MaTruyen, MaTheLoai) VALUES
(1, 1), (1, 3), (1, 4),         -- Thiên Sứ Nhà Bên: Romance, Slice of Life, School Life
(2, 1), (2, 2), (2, 4),         -- Làm Bạn Với Cô Nàng Dễ Thương Nhì Lớp: Romance, Comedy, School Life
(3, 1), (3, 5), (3, 7),         -- Date A Live: Romance, Fantasy, Action
(4, 1), (4, 2), (4, 4), (4, 8), -- Saekano: Romance, Comedy, School Life, Drama
(5, 5), (5, 6), (5, 7),         -- Tinh Linh Huyễn Tưởng Ký: Fantasy, Isekai, Action
(6, 1), (6, 2), (6, 3),         -- Nàng Idol Đói Bụng...: Romance, Comedy, Slice of Life
(7, 2), (7, 5), (7, 6);         -- Ác Nữ Cấp Độ 99: Comedy, Fantasy, Isekai
GO

-- =============================================
-- 7. Chuong (Đủ DaXuatBan / BanNhap / An; có TieuDe NULL; LuotDoc = 0 và > 0; Truyện 8 có 0 chương)
-- =============================================
INSERT INTO Chuong (MaTruyen, SoChuong, TieuDe, NoiDung, TrangThaiXuatBan, LuotDoc, NgayTao, NgayCapNhat) VALUES
-- Truyện 1 (ID 1..4)
(1, 1, N'Cuộc gặp gỡ với thiên sứ',        N'Cơn mưa rào đầu thu bất chợt đổ xuống khiến Amane bắt gặp Mahiru ngồi một mình trên xích đu công viên...', 'DaXuatBan', 52000, '2026-02-15T09:00:00', '2026-02-15T09:00:00'), -- MaChuong = 1
(1, 2, NULL,                                N'Sáng hôm sau, tiếng chuông cửa vang lên cùng túi cháo nóng được đặt ngay ngắn trước thềm...',                 'DaXuatBan', 48500, '2026-02-18T19:00:00', '2026-02-19T08:00:00'), -- MaChuong = 2 (TieuDe NULL)
(1, 3, N'Bữa tối dưới mưa',                N'[Bản nháp đang biên tập lại câu chữ phần hội thoại trong bếp...]',                                         'BanNhap',   0,     '2026-12-01T20:00:00', '2026-12-01T20:00:00'), -- MaChuong = 3 (BanNhap)
(1, 4, N'Ngoại truyện đặc biệt (Tạm ẩn)',  N'Nội dung ngoại truyện tạm ẩn để chỉnh sửa định dạng văn bản.',                                                'An',        1200,  '2026-03-01T10:00:00', '2026-11-30T11:00:00'), -- MaChuong = 4 (An)

-- Truyện 2 (ID 5..6)
(2, 1, N'Người bạn bí mật sau giờ học',    N'Quán băng đĩa quen thuộc là nơi duy nhất Maki không phải giữ vẻ ngoài lặng lẽ ở trường...',                   'DaXuatBan', 45000, '2026-03-21T10:00:00', '2026-03-21T10:00:00'), -- MaChuong = 5
(2, 2, N'Buổi xem phim cuối tuần',         N'Umi mang theo túi bỏng ngô lớn và tranh luận sôi nổi về bộ phim cũ mà cả hai cùng thích...',                 'DaXuatBan', 44500, '2026-03-28T10:00:00', '2026-03-28T10:00:00'), -- MaChuong = 6

-- Truyện 3 (ID 7..8)
(3, 1, N'Ngày 10 tháng 4',                 N'Tiếng còi báo động không chấn vang khắp thành phố Tenguu ngay ngày đầu khai giảng...',                          'DaXuatBan', 110000,'2026-05-06T09:00:00', '2026-05-06T09:00:00'), -- MaChuong = 7
(3, 2, N'Cuộc hẹn đầu tiên với Tohka',     N'Giữa con phố đông đúc, Tohka trầm trồ trước hương thơm của quầy bánh mì đậu đỏ...',                           'DaXuatBan', 100000,'2026-05-08T09:00:00', '2026-05-08T09:00:00'), -- MaChuong = 8

-- Truyện 4 (ID 9)
(4, 1, N'Con dốc hoa anh đào định mệnh',   N'Chiếc mũ trắng bay theo làn gió xuân đã đánh thức ý tưởng về tựa game để đời của Tomoya...',                    'DaXuatBan', 67300, '2026-05-11T15:00:00', '2026-05-11T15:00:00'), -- MaChuong = 9

-- Truyện 5 (ID 10..11)
(5, 1, N'Ký ức kiếp trước thức tỉnh',      N'Trong cơn sốt cao nơi khu ổ chuột, ký ức của chàng trai Haruto bất ngờ ùa về trong tâm trí Rio...',             'DaXuatBan', 42100, '2026-06-02T10:00:00', '2026-06-02T10:00:00'), -- MaChuong = 10
(5, 2, N'Chương đang rà soát bản dịch',    N'Nội dung chương 2 tạm ẩn trong lúc tác giả tạm ngưng cập nhật.',                                              'An',        0,     '2026-06-10T10:00:00', '2026-10-30T11:00:00'), -- MaChuong = 11

-- Truyện 6 (ChoDuyet - ID 12)
(6, 1, N'Bữa cơm đêm khuya',               N'Bản thảo chương mở đầu đang chờ truyện được duyệt.',                                                            'BanNhap',   0,     '2026-12-02T18:10:00', '2026-12-02T18:10:00'), -- MaChuong = 12

-- Truyện 7 (YeuCauChinhSua - ID 13)
(7, 1, N'Chuyển sinh thành boss ẩn',       N'Mở mắt ra, tôi nhận thấy mình đang ở trong thân xác của Yumiella Dolkness...',                                'BanNhap',   0,     '2026-11-28T09:15:00', '2026-11-28T09:15:00'); -- MaChuong = 13
GO

-- =============================================
-- 8. KiemDuyetTruyen (Đủ DaDuyet / YeuCauChinhSua / TuChoi; có LiDo NULL; 1 truyện duyệt nhiều lần; Truyện 6 chưa duyệt)
-- =============================================
INSERT INTO KiemDuyetTruyen (MaTruyen, MaAdmin, KetQua, LiDo, NgayDuyet) VALUES
(1, 1, 'DaDuyet',        NULL,                                                                '2026-02-15T08:30:00'), -- LiDo NULL
(2, 2, 'YeuCauChinhSua', N'Cần cập nhật ảnh bìa có độ phân giải cao hơn.',                    '2026-03-20T11:00:00'), -- Lần 1 của Truyện 2
(2, 1, 'DaDuyet',        N'Ảnh bìa và mô tả đã đạt yêu cầu.',                                 '2026-03-20T15:00:00'), -- Lần 2 của Truyện 2
(3, 1, 'DaDuyet',        NULL,                                                                '2026-05-05T10:00:00'),
(4, 2, 'DaDuyet',        NULL,                                                                '2026-05-10T15:00:00'),
(5, 1, 'DaDuyet',        NULL,                                                                '2026-06-01T11:00:00'),
(7, 2, 'YeuCauChinhSua', N'Vui lòng bổ sung phần mô tả tóm tắt nội dung truyện.',             '2026-11-29T10:00:00'),
(8, 2, 'TuChoi',         N'Nội dung không đúng chuẩn biên tập và tài khoản tác giả vi phạm.', '2026-09-12T15:00:00');
GO

-- =============================================
-- 9. BinhLuan (Đủ HienThi / An / DaXoa; bình luận ở trang truyện MaChuong IS NULL và ở chương cụ thể)
-- =============================================
INSERT INTO BinhLuan (MaNguoiDung, MaTruyen, MaChuong, NoiDung, TrangThai, NgayTao) VALUES
(6, 1, NULL, N'Bộ Light Novel này ngọt sâu răng luôn, đọc thư giãn cực kỳ!',           N'HienThi', '2026-02-20T20:00:00'), -- ID = 1 (Bình luận truyện)
(6, 1, 1,    N'Cảnh cho mượn ô mở đầu kinh điển thật sự.',                             N'HienThi', '2026-02-20T20:15:00'), -- ID = 2 (Bình luận chương)
(3, 1, 1,    N'Cảm ơn cậu đã ủng hộ bản dịch nhé!',                                    N'HienThi', '2026-02-20T21:00:00'), -- ID = 3 (Tác giả bình luận)
(8, 2, 5,    N'[Nội dung tiết lộ trước tình tiết tập cuối và spam liên kết quảng cáo]', N'An',      '2026-11-20T16:00:00'), -- ID = 4 (Bị ẩn)
(8, 3, NULL, N'Bình luận spam đã bị xóa khỏi hệ thống.',                               N'DaXoa',   '2026-11-21T08:00:00'), -- ID = 5 (Đã xóa)
(6, 3, 7,    N'Đọc lại Date A Live vẫn thấy cuốn như hồi mới ra mắt.',                 N'HienThi', '2026-11-25T22:10:00'); -- ID = 6
GO

-- =============================================
-- 10. ViPham (Đủ 4 LoaiDoiTuong: Truyen / Chuong / NguoiDung / BinhLuan; đủ 4 TrangThai: ChoXuLy / DangXuLy / DaXuLy / TuChoi)
-- =============================================
INSERT INTO ViPham (MaNguoiBaoCao, LoaiDoiTuong, MaTruyen, MaChuong, MaTaiKhoanBiBaoCao, MaBinhLuan, LiDo, TrangThai, MaAdminXuLy, GhiChuXuLy, NgayBaoCao, NgayXuLy) VALUES
-- Báo cáo Truyện + ChoXuLy (chưa có Admin xử lý)
(6, 'Truyen',    5,    NULL, NULL, NULL, N'Truyện đã tạm ngưng lâu nhưng chưa cập nhật ghi chú ở mô tả.',   'ChoXuLy',  NULL, NULL,                                              '2026-12-03T10:00:00', NULL),
-- Báo cáo Chương + DangXuLy (đã có Admin nhận, chưa có NgayXuLy)
(6, 'Chuong',    NULL, 4,    NULL, NULL, N'Chương ngoại truyện bị lỗi hiển thị ký tự đặc biệt.',            'DangXuLy', 1,    N'Đang kiểm tra lại dữ liệu gốc của chương.',      '2026-12-02T14:00:00', NULL),
-- Báo cáo Bình luận + DaXuLy
(3, 'BinhLuan',  NULL, NULL, NULL, 4,    N'Bình luận chứa liên kết rác và spoil tình tiết truyện.',         'DaXuLy',   2,    N'Đã chuyển trạng thái bình luận sang Ẩn.',        '2026-11-20T16:30:00', '2026-11-21T10:30:00'),
-- Báo cáo Người dùng + DaXuLy
(4, 'NguoiDung', NULL, NULL, 8,    NULL, N'Tài khoản này liên tục đăng bình luận rác ở nhiều bộ truyện.',   'DaXuLy',   1,    N'Đã khóa tài khoản vi phạm theo quy định.',       '2026-11-21T09:00:00', '2026-11-22T15:00:00'),
-- Báo cáo Truyện + TuChoi
(8, 'Truyen',    1,    NULL, NULL, NULL, N'Báo cáo sai nội dung để phá hoại.',                              'TuChoi',   2,    N'Báo cáo không có căn cứ, truyện hoàn toàn hợp lệ.', '2026-11-22T13:00:00', '2026-11-23T09:00:00');
GO

-- =============================================
-- 11. Banner (Đủ TrangThai 1/0, nhiều ViTriHienThi, ThuTuHienThi = 0/>0, đủ các tổ hợp NgayBatDau & NgayKetThuc NULL/NOT NULL)
-- =============================================
INSERT INTO Banner (TieuDe, HinhAnh, ViTriHienThi, ThuTuHienThi, NgayBatDau, NgayKetThuc, TrangThai, MaAdminTao, NgayTao) VALUES
(N'Top Light Novel Rom-Com Tháng 12',   'https://cdn.example.com/banner/top-romcom-t12.jpg',  'TrangChu', 1, '2026-12-01T00:00:00', '2026-12-31T23:59:59', 1, 1, '2026-11-28T10:00:00'), -- Có đủ ngày bắt đầu & kết thúc
(N'Chào mừng đến với DGTT Light Novel', 'https://cdn.example.com/banner/welcome-dgtt.jpg',    'TrangChu', 2, NULL,                  NULL,                  1, 1, '2026-01-01T09:00:00'), -- Hiển thị vĩnh viễn (cả 2 NULL)
(N'Tuyển chọn bộ đã hoàn thành',        'https://cdn.example.com/banner/completed-ln.jpg',    'Sidebar',  0, '2026-11-15T00:00:00', NULL,                  1, 2, '2026-11-14T16:00:00'), -- ThuTu = 0, NgayKetThuc NULL
(N'Sự kiện đọc truyện mùa thu 2026',    'https://cdn.example.com/banner/autumn-event.jpg',    'TrangChu', 3, '2026-09-01T00:00:00', '2026-10-01T23:59:59', 0, 2, '2026-08-25T10:00:00'); -- Đã ẩn (TrangThai = 0)
GO

-- =============================================
-- 12. ThongBao (Đủ 4 LoaiThongBao: HeThong / SuKien / BaoTri / Khac; HienThiTrangChu 0/1; NgayHetHan NULL/NOT NULL)
-- =============================================
INSERT INTO ThongBao (TieuDe, NoiDung, LoaiThongBao, HienThiTrangChu, MaAdminTao, NgayTao, NgayHetHan) VALUES
(N'Quy định đăng tải Light Novel mới nhất', N'Các tác giả và dịch giả vui lòng điền đầy đủ mô tả, ảnh bìa và gắn đúng thể loại trước khi gửi duyệt.', 'HeThong', 1, 1, '2026-10-01T08:00:00', NULL),                  -- Ghim, không hết hạn
(N'Sự kiện bình chọn Light Novel cuối năm', N'Tham gia đọc và bình luận để đưa bộ Light Novel yêu thích lên bảng xếp hạng tháng 12.',               'SuKien',  1, 1, '2026-11-25T09:00:00', '2026-12-31T23:59:59'), -- Ghim, có ngày hết hạn
(N'Lịch bảo trì nâng cấp máy chủ',          N'Hệ thống sẽ tạm bảo trì từ 02:00 đến 03:00 sáng ngày 05/12/2026 để tối ưu tốc độ tải chương.',        'BaoTri',  1, 2, '2026-12-01T10:00:00', '2026-12-05T04:00:00'), -- Bảo trì
(N'Cập nhật danh mục thể loại',             N'Đã bổ sung và chuẩn hóa mô tả cho các thể loại Romance, Isekai và Slice of Life.',                    'Khac',    0, 2, '2026-11-10T14:00:00', NULL);                  -- Không ghim trang chủ
GO

-- =============================================
-- 13. LichSuDoc (Có người dùng đăng nhập và khách vãng lai MaNguoiDung IS NULL)
-- =============================================
INSERT INTO LichSuDoc (MaNguoiDung, MaTruyen, MaChuong, ThoiGianDoc) VALUES
(6,    1, 1, '2026-12-01T21:00:00'), -- Độc giả đọc Thiên Sứ Nhà Bên - Chương 1
(6,    1, 2, '2026-12-01T21:25:00'), -- Độc giả đọc tiếp Chương 2
(6,    2, 5, '2026-12-02T22:10:00'), -- Độc giả đọc Làm Bạn Với Cô Nàng Dễ Thương Nhì Lớp - Chương 1
(3,    3, 7, '2026-12-02T23:00:00'), -- Tác giả đọc Date A Live - Chương 1
(NULL, 1, 1, '2026-12-03T15:30:00'), -- Khách vãng lai (chưa đăng nhập)
(NULL, 4, 9, '2026-12-03T19:45:00'); -- Khách vãng lai đọc Saekano - Chương 1
GO

-- =============================================
-- 14. CauHinh (Đủ 5 NhomCauHinh: Chung / Web / Giới Hạn / Quy Định / Trạng Thái; có ThietLap, MoTa, MaAdminCapNhat NULL)
-- =============================================
INSERT INTO CauHinh (TenCauHinh, ThietLap, NhomCauHinh, MoTa, MaAdminCapNhat, NgayCapNhat) VALUES
(N'TenWebsite',              N'DGTT Light Novel',                                                 N'Chung',      N'Tên hiển thị chính thức của website',              1,    '2026-01-01T08:30:00'),
(N'SoTruyenMoiTrang',        N'20',                                                               N'Web',        N'Số lượng truyện hiển thị trên mỗi trang danh sách', 1,    '2026-02-01T09:00:00'),
(N'SoKyTuBinhLuanToiDa',     N'2000',                                                             N'Giới Hạn',   N'Giới hạn độ dài tối đa của mỗi bình luận',         2,    '2026-03-01T10:00:00'),
(N'NoiQuyDangTruyen',        N'Không đăng nội dung vi phạm pháp luật hoặc spam chương trống.',    N'Quy Định',   N'Nội quy hiển thị tại trang đăng truyện mới',       2,    '2026-04-01T11:00:00'),
(N'CheDoBaoTri',             N'0',                                                                N'Trạng Thái', NULL,                                                NULL, '2026-01-01T08:00:00'), -- MoTa & MaAdminCapNhat NULL
(N'ThongBaoBaoTriTuyChinh',  NULL,                                                                N'Trạng Thái', N'Nội dung hiển thị khi bật chế độ bảo trì',         1,    '2026-12-01T10:05:00'); -- ThietLap NULL
GO