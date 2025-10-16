CREATE TABLE Patient (
    PatientID INT IDENTITY(1,1) PRIMARY KEY,
    MaBenhNhan NVARCHAR(20) NOT NULL UNIQUE,
    HoTen NVARCHAR(100) NOT NULL,
    Tuoi NVARCHAR(10),
    Phong NVARCHAR(50),
    Giuong NVARCHAR(50),
    ChanDoan NVARCHAR(MAX),
    TienSuDiUng NVARCHAR(MAX)
 );
 GO

 CREATE TABLE MonitoringSheet (
    SheetID INT IDENTITY(1,1) PRIMARY KEY,
    PatientID INT NOT NULL,
    ThoiGianTao DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (PatientID) REFERENCES Patient(PatientID),

    ToanTrang_TriGiac NVARCHAR(MAX),
    ToanTrang_DaNiem NVARCHAR(MAX),
    ToanTrang_Phu NVARCHAR(MAX),

    SinhTon_Mach NVARCHAR(50),
    SinhTon_HuyetAp NVARCHAR(50),
    SinhTon_NhietDo NVARCHAR(50),
    SinhTon_SpO2 NVARCHAR(50),
    SinhTon_TanSoTho NVARCHAR(50),

    CSCT_CanNang NVARCHAR(50),
    CSCT_ChieuCao NVARCHAR(50),
    CSCT_BMI NVARCHAR(50),

    TuanHoan_TinhChatMach NVARCHAR(MAX),
    TuanHoan_Khac NVARCHAR(MAX),

    HoHap_TuTho NVARCHAR(MAX),
    HoHap_CheDoTho NVARCHAR(MAX),
    HoHap_DungTichSong NVARCHAR(50),
    HoHap_ApLucPS NVARCHAR(50),
    HoHap_ApLucPEEP NVARCHAR(50),
    HoHap_TanSoThoMay NVARCHAR(50),
    HoHap_FIO2 NVARCHAR(50),

    TieuHoa_TinhTrangBung NVARCHAR(MAX),
    TieuHoa_RoiLoanMuoiNuoc NVARCHAR(MAX),
    TieuHoa_DayBung NVARCHAR(MAX),
    TieuHoa_Non NVARCHAR(MAX),
    TieuHoa_NhuDongRuot NVARCHAR(MAX),
    TieuHoa_DaiTien NVARCHAR(MAX),

    DinhDuong_HauMonNhanTao NVARCHAR(MAX),
    DinhDuong_CheDoAn NVARCHAR(MAX),
    DinhDuong_TinhTrangAn NVARCHAR(MAX),

    TietNieu_HinhThucDiTieu NVARCHAR(MAX),
    TietNieu_MauSacNT NVARCHAR(MAX),
    TietNieu_SoLuongNT NVARCHAR(MAX),
    TietNieu_TieuRatBuot NVARCHAR(MAX),
    TietNieu_BPSD NVARCHAR(MAX),

    ThanKinh_LoiNoi NVARCHAR(MAX),
    ThanKinh_YeuLiet NVARCHAR(MAX),
    ThanKinh_Khac NVARCHAR(MAX),

    CXK_GiacNgu NVARCHAR(MAX),
    CXK_VanDongCoXuong NVARCHAR(MAX),
    CXK_Khac NVARCHAR(MAX),

    NDK_VetThuongLoet NVARCHAR(MAX),
    NDK_NhanDinhKhac NVARCHAR(MAX),
    NDK_TheoDoiNhapXuat NVARCHAR(MAX),

    ChanDoanDieuDuong NVARCHAR(MAX),

    CanThiepDieuDuong NVARCHAR(MAX)
 );
 GO

 -- Phiếu 1 cho BN0001 (Thời điểm: 08:00)
INSERT INTO MonitoringSheet (PatientID, ThoiGianTao,
    ToanTrang_TriGiac, ToanTrang_DaNiem, ToanTrang_Phu,
    SinhTon_Mach, SinhTon_HuyetAp, SinhTon_NhietDo, SinhTon_SpO2, SinhTon_TanSoTho,
    CSCT_CanNang, CSCT_ChieuCao, CSCT_BMI,
    TuanHoan_TinhChatMach, TuanHoan_Khac,
    HoHap_TuTho, HoHap_CheDoTho, HoHap_DungTichSong, HoHap_ApLucPS, HoHap_ApLucPEEP, HoHap_TanSoThoMay, HoHap_FIO2,
    TieuHoa_TinhTrangBung, TieuHoa_RoiLoanMuoiNuoc, TieuHoa_DayBung, TieuHoa_Non, TieuHoa_NhuDongRuot, TieuHoa_DaiTien,
    DinhDuong_HauMonNhanTao, DinhDuong_CheDoAn, DinhDuong_TinhTrangAn,
    TietNieu_HinhThucDiTieu, TietNieu_MauSacNT, TietNieu_SoLuongNT, TietNieu_TieuRatBuot, TietNieu_BPSD,
    ThanKinh_LoiNoi, ThanKinh_YeuLiet, ThanKinh_Khac,
    CXK_GiacNgu, CXK_VanDongCoXuong, CXK_Khac,
    NDK_VetThuongLoet, NDK_NhanDinhKhac, NDK_TheoDoiNhapXuat,
    ChanDoanDieuDuong, CanThiepDieuDuong)
VALUES
(1, DATEADD(HOUR, -8, GETDATE()), -- Thời điểm 08:00
    N'Lơ mơ, Glasgow 12đ', N'Xanh nhợt, khô', N'Không phù',
    N'98', N'110/70', N'37.5', N'92', N'28',
    N'70', N'165', N'25.7',
    N'Rõ, đều', N'Không',
    N'Thở nhanh, nông', N'SIMV', N'450', N'10', N'8', N'18', N'50',
    N'Bụng mềm', N'Không', N'Không', N'Không', N'5 lần/phút', N'Tiêu chảy 2 lần',
    N'Không', N'Sonde dạ dày', N'Ăn qua sonde (200ml/cữ)',
    N'Thông tiểu', N'Vàng nhạt', N'200ml/2h', N'Không', N'Không',
    N'Không nói', N'Không', N'Không',
    N'Gián đoạn', N'Bình thường', N'Khó chịu',
    N'Có catheter tĩnh mạch trung tâm', N'Nguy cơ ngã (TB)', N'Tổng nhập: 1500ml/8h, Xuất: 1100ml/8h',
    N'Giảm thông khí phổi do suy hô hấp; Rối loạn dinh dưỡng',
    N'Theo dõi sát dấu hiệu sinh tồn, thay đổi tư thế 2h/lần, hút đàm nhớt, cho ăn qua sonde');

-- Phiếu 2 cho BN0001 (Thời điểm: 16:00)
INSERT INTO MonitoringSheet (PatientID, ThoiGianTao,
    ToanTrang_TriGiac, ToanTrang_DaNiem, ToanTrang_Phu,
    SinhTon_Mach, SinhTon_HuyetAp, SinhTon_NhietDo, SinhTon_SpO2, SinhTon_TanSoTho,
    CSCT_CanNang, CSCT_ChieuCao, CSCT_BMI,
    TuanHoan_TinhChatMach, TuanHoan_Khac,
    HoHap_TuTho, HoHap_CheDoTho, HoHap_DungTichSong, HoHap_ApLucPS, HoHap_ApLucPEEP, HoHap_TanSoThoMay, HoHap_FIO2,
    TieuHoa_TinhTrangBung, TieuHoa_RoiLoanMuoiNuoc, TieuHoa_DayBung, TieuHoa_Non, TieuHoa_NhuDongRuot, TieuHoa_DaiTien,
    DinhDuong_HauMonNhanTao, DinhDuong_CheDoAn, DinhDuong_TinhTrangAn,
    TietNieu_HinhThucDiTieu, TietNieu_MauSacNT, TietNieu_SoLuongNT, TietNieu_TieuRatBuot, TietNieu_BPSD,
    ThanKinh_LoiNoi, ThanKinh_YeuLiet, ThanKinh_Khac,
    CXK_GiacNgu, CXK_VanDongCoXuong, CXK_Khac,
    NDK_VetThuongLoet, NDK_NhanDinhKhac, NDK_TheoDoiNhapXuat,
    ChanDoanDieuDuong, CanThiepDieuDuong)
VALUES
(1, DATEADD(HOUR, 0, GETDATE()), -- Thời điểm 16:00
    N'Tỉnh, Glasgow 15đ', N'Hồng hào, ẩm', N'Không phù',
    N'85', N'120/80', N'37.0', N'96', N'20',
    N'70', N'165', N'25.7',
    N'Rõ, đều', N'Không',
    N'Tốt', N'CPAP', N'350', N'5', N'5', N'0', N'40',
    N'Bụng mềm', N'Không', N'Không', N'Không', N'6 lần/phút', N'Bình thường',
    N'Không', N'Sonde dạ dày', N'Ăn qua sonde (250ml/cữ)',
    N'Thông tiểu', N'Vàng nhạt', N'350ml/2h', N'Không', N'Không',
    N'Rõ', N'Không', N'Không',
    N'Tốt', N'Bình thường', N'Yên tĩnh',
    N'Catheter tĩnh mạch trung tâm còn tốt', N'Nguy cơ ngã (Thấp)', N'Tổng nhập: 1000ml/8h, Xuất: 1300ml/8h',
    N'Nguy cơ nhiễm trùng; Tình trạng tự thở cải thiện',
    N'Đánh giá tiêu chuẩn cai máy thở, chăm sóc catheter, tập vận động chi');