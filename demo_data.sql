USE DGTT_Data;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =============================================
-- Làm sạch & reset IDENTITY để dữ liệu mẫu Light Novel đồng bộ khóa ngoại
-- =============================================
DELETE FROM LichSuDoc;
DELETE FROM ViPham;
DELETE FROM BinhLuan;
DELETE FROM KiemDuyetTruyen;
DELETE FROM Chuong;
DELETE FROM Tap;
DELETE FROM Truyen_TheLoai;
DELETE FROM Truyen;
DELETE FROM TheLoai;
DELETE FROM TacGia;
DELETE FROM Banner;
DELETE FROM ThongBao;
DELETE FROM CauHinh;
DELETE FROM NguoiDung;
DELETE FROM VaiTro;
GO

DECLARE @tbl NVARCHAR(128);
DECLARE curReseed CURSOR FAST_FORWARD FOR
    SELECT t.name
    FROM sys.tables t
    JOIN sys.identity_columns ic ON t.object_id = ic.object_id
    WHERE ic.last_value IS NOT NULL;
OPEN curReseed;
FETCH NEXT FROM curReseed INTO @tbl;
WHILE @@FETCH_STATUS = 0
BEGIN
    EXEC(N'DBCC CHECKIDENT (''dbo.' + @tbl + N''', RESEED, 0);');
    FETCH NEXT FROM curReseed INTO @tbl;
END
CLOSE curReseed;
DEALLOCATE curReseed;
GO

-- =============================================
-- 1. VaiTro (ID: 1 Admin, 2 TacGia, 3 DocGia)
-- =============================================
INSERT INTO VaiTro (TenVaiTro, MoTa) VALUES
(N'Admin',  N'Quản trị viên tổng biên tập Light Novel, kiểm duyệt và xử lý vi phạm'), -- 1
(N'TacGia', N'Tác giả hoặc dịch giả đăng tải Light Novel và tập/chương'),             -- 2
(N'DocGia', N'Độc giả theo dõi, đọc truyện và bình luận Light Novel');               -- 3
GO

-- =============================================
-- 2. NguoiDung (Tài khoản Admin đăng nhập mẫu: admin_chinh / Admin@123, mod_duyet / Mod@123)
-- =============================================
INSERT INTO NguoiDung (TenDangNhap, MatKhau, TenNguoiDung, AnhDaiDien, MaVaiTro, TrangThai, NgayTao, LanDangNhapCuoi) VALUES
('admin_chinh',   'Admin@123', N'Nguyễn Quản Trị (Tổng Biên Tập)', N'https://cdn.dgtt-ln.vn/avt/admin_chinh.jpg', 1, 'HoatDong', '2026-01-10T08:00:00', '2026-12-09T08:30:00'), -- 1
('mod_duyet',     'Mod@123',   N'Trần Kiểm Duyệt',                 N'https://cdn.dgtt-ln.vn/avt/mod_duyet.jpg',   1, 'HoatDong', '2026-02-01T09:00:00', '2026-12-08T21:15:00'), -- 2
('mod_tamkhoa',   'Mod@123',   N'Lê Quản Trị (Tạm Khóa)',          NULL,                                          1, 'BiKhoa',   '2026-03-01T09:00:00', '2026-10-12T11:00:00'), -- 3
('tg_saekisan',   'LnPass@12', N'Saekisan VN Studio',              N'https://cdn.dgtt-ln.vn/avt/saekisan.jpg',    2, 'HoatDong', '2026-04-05T10:00:00', '2026-12-08T19:45:00'), -- 4
('tg_takata',     'LnPass@12', N'Takata Light Novel',              N'https://cdn.dgtt-ln.vn/avt/takata.jpg',      2, 'HoatDong', '2026-05-12T11:30:00', '2026-12-06T16:20:00'), -- 5
('tg_koushi',     'LnPass@12', N'Tachibana Translation',           N'https://cdn.dgtt-ln.vn/avt/koushi.jpg',      2, 'HoatDong', '2026-06-01T09:00:00', '2026-12-07T20:10:00'), -- 6
('tg_kurogane',   'LnPass@12', N'Kurogane Trans (Vi Phạm)',        NULL,                                          2, 'BiKhoa',   '2026-06-20T08:00:00', '2026-11-10T10:00:00'), -- 7
('tg_akatsuki',   'LnPass@12', N'Akatsuki Bunko (Chưa gắn HS)',    N'https://cdn.dgtt-ln.vn/avt/akatsuki.jpg',    2, 'HoatDong', '2026-12-02T14:00:00', '2026-12-08T10:00:00'), -- 8
('docgia_akira',  'Reader@12', N'Hoàng Minh Akira',                N'https://cdn.dgtt-ln.vn/avt/akira.jpg',       3, 'HoatDong', '2026-12-09T07:45:00', '2026-12-09T08:40:00'), -- 9
('docgia_rin',    'Reader@12', N'Phạm Thảo Rin',                   NULL,                                          3, 'HoatDong', '2026-11-28T15:00:00', '2026-12-08T22:05:00'), -- 10
('docgia_spam',   'Reader@12', N'Tài Khoản Spam Spoiler',          NULL,                                          3, 'BiKhoa',   '2026-09-11T09:45:00', '2026-11-29T14:00:00'); -- 11
GO

-- =============================================
-- 3. TacGia (Hồ sơ tác giả Light Novel - có liên kết & độc lập NULL)
-- =============================================
INSERT INTO TacGia (MaNguoiDung, ButDanh, GioiThieu, AnhDaiDien, TrangThai, NgayTao) VALUES
(4,    N'Saekisan',           N'Tác giả nổi tiếng với dòng Light Novel Rom-Com học đường ấm áp.',         N'https://cdn.dgtt-ln.vn/author/saekisan.jpg',   'HoatDong', '2026-04-05T10:10:00'), -- 1
(5,    N'Takata',             N'Chuyên sáng tác truyện đời thường nhẹ nhàng và tâm lý tuổi trẻ.',          N'https://cdn.dgtt-ln.vn/author/takata.jpg',     'HoatDong', '2026-05-12T11:35:00'), -- 2
(6,    N'Koushi Tachibana',   N'Tác giả series Tinh Linh Date A Live cùng nhiều ấn phẩm Fantasia Bunko.', N'https://cdn.dgtt-ln.vn/author/tachibana.jpg',  'HoatDong', '2026-06-01T09:05:00'), -- 3
(7,    N'Kurogane',           N'Nhóm biên tập tạm khóa do đăng tải bản dịch máy sai quy định.',           NULL,                                            'BiKhoa',   '2026-06-20T08:10:00'), -- 4
(NULL, N'Rifujin na Magonote',N'Tác giả bộ Isekai kinh điển Mushoku Tensei - Thất Nghiệp Chuyển Sinh.',  N'https://cdn.dgtt-ln.vn/author/rifujin.jpg',    'HoatDong', '2026-07-01T09:00:00'), -- 5
(NULL, N'Asato Asato',        N'Tác giả đoạt giải Dengeki Novel Prize với kiệt tác 86 - Eighty Six.',      N'https://cdn.dgtt-ln.vn/author/asato.jpg',      'HoatDong', '2026-07-15T09:00:00'), -- 6
(NULL, N'Fumiaki Maruto',     N'Biên kịch và tác giả dòng Light Novel Drama - School Life sâu sắc.',     NULL,                                            'TamNgung', '2026-08-01T09:00:00'); -- 7
GO

-- =============================================
-- 4. TheLoai (10 thể loại đặc trưng Light Novel)
-- =============================================
INSERT INTO TheLoai (TenTheLoai, MoTa) VALUES
(N'Romance',              N'Light Novel tình cảm lãng mạn, khai thác cảm xúc tinh tế giữa các nhân vật'), -- 1
(N'Comedy',               N'Hài hước duyên dáng, tình huống đời thường nhẹ nhàng'),                       -- 2
(N'Slice of Life',        N'Nhịp sống thường nhật ấm áp, chữa lành tâm hồn'),                            -- 3
(N'School Life',          N'Bối cảnh học viện, câu lạc bộ và ký ức thanh xuân'),                          -- 4
(N'Fantasy',              N'Thế giới kiếm và ma pháp với hệ thống thế giới quan đồ sộ'),                 -- 5
(N'Isekai',               N'Chuyển sinh hoặc triệu hồi sang dị giới kỳ ảo'),                              -- 6
(N'Action',               N'Những trận chiến kịch tính, ma thuật và vũ khí huyền thoại'),                -- 7
(N'Drama',                N'Kịch tính nội tâm, biến cố trưởng thành và lựa chọn sinh tử'),               -- 8
(N'Mecha & Sci-Fi',       N'Khoa học viễn tưởng, chiến cơ tự hành và chiến trường tương lai'),           -- 9
(N'Mystery & Psychological', N'Trinh thám học đường, đấu trí và chiều sâu tâm lý nhân vật');              -- 10
GO

-- =============================================
-- 5. Truyen (10 đầu Light Novel đủ trạng thái phát hành / duyệt / LenTop)
-- =============================================
INSERT INTO Truyen (MaTacGia, TenTruyen, MoTa, AnhBia, TrangThaiPhatHanh, TrangThaiDuyet, LenTop, LuotDoc, NgayTao, CapNhatGanNhat) VALUES
(1, N'Thiên Sứ Nhà Bên (Otonari no Tenshi-sama)',
 N'Trong một ngày mưa tầm tã, Fujimiya Amane cho cô bạn hàng xóm hoàn mỹ Mahiru Shiina mượn chiếc ô. Từ những bữa cơm tối giản dị, khoảng cách giữa hai tâm hồn cô đơn dần tan chảy.',
 N'https://cdn.dgtt-ln.vn/cover/thien-su-nha-ben.jpg', 'DangTienHanh', 'DaDuyet', 1, 185400, '2026-04-10T08:00:00', '2026-12-08T20:00:00'), -- 1

(2, N'Làm Bạn Với Cô Nàng Dễ Thương Nhì Lớp',
 N'Maehara Maki sống khép kín ở lớp nhưng lại trở thành người bạn bí mật mỗi chiều thứ Sáu của Asanagi Umi — cô nữ sinh đứng thứ hai về độ nổi tiếng trong trường.',
 N'https://cdn.dgtt-ln.vn/cover/co-nang-nhi-lop.jpg', 'DangTienHanh', 'DaDuyet', 1, 112300, '2026-05-20T10:00:00', '2026-12-05T19:00:00'), -- 2

(3, N'Date A Live - Hẹn Hò Với Tinh Linh',
 N'Để chấm dứt thảm họa không chấn đang đe dọa nhân loại, Itsuka Shido phải thực hiện nhiệm vụ bất khả thi: hẹn hò với các Tinh Linh và khiến họ phải lòng mình.',
 N'https://cdn.dgtt-ln.vn/cover/date-a-live.jpg', 'HoanThanh', 'DaDuyet', 1, 264000, '2026-06-05T09:00:00', '2026-11-30T12:00:00'), -- 3

(5, N'Mushoku Tensei - Thất Nghiệp Chuyển Sinh',
 N'Được tái sinh thành Rudeus Greyrat ở thế giới kiếm và phép thuật khi vẫn giữ nguyên ký ức kiếp trước, cậu thề sẽ sống một cuộc đời không còn hối tiếc.',
 N'https://cdn.dgtt-ln.vn/cover/mushoku-tensei.jpg', 'HoanThanh', 'DaDuyet', 1, 320500, '2026-07-05T09:00:00', '2026-12-07T18:00:00'), -- 4

(6, N'86 - Eighty Six: Khúc Ca Chiến Trường Không Người Lái',
 N'Cộng hòa San Magnolia tuyên bố chiến tranh không thương vong nhờ Drone tự hành, nhưng thực chất tại Khu vực 86 vẫn có những thiếu niên chiến đấu bằng sinh mạng thật.',
 N'https://cdn.dgtt-ln.vn/cover/eighty-six.jpg', 'DangTienHanh', 'DaDuyet', 0, 148200, '2026-07-20T14:00:00', '2026-12-06T21:00:00'), -- 5

(7, N'Saekano - Cách Nuôi Dạy Một Nữ Chính Nhàm Chán',
 N'Aki Tomoya quyết định lập vòng tròn doujin thực hiện tựa visual novel để đời với cảm hứng từ Kato Megumi — cô bạn cùng lớp thoạt nhìn mờ nhạt nhất.',
 N'https://cdn.dgtt-ln.vn/cover/saekano.jpg', 'TamNgung', 'DaDuyet', 0, 69400, '2026-08-05T14:00:00', '2026-11-20T16:00:00'), -- 6

(1, N'Nàng Idol Đói Bụng Gặp Chàng Nội Trợ Đảm Đang',
 N'Đằng sau ánh hào quang sân khấu, nữ thần tượng hàng đầu lại tìm đến căn bếp nhỏ mỗi đêm để thưởng thức cơm cà ri nóng hổi và lắng nghe câu chuyện bình dị.',
 NULL, 'DangTienHanh', 'ChoDuyet', 0, 0, '2026-12-08T18:00:00', '2026-12-08T18:00:00'), -- 7 (ChoDuyet)

(3, N'Biên Niên Sử Thư Viện Phép Thuật Dưới Ánh Trăng',
 N'Cô thủ thư giữ chìa khóa hàng nghìn quyển ma đạo thư cổ đại bước vào hành trình truy tìm trang sách thất lạc làm lung lay cán cân bốn vương quốc.',
 N'https://cdn.dgtt-ln.vn/cover/thu-vien-phep-thuat.jpg', 'DangTienHanh', 'ChoDuyet', 0, 0, '2026-12-09T07:30:00', '2026-12-09T07:30:00'), -- 8 (ChoDuyet)

(2, N'Ác Nữ Cấp Độ 99 - Tôi Là Trùm Cuối Nhưng Không Phải Ma Vương',
 N'Sau khi chuyển sinh vào game Otome, Eumiella âm thầm cày cấp ở hầm ngục tới mức đạt Level 99 ngay ngày nhập học học viện hoàng gia.',
 N'https://cdn.dgtt-ln.vn/cover/ac-nu-lv99.jpg', 'DangTienHanh', 'YeuCauChinhSua', 0, 0, '2026-12-01T09:00:00', '2026-12-03T10:00:00'), -- 9 (YeuCauChinhSua)

(4, N'Hệ Thống Triệu Hồi Vô Hạn (Bản Nháp Vi Phạm)',
 N'Bản thảo dịch tự động chưa qua biên tập, nội dung không đạt tiêu chuẩn đăng tải.',
 NULL, 'TamNgung', 'TuChoi', 0, 0, '2026-11-10T10:00:00', '2026-11-12T15:00:00'); -- 10 (TuChoi)
GO

-- =============================================
-- 6. Truyen_TheLoai
-- =============================================
INSERT INTO Truyen_TheLoai (MaTruyen, MaTheLoai) VALUES
(1, 1), (1, 3), (1, 4),
(2, 1), (2, 2), (2, 4),
(3, 1), (3, 5), (3, 7),
(4, 5), (4, 6), (4, 7), (4, 8),
(5, 7), (5, 8), (5, 9),
(6, 1), (6, 2), (6, 4), (6, 8),
(7, 1), (7, 2), (7, 3),
(8, 5), (8, 10),
(9, 2), (9, 5), (9, 6);
GO

-- =============================================
-- 7. Tap (Tập Light Novel cho các đầu truyện)
-- =============================================
INSERT INTO Tap (MaTruyen, SoTap, TieuDe, AnhBia, MoTa, TrangThaiXuatBan, NgayTao, NgayCapNhat) VALUES
(1, 1, N'Tập 1: Khởi Đầu Dưới Cơn Mưa Thu',      N'https://cdn.dgtt-ln.vn/vol/tenshi-v1.jpg',   N'Gặp gỡ định mệnh giữa Amane và cô nàng thiên sứ hàng xóm.', 'DaXuatBan', '2026-04-10T08:30:00', '2026-04-10T08:30:00'), -- 1
(1, 2, N'Tập 2: Khoảng Cách Dần Thu Hẹp',         N'https://cdn.dgtt-ln.vn/vol/tenshi-v2.jpg',   N'Những ngày nghỉ đông ấm áp và sự quan tâm không lời.',     'DaXuatBan', '2026-06-01T08:30:00', '2026-06-01T08:30:00'), -- 2
(1, 3, N'Tập 3: Bản Thảo Đêm Giáng Sinh',         NULL,                                          N'Bản thảo tập mới đang biên tập lời thoại.',              'BanNhap',   '2026-12-08T19:00:00', '2026-12-08T19:00:00'), -- 3
(2, 1, N'Tập 1: Quán Băng Đĩa Chiều Thứ Sáu',     N'https://cdn.dgtt-ln.vn/vol/nhilop-v1.jpg',   N'Tình bạn bí mật bắt đầu từ sở thích phim cổ điển.',      'DaXuatBan', '2026-05-20T10:30:00', '2026-05-20T10:30:00'), -- 4
(3, 1, N'Tập 1: Tohka Dead End',                  N'https://cdn.dgtt-ln.vn/vol/dal-v1.jpg',      N'Cuộc chạm trán đầu tiên với Tinh Linh mang mật danh Princess.', 'DaXuatBan', '2026-06-05T09:30:00', '2026-06-05T09:30:00'), -- 5
(4, 1, N'Tập 1: Thời Niên Thiếu Dị Giới',         N'https://cdn.dgtt-ln.vn/vol/mt-v1.jpg',       N'Hành trình học ma thuật cùng sư phụ Roxy tại làng Buena.', 'DaXuatBan', '2026-07-05T09:30:00', '2026-07-05T09:30:00'), -- 6
(5, 1, N'Tập 1: Đội Chiến Đấu Spearhead',         N'https://cdn.dgtt-ln.vn/vol/86-v1.jpg',       N'Lena và Shin kết nối qua Para-RAID giữa chiến tuyến 86.',  'DaXuatBan', '2026-07-20T14:30:00', '2026-07-20T14:30:00'), -- 7
(6, 1, N'Tập Ngoại Truyện Tạm Ẩn',               NULL,                                          N'Đang rà soát bản quyền minh họa tập đặc biệt.',           'An',        '2026-08-10T10:00:00', '2026-11-20T16:00:00'); -- 8
GO

-- =============================================
-- 8. Chuong (Chương Light Novel gắn Tap & standalone MaTap NULL)
-- =============================================
INSERT INTO Chuong (MaTruyen, MaTap, SoChuong, TieuDe, NoiDung, TrangThaiXuatBan, LuotDoc, NgayTao, NgayCapNhat) VALUES
(1, 1,    1, N'Cuộc gặp gỡ với Thiên sứ dưới mưa',  N'Cơn mưa rào đầu thu đổ xuống công viên yên ắng. Amane dừng chân trước chiếc xích đu và lặng lẽ đưa chiếc ô cho cô bạn hàng xóm ướt đẫm...', 'DaXuatBan', 68200, '2026-04-10T09:00:00', '2026-04-10T09:00:00'), -- 1
(1, 1,    2, N'Chiếc ô và nồi cháo nóng hổi',       N'Sáng hôm sau, hương thơm dịu nhẹ từ bát cháo nóng khiến căn hộ bừa bộn của Amane như có thêm ánh nắng sớm mai...',                           'DaXuatBan', 61400, '2026-04-14T19:00:00', '2026-04-15T08:00:00'), -- 2
(1, 2,    3, N'Kỳ nghỉ đông cùng ánh đèn ấm áp',    N'Ngoài hiên tuyết rơi lất phất, bên trong phòng khách chỉ còn tiếng lật trang Light Novel và tách cacao nghi ngút khói...',                          'DaXuatBan', 55800, '2026-06-01T19:00:00', '2026-06-02T09:00:00'), -- 3
(1, 3,    4, N'Bữa tối đêm Giáng Sinh (Bản nháp)',  N'[Bản nháp Tập 3 đang hoàn thiện lời thoại giữa Amane và Mahiru trước cây thông nhỏ...]',                                                            'BanNhap',   0,     '2026-12-08T20:00:00', '2026-12-08T20:00:00'), -- 4
(1, NULL, 5, N'Ngoại truyện kỷ niệm 100.000 lượt đọc', N'Lời cảm ơn đặc biệt và mẩu chuyện ngắn hậu trường của tác giả Saekisan gửi tới độc giả.',                                                        'DaXuatBan', 18400, '2026-11-15T12:00:00', '2026-11-15T12:00:00'), -- 5

(2, 4,    1, N'Người bạn bí mật sau giờ học',       N'Ở góc quán băng đĩa nhỏ cạnh ga tàu, Umi khẽ gỡ chiếc cặp tóc và mỉm cười trước bộ phim cũ yêu thích của hai người...',                            'DaXuatBan', 58300, '2026-05-21T10:00:00', '2026-05-21T10:00:00'), -- 6
(2, 4,    2, N'Buổi xem phim chiều thứ Sáu',        N'Hai vé xem suất chiều lặng lẽ trở thành bí mật ngọt ngào nhất học kỳ mùa thu của Maki và Umi...',                                                    'DaXuatBan', 54000, '2026-05-28T10:00:00', '2026-05-28T10:00:00'), -- 7

(3, 5,    1, N'Ngày 10 tháng 4 định mệnh',          N'Còi báo động không chấn vang lên đúng lúc Shido bước ra cổng nhà. Giữa hố sâu tan hoang, cô gái giáp trụ ánh tím nhẹ nhàng hạ kiếm xuống...',       'DaXuatBan', 142000,'2026-06-06T09:00:00', '2026-06-06T09:00:00'), -- 8
(3, 5,    2, N'Cuộc hẹn đầu tiên cùng Tohka',       N'Mùi bánh mì đậu đỏ thơm lừng trên phố Tenguu khiến đôi mắt Tinh Linh sáng rực lên như trẻ nhỏ lần đầu khám phá thế giới...',                     'DaXuatBan', 122000,'2026-06-08T09:00:00', '2026-06-08T09:00:00'), -- 9

(4, 6,    1, N'Kẻ thất nghiệp mở mắt nơi dị giới',  N'Ánh nến lập lòe phản chiếu trang sách phép thuật trên tay Paul và Zenith, mở ra trang đời thứ hai đầy kỳ ngộ của cậu bé Rudeus...',               'DaXuatBan', 175000,'2026-07-06T09:00:00', '2026-07-06T09:00:00'), -- 10
(4, 6,    2, N'Bậc thầy thủy hệ và khu vườn nhỏ',   N'Cô pháp sư nhỏ bé Roxy bước qua cánh cổng gỗ, mang theo bầu trời bao la bên ngoài ngôi làng cho Rudeus...',                                       'DaXuatBan', 145500,'2026-07-12T09:00:00', '2026-07-12T09:00:00'), -- 11

(5, 7,    1, N'Thiếu tá Lena và tần số Para-RAID',  N'Đằng sau bức tường phòng thủ Grand Mur, giọng nói của Handler One vang lên qua thiết bị đồng bộ thần kinh hướng về chiến khu 86...',                'DaXuatBan', 82400, '2026-07-21T10:00:00', '2026-07-21T10:00:00'), -- 12
(5, 7,    2, N'Chiến cơ Juggernaut dưới ánh trăng', N'Giữa cánh đồng hoa anh túc đỏ thẫm, phi đội Spearhead tiến vào trận tập kích ban đêm không đường lùi...',                                          'DaXuatBan', 65800, '2026-07-28T10:00:00', '2026-07-28T10:00:00'), -- 13

(6, 8,    1, N'Con dốc hoa anh đào tháng Tư',       N'Chiếc mũ rộng vành trắng bay theo cơn gió xuân đã khơi nguồn ý tưởng cho tựa game học đường của nhóm Blessing Software...',                        'An',        69400, '2026-08-10T10:30:00', '2026-11-20T16:00:00'), -- 14 (An)
(7, NULL, 1, N'Bữa cơm cà ri sau giờ tổng duyệt',   N'[Chương mở đầu đang chờ Admin phê duyệt đầu truyện mới...]',                                                                                    'BanNhap',   0,     '2026-12-08T18:10:00', '2026-12-08T18:10:00'), -- 15
(9, NULL, 1, NULL,                                  N'Chuyển sinh thành nhân vật phản diện ẩn với chỉ số ma lực tối đa ngay trước ngày khai giảng học viện.',                                         'BanNhap',   0,     '2026-12-01T09:15:00', '2026-12-01T09:15:00'); -- 16 (TieuDe NULL)
GO

-- =============================================
-- 9. KiemDuyetTruyen
-- =============================================
INSERT INTO KiemDuyetTruyen (MaTruyen, MaAdmin, KetQua, LiDo, NgayDuyet) VALUES
(1, 1, 'DaDuyet',        NULL,                                                                '2026-04-10T08:30:00'),
(2, 2, 'YeuCauChinhSua', N'Cần nâng độ phân giải ảnh bìa tập 1 và mô tả chi tiết hơn.',       '2026-05-20T11:00:00'),
(2, 1, 'DaDuyet',        N'Ảnh bìa và phần giới thiệu cốt truyện đã đạt chuẩn.',              '2026-05-20T15:00:00'),
(3, 1, 'DaDuyet',        NULL,                                                                '2026-06-05T10:00:00'),
(4, 1, 'DaDuyet',        N'Đủ thông tin bản quyền tham khảo và chia tập rõ ràng.',           '2026-07-05T11:00:00'),
(5, 2, 'DaDuyet',        NULL,                                                                '2026-07-20T15:00:00'),
(6, 2, 'DaDuyet',        NULL,                                                                '2026-08-05T15:00:00'),
(9, 2, 'YeuCauChinhSua', N'Vui lòng bổ sung thẻ thể loại đầy đủ và rà soát tiêu đề chương 1.', '2026-12-03T10:00:00'),
(10, 2, 'TuChoi',        N'Bản thảo dịch máy sai ngữ pháp nghiêm trọng và tài khoản vi phạm.', '2026-11-12T15:00:00');
GO

-- =============================================
-- 10. BinhLuan (Đủ vị trí Trang truyện / Tập / Chương và trạng thái HienThi / An / DaXoa)
-- =============================================
INSERT INTO BinhLuan (MaNguoiDung, MaTruyen, MaTap, MaChuong, NoiDung, TrangThai, NgayTao) VALUES
(9,  1, NULL, NULL, N'Bộ Thiên Sứ Nhà Bên đúng chuẩn Light Novel chữa lành, đọc xong thấy nhẹ lòng hẳn!', N'HienThi', '2026-12-05T20:00:00'), -- 1 (Trang truyện)
(10, 1, 1,    NULL, N'Tập 1 dựng không khí mùa thu đỉnh quá, tranh minh họa bìa tập cũng rất tinh tế.',     N'HienThi', '2026-12-06T19:30:00'), -- 2 (Tập 1)
(9,  1, NULL, 1,    N'Cảnh Amane đưa chiếc ô ở công viên đọc bao nhiêu lần vẫn rung động.',                 N'HienThi', '2026-12-07T21:15:00'), -- 3 (Chương 1)
(11, 3, 5,    NULL, N'[SPAM] Nhấn vào đường dẫn lạ để đọc trước toàn bộ kết thúc tập cuối không che...', N'HienThi', '2026-12-08T10:00:00'), -- 4 (Bị báo cáo ChoXuLy)
(11, 4, NULL, 10,   N'[SPOILER] Bình luận tiết lộ tình tiết lớn phần cuối và từ ngữ công kích độc giả!',  N'HienThi', '2026-12-08T14:20:00'), -- 5 (Bị báo cáo DangXuLy)
(11, 2, 4,    6,    N'[Bình luận quảng cáo cá độ trá hình đã bị ẩn]',                                     N'An',      '2026-11-28T16:00:00'), -- 6 (Đã An)
(11, 3, NULL, NULL, N'[Bình luận rác đã bị xóa khỏi hệ thống]',                                          N'DaXoa',   '2026-11-25T08:00:00'), -- 7 (Đã DaXoa)
(4,  1, 1,    1,    N'Cảm ơn mọi người đã ủng hộ Tập 1, Tập 3 đang được hoàn thiện biên tập nhé!',       N'HienThi', '2026-12-08T22:00:00'); -- 8
GO

-- =============================================
-- 11. ViPham (Đủ cả 6 loại đối tượng: BinhLuan + NguoiDung + TacGia + Truyen + Tap + Chuong)
-- =============================================
INSERT INTO ViPham (MaNguoiBaoCao, LoaiDoiTuong, MaTruyen, MaTap, MaChuong, MaTaiKhoanBiBaoCao, MaTacGia, MaBinhLuan, LiDo, TrangThai, MaAdminXuLy, GhiChuXuLy, NgayBaoCao, NgayXuLy) VALUES
-- Báo cáo Bình luận (cho frmXuLyBinhLuanViPham)
(9,  'BinhLuan',  NULL, NULL, NULL, NULL, NULL, 4, N'Bình luận dưới Tập 1 Date A Live chứa liên kết spam lừa đảo.',       'ChoXuLy',  NULL, NULL,                                                '2026-12-08T11:00:00', NULL),
(10, 'BinhLuan',  NULL, NULL, NULL, NULL, NULL, 5, N'Bình luận tiết lộ tình tiết cuối Mushoku Tensei và xúc phạm người đọc.', 'DangXuLy', 1,    N'Admin đang rà soát lịch sử vi phạm của tài khoản.', '2026-12-08T15:00:00', NULL),
(4,  'BinhLuan',  NULL, NULL, NULL, NULL, NULL, 6, N'Quảng cáo trái phép dưới Chương 1 Làm Bạn Với Cô Nàng Nhì Lớp.',       'DaXuLy',   2,    N'Đã ẩn bình luận vi phạm theo quy định.',           '2026-11-28T16:30:00', '2026-11-29T09:00:00'),

-- Báo cáo 5 đối tượng còn lại (cho frmQuanLyBaoCaoViPham)
(9,  'NguoiDung', NULL, NULL, NULL, 10,   NULL, NULL, N'Nghi vấn tài khoản đăng bình luận gây tranh cãi quá khích.',           'ChoXuLy',  NULL, NULL,                                                '2026-12-09T08:10:00', NULL),
(10, 'TacGia',    NULL, NULL, NULL, NULL, 7,    NULL, N'Hồ sơ tác giả tạm ngưng quá lâu chưa cập nhật trạng thái hoàn tất.',  'ChoXuLy',  NULL, NULL,                                                '2026-12-08T09:30:00', NULL),
(9,  'Truyen',    6,    NULL, NULL, NULL, NULL, NULL, N'Truyện Saekano tạm ngưng cập nhật nhiều tháng cần gắn thông báo rõ.',   'DangXuLy', 2,    N'Đang liên hệ nhóm biên tập xác nhận lịch phát hành.', '2026-12-07T14:15:00', NULL),
(10, 'Tap',       NULL, 8,    NULL, NULL, NULL, NULL, N'Tập ngoại truyện chứa hình minh họa độ phân giải thấp bị vỡ ảnh.',    'DaXuLy',   1,    N'Đã chuyển trạng thái Tập ngoại truyện sang Ẩn.',   '2026-11-21T10:00:00', '2026-11-22T11:20:00'),
(9,  'Chuong',    NULL, NULL, 14,   NULL, NULL, NULL, N'Chương 1 bộ Saekano sai định dạng ngắt đoạn hội thoại Light Novel.',   'ChoXuLy',  NULL, NULL,                                                '2026-12-08T17:40:00', NULL),
(10, 'Truyen',    1,    NULL, NULL, NULL, NULL, NULL, N'Báo cáo nhầm lẫn nội dung truyện Thiên Sứ Nhà Bên.',                   'TuChoi',   1,    N'Truyện hoàn toàn phù hợp quy định Light Novel.',   '2026-11-26T13:00:00', '2026-11-27T08:45:00');
GO

-- =============================================
-- 12. Banner (Phong cách cổng Light Novel DGTT)
-- =============================================
INSERT INTO Banner (TieuDe, HinhAnh, ViTriHienThi, ThuTuHienThi, NgayBatDau, NgayKetThuc, TrangThai, MaAdminTao, NgayTao) VALUES
(N'Top Light Novel Rom-Com Học Đường Mùa Đông 2026', N'https://cdn.dgtt-ln.vn/banner/romcom-winter-2026.jpg', 'TrangChu',    1, '2026-12-01T00:00:00', '2026-12-31T23:59:59', 1, 1, '2026-12-01T08:00:00'),
(N'Kỷ Niệm Ra Mắt Tủ Sách Isekai & Fantasy Kinh Điển', N'https://cdn.dgtt-ln.vn/banner/isekai-classic.jpg',     'BannerChinh', 2, '2026-11-15T00:00:00', NULL,                  1, 1, '2026-11-15T09:00:00'),
(N'Bảng Xếp Hạng 86 & Date A Live Trọn Bộ',           N'https://cdn.dgtt-ln.vn/banner/mecha-spirit-rank.jpg',  'Sidebar',     0, NULL,                  NULL,                  1, 2, '2026-11-20T10:00:00'),
(N'Khám Phá Light Novel Đạt Giải Dengeki Bunko',       N'https://cdn.dgtt-ln.vn/banner/dengeki-award.jpg',      'ChanTrang',   3, '2026-10-01T00:00:00', '2026-11-30T23:59:59', 0, 2, '2026-10-01T08:00:00');
GO

-- =============================================
-- 13. ThongBao (Thông báo hệ thống Light Novel)
-- =============================================
INSERT INTO ThongBao (TieuDe, NoiDung, LoaiThongBao, HienThiTrangChu, MaAdminTao, NgayTao, NgayHetHan) VALUES
(N'Quy chuẩn biên tập & phân Tập Light Novel',
 N'Khi đăng tải Light Novel mới, tác giả vui lòng chia rõ từng Tập (Volume), ảnh bìa chuẩn tỷ lệ và gắn đầy đủ thể loại trước khi gửi kiểm duyệt.',
 'HeThong', 1, 1, '2026-11-01T08:00:00', NULL),
(N'Bình chọn Bảng Xếp Hạng Kono Light Novel ga Sugoi 2026',
 N'Độc giả có thể theo dõi và bình luận ủng hộ các tác phẩm Thiên Sứ Nhà Bên, 86 và Mushoku Tensei để tham gia bảng xếp hạng cuối năm.',
 'SuKien',  1, 1, '2026-12-01T09:00:00', '2026-12-31T23:59:59'),
(N'Bảo trì nâng cấp máy chủ lưu trữ ảnh bìa Tập truyện',
 N'Hệ thống dự kiến tối ưu kho ảnh minh họa Light Novel từ 02:00 đến 02:30 sáng Chủ nhật.',
 'BaoTri',  1, 2, '2026-12-05T10:00:00', '2026-12-20T04:00:00'),
(N'Bổ sung thể loại Mecha & Sci-Fi cùng Mystery & Psychological',
 N'Ban quản trị đã mở rộng danh mục thể loại giúp độc giả tìm kiếm Light Novel trinh thám và khoa học viễn tưởng thuận tiện hơn.',
 'Khac',    0, 2, '2026-11-18T14:00:00', NULL);
GO

-- =============================================
-- 14. LichSuDoc (Dữ liệu 30 ngày gần nhất tới 2026-12-09 cho Thống kê)
-- =============================================
INSERT INTO LichSuDoc (MaNguoiDung, MaTruyen, MaChuong, ThoiGianDoc) VALUES
(9,    1, 1,  '2026-12-09T08:05:00'),
(9,    1, 2,  '2026-12-09T08:25:00'),
(10,   1, 3,  '2026-12-08T21:10:00'),
(10,   2, 6,  '2026-12-07T20:15:00'),
(9,    3, 8,  '2026-12-06T22:30:00'),
(4,    4, 10, '2026-12-05T23:00:00'),
(10,   5, 12, '2026-12-04T19:45:00'),
(NULL, 1, 5,  '2026-12-09T08:40:00'),
(NULL, 4, 11, '2026-12-03T16:20:00'),
(NULL, 5, 13, '2026-12-02T15:10:00');
GO

-- =============================================
-- 15. CauHinh (Đủ 14 khóa của frmQuanLyCauHinh kèm GiaTriMacDinh lưu trực tiếp trong SQL)
-- =============================================
INSERT INTO CauHinh (TenCauHinh, ThietLap, GiaTriMacDinh, NhomCauHinh, MoTa, MaAdminCapNhat, NgayCapNhat) VALUES
(N'TenWebsite',                N'Thư Viện Light Novel Đọc Giả Toàn Trí',                                      N'Đọc Giả Toàn Trí Light Novel',                                            N'Web',        N'Tên hiển thị chính thức của cổng đọc Light Novel',              1, '2026-12-01T08:00:00'),
(N'MoTaWebsite',               N'Cổng đọc và sáng tác Light Novel tiếng Việt chia tập & minh họa sắc nét',   N'Nền tảng đọc truyện và sáng tác Light Novel trực tuyến',                  N'Web',        N'Slogan / mô tả ngắn hiển thị tại trang chủ',                    1, '2026-12-01T08:00:00'),
(N'EmailLienHe',               N'banbientap@docgiatoantri.vn',                                                N'hotro@docgiatoantri.vn',                                                  N'Chung',      N'Email tiếp nhận hỗ trợ tác giả, bản quyền và độc giả',          1, '2026-12-01T08:00:00'),
(N'SoTruyenMoiTrang',          N'24',                                                                         N'20',                                                                      N'Web',        N'Số lượng đầu Light Novel hiển thị trên mỗi trang thư viện',       1, '2026-12-01T08:00:00'),
(N'GioiHanChuongMoiNgay',      N'12',                                                                         N'10',                                                                      N'Giới Hạn',   N'Số chương tối đa một tác giả được đăng tải trong 1 ngày',       2, '2026-12-01T08:00:00'),
(N'DoDaiToiThieuChuong',       N'600',                                                                        N'500',                                                                     N'Giới Hạn',   N'Số ký tự tối thiểu cho mỗi chương Light Novel',                 2, '2026-12-01T08:00:00'),
(N'KichThuocAnhBiaToiDaMB',    N'8',                                                                          N'5',                                                                       N'Giới Hạn',   N'Dung lượng tối đa cho ảnh bìa truyện và bìa tập (MB)',          2, '2026-12-01T08:00:00'),
(N'KiemDuyetTruocKhiXuatBan',  N'true',                                                                       N'true',                                                                    N'Quy Định',   N'Bắt buộc Admin duyệt đầu Light Novel mới trước khi hiển thị',   1, '2026-12-01T08:00:00'),
(N'TuKhoaCam',                 N'spam, lừa đảo, cá độ, phản cảm, spoiler lộ kết',                             N'spam, lừa đảo, cá độ, phản cảm',                                          N'Quy Định',   N'Danh sách từ khóa bị lọc trong nội dung và bình luận',          1, '2026-12-01T08:00:00'),
(N'NoiDungQuyDinh',            N'Tôn trọng bản quyền tác giả, không đăng truyện dịch máy chưa biên tập và không spoil tình tiết chưa xuất bản.', N'Không đăng nội dung vi phạm pháp luật, bản quyền hoặc kích động thù địch.', N'Quy Định', N'Quy định chung áp dụng cho tác giả, dịch giả và độc giả', 1, '2026-12-01T08:00:00'),
(N'TrangThaiHeThong',          N'HoatDong',                                                                   N'HoatDong',                                                                N'Trạng Thái', N'Trạng thái vận hành cổng đọc: HoatDong / BaoTri / TamNgung',    1, '2026-12-01T08:00:00'),
(N'ChoPhepDangKy',             N'true',                                                                       N'true',                                                                    N'Trạng Thái', N'Cho phép độc giả và tác giả đăng ký tài khoản mới',            1, '2026-12-01T08:00:00'),
(N'ChoPhepBinhLuan',           N'true',                                                                       N'true',                                                                    N'Trạng Thái', N'Cho phép bình luận dưới trang truyện, tập và chương',           1, '2026-12-01T08:00:00'),
(N'ThongBaoBaoTri',            N'Thư viện Light Novel Đọc Giả Toàn Trí đang bảo trì nâng cấp dữ liệu, vui lòng quay lại sau ít phút.', N'Hệ thống đang bảo trì nâng cấp, vui lòng quay lại sau ít phút.', N'Trạng Thái', N'Thông báo hiển thị khi bật chế độ bảo trì hệ thống', 1, '2026-12-01T08:00:00');
GO
