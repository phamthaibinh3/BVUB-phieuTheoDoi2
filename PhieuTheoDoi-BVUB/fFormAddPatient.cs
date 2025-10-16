using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Globalization;
using System.Data;
using BVUB_PhieuTheoDoi.DAO; // Đảm bảo đúng namespace DataProvider

namespace BVUB_PhieuTheoDoi
{
    public partial class fFormAddPatient : Form
    {
        // =========================================================
        //                 KHAI BÁO CỐ ĐỊNH
        // =========================================================
        private const string PatientTable = "Patient";
        private const string MonitoringSheetTable = "MonitoringSheet";

        // =========================================================
        //                 CONSTRUCTOR & KHỞI TẠO
        // =========================================================
        public fFormAddPatient()
        {
            InitializeComponent();
            SetupEventHandlers();
            txtTienSuDiUng.Enabled = chkDiUngCo.Checked;

            // Tạo MaBenhNhan mới khi mở Form
            lblMaBenhNhanValue.Text = GenerateNewPatientId();

            // Load danh sách phiếu theo dõi (Nếu đây là Form cập nhật)
            // LoadPatientMonitorings(lblMaBenhNhanValue.Text); // Có thể bỏ comment nếu bạn tái sử dụng Form này cho cập nhật
        }

        private void SetupEventHandlers()
        {
            // Logic UI và Event Handlers
            chkDiUngCo.CheckedChanged += chkDiUng_CheckedChanged;
            chkDiUngKhong.CheckedChanged += chkDiUng_CheckedChanged;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
            txtCanNang.TextChanged += CalculateBMI;
            txtChieuCao.TextChanged += CalculateBMI;
            txtTuoi.KeyPress += TextBox_KeyPress_NumericOnly;
            txtMach.KeyPress += TextBox_KeyPress_NumericOnly;
            txtSpO2.KeyPress += TextBox_KeyPress_NumericOnly;
            txtTanSoTho.KeyPress += TextBox_KeyPress_NumericOnly;
            txtNhietDo.KeyPress += TextBox_KeyPress_DecimalOnly;
            txtCanNang.KeyPress += TextBox_KeyPress_DecimalOnly;
            txtChieuCao.KeyPress += TextBox_KeyPress_DecimalOnly;
        }

        // =========================================================
        //                 HÀM HỖ TRỢ & UI LOGIC
        // =========================================================

        private string GenerateNewPatientId()
        {
            return "BN" + DateTime.Now.ToString("yyMMddHHmmss");
        }

        private void chkDiUng_CheckedChanged(object sender, EventArgs e)
        {
            if (sender == chkDiUngCo)
            {
                if (chkDiUngCo.Checked)
                {
                    chkDiUngKhong.Checked = false;
                    txtTienSuDiUng.Enabled = true;
                    txtTienSuDiUng.Focus();
                }
                else if (!chkDiUngKhong.Checked)
                {
                    chkDiUngKhong.Checked = true;
                }
            }
            else if (sender == chkDiUngKhong)
            {
                if (chkDiUngKhong.Checked)
                {
                    chkDiUngCo.Checked = false;
                    txtTienSuDiUng.Enabled = false;
                    txtTienSuDiUng.Text = string.Empty;
                }
            }
        }

        private void CalculateBMI(object sender, EventArgs e)
        {
            if (double.TryParse(txtCanNang.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double canNang) &&
                double.TryParse(txtChieuCao.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double chieuCao) &&
                chieuCao > 0)
            {
                double chieuCaoMet = chieuCao / 100.0;
                double bmi = canNang / (chieuCaoMet * chieuCaoMet);

                txtBMI.Text = bmi.ToString("F2");
            }
            else
            {
                txtBMI.Text = string.Empty;
            }
        }

        private void TextBox_KeyPress_NumericOnly(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TextBox_KeyPress_DecimalOnly(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.') && (e.KeyChar != ','))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.' || e.KeyChar == ',') && ((sender as TextBox).Text.Contains(".") || (sender as TextBox).Text.Contains(",")))
            {
                e.Handled = true;
            }
        }

        // Hàm Helper để xử lý các giá trị String (thêm dấu nháy đơn và escape nháy đơn)
        private string Quote(string value)
        {
            if (string.IsNullOrEmpty(value)) return "NULL";
            // Sử dụng N'' để hỗ trợ Unicode (NVARCHAR)
            return $"N'{value.Replace("'", "''")}'";
        }

        // Hàm Helper để xử lý các giá trị số (không bọc trong nháy đơn)
        private string Numeric(string value)
        {
            if (double.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                return result.ToString(CultureInfo.InvariantCulture);
            }
            return "NULL";
        }

        // =========================================================
        //                 LOGIC TẢI DỮ LIỆU VÀO GRIDVIEW
        // =========================================================

        /// <summary>
        /// Tải tất cả các phiếu theo dõi đã lưu của Mã Bệnh nhân hiện tại vào dgvMonitorings.
        /// </summary>
        public void LoadPatientMonitorings(string maBenhNhan)
        {
            try
            {
                // 1. Lấy PatientID từ MaBenhNhan
                string getPatientIdQuery = $"SELECT PatientID FROM {PatientTable} WHERE MaBenhNhan = {Quote(maBenhNhan)}";
                object idResult = DataProvider.Instance.ExecuteScalar(getPatientIdQuery);

                if (idResult == null || idResult == DBNull.Value)
                {
                    // dgvMonitorings.DataSource = null; // Nếu chưa có DataGridView, bỏ qua
                    return;
                }

                int patientId = Convert.ToInt32(idResult);

                // 2. Truy vấn lấy tất cả dữ liệu theo dõi (Monitorings)
                string query = $@"
                    SELECT 
                        SheetID, ThoiGianTao,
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
                        ChanDoanDieuDuong, CanThiepDieuDuong
                    FROM {MonitoringSheetTable} 
                    WHERE PatientID = {patientId}
                    ORDER BY ThoiGianTao DESC";

                DataTable data = DataProvider.Instance.ExecuteQuery(query);

                // *** GÁN DỮ LIỆU CHO DataGridView ***
                // dgvMonitorings.DataSource = data; 

                // Tùy chỉnh hiển thị cột nếu cần thiết ở đây

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải phiếu theo dõi: " + ex.Message, "Lỗi Tải Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================================
        //                 LOGIC LƯU TRỮ VÀO DATABASE
        // =========================================================

        private bool SavePatientRecordInternal(Dictionary<string, string> formData)
        {
            int patientId = 0;

            // Bắt đầu Transaction để đảm bảo tính nhất quán
            DataProvider.Instance.BeginTransaction();

            try
            {
                // A. TÌM HOẶC INSERT VÀO BẢNG Patient (Hành chính)

                // 1. Kiểm tra xem bệnh nhân đã tồn tại chưa (Dựa trên MaBenhNhan)
                string checkSql = $"SELECT PatientID FROM {PatientTable} WHERE MaBenhNhan = {Quote(formData["MaBenhNhan"])}";
                object existingId = DataProvider.Instance.ExecuteScalar(checkSql);

                if (existingId != null && existingId != DBNull.Value)
                {
                    // Nếu bệnh nhân đã tồn tại, lấy ID và UPDATE thông tin hành chính
                    patientId = Convert.ToInt32(existingId);
                    string patientUpdateSql = $@"
                        UPDATE {PatientTable} SET 
                        HoTen = {Quote(formData["HoTen"])}, 
                        Tuoi = {Quote(formData["Tuoi"])}, 
                        Phong = {Quote(formData["Phong"])}, 
                        Giuong = {Quote(formData["Giuong"])}, 
                        ChanDoan = {Quote(formData["ChanDoan"])}, 
                        TienSuDiUng = {Quote(formData["ChiTietDiUng"])}
                        WHERE PatientID = {patientId}";
                    DataProvider.Instance.ExecuteNonQuery(patientUpdateSql);
                }
                else
                {
                    // Nếu bệnh nhân chưa tồn tại, INSERT mới
                    string patientInsertSql = $@"
                        INSERT INTO {PatientTable} 
                        (MaBenhNhan, HoTen, Tuoi, Phong, Giuong, ChanDoan, TienSuDiUng)
                        VALUES 
                        ({Quote(formData["MaBenhNhan"])}, {Quote(formData["HoTen"])}, {Quote(formData["Tuoi"])}, 
                         {Quote(formData["Phong"])}, {Quote(formData["Giuong"])}, {Quote(formData["ChanDoan"])}, 
                         {Quote(formData["ChiTietDiUng"])});
                        SELECT SCOPE_IDENTITY();";

                    object idResult = DataProvider.Instance.ExecuteScalar(patientInsertSql);
                    if (idResult == null || idResult == DBNull.Value || !int.TryParse(idResult.ToString(), out patientId))
                    {
                        throw new Exception("Không thể lấy PatientID mới sau khi chèn.");
                    }
                }

                // B. INSERT VÀO BẢNG MonitoringSheet (Phiếu theo dõi mới)
                string monitoringInsertSql = $@"
                    INSERT INTO {MonitoringSheetTable} 
                    (PatientID, 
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
                    ({patientId},
                     {Quote(formData["TriGiac"])}, {Quote(formData["DaNiem"])}, {Quote(formData["Phu"])},
                     {Quote(formData["Mach"])}, {Quote(formData["HuyetAp"])}, {Quote(formData["NhietDo"])}, {Quote(formData["SpO2"])}, {Quote(formData["TanSoTho"])},
                     {Quote(formData["CanNang"])}, {Quote(formData["ChieuCao"])}, {Quote(formData["BMI"])},
                     {Quote(formData["TuanHoanTinhChatMach"])}, {Quote(formData["TuanHoanDauHieuKhac"])},
                     {Quote(formData["HoHapTuTho"])}, {Quote(formData["HoHapCheDoTho"])}, {Quote(formData["HoHapDungTichVT"])}, {Quote(formData["HoHapApLucPS"])}, {Quote(formData["HoHapApLucPEEP"])}, {Quote(formData["HoHapTanSoThoMay"])}, {Quote(formData["HoHapFIO2"])},
                     {Quote(formData["THTinhTrangBung"])}, {Quote(formData["THRoiLoanMuoiNuoc"])}, {Quote(formData["THDayBung"])}, {Quote(formData["THNon"])}, {Quote(formData["THNhuDongRuot"])}, {Quote(formData["THDaiTien"])},
                     {Quote(formData["DDBieuHienHauMon"])}, {Quote(formData["DDCheDoAn"])}, {Quote(formData["DDTinhTrangAn"])},
                     {Quote(formData["TNTieuTien"])}, {Quote(formData["TNNuocTieuMauSac"])}, {Quote(formData["TNNuocTieuSoLuong"])}, {Quote(formData["TNTieuRatBuot"])}, {Quote(formData["TNBoPhanSinhDuc"])},
                     {Quote(formData["TKLoiNoi"])}, {Quote(formData["TKYeuLiet"])}, {Quote(formData["TKRoiLoanVanDongKhac"])},
                     {Quote(formData["CXKGiacNgu"])}, {Quote(formData["CXKVanDong"])}, {Quote(formData["CXKKhac"])},
                     {Quote(formData["NDKVetThuongLoet"])}, {Quote(formData["NDKNhanDinhKhac"])}, {Quote(formData["NDKTheoDoiNhapXuat"])},
                     {Quote(formData["CDDChuanDoan"])}, {Quote(formData["CDDCanThiep"])})";

                int rowsAffected = DataProvider.Instance.ExecuteNonQuery(monitoringInsertSql);

                if (rowsAffected > 0)
                {
                    DataProvider.Instance.CommitTransaction(); // Commit nếu thành công
                    return true;
                }
                else
                {
                    throw new Exception("Không có dòng nào được chèn vào MonitoringSheet.");
                }
            }
            catch (Exception ex)
            {
                DataProvider.Instance.RollbackTransaction();
                MessageBox.Show($"Lỗi lưu dữ liệu: {ex.Message}. Dữ liệu đã được HỦY bỏ.", "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        // =========================================================
        //                 LOGIC NÚT LƯU & HỦY
        // =========================================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. KIỂM TRA DỮ LIỆU ĐẦU VÀO
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ tên bệnh nhân.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTuoi.Text))
            {
                MessageBox.Show("Vui lòng nhập Tuổi.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTuoi.Focus();
                return;
            }

            // 2. THU THẬP DỮ LIỆU
            Dictionary<string, string> allFormData = new Dictionary<string, string>();

            // --- HÀNH CHÍNH ---
            allFormData["MaBenhNhan"] = lblMaBenhNhanValue.Text;
            allFormData["HoTen"] = txtHoTen.Text;
            allFormData["Tuoi"] = txtTuoi.Text;
            allFormData["Phong"] = txtPhong.Text;
            allFormData["Giuong"] = txtGiuong.Text;
            allFormData["ChanDoan"] = txtChanDoan.Text;
            allFormData["CoDiUng"] = chkDiUngCo.Checked ? "Có" : "Không";
            allFormData["ChiTietDiUng"] = txtTienSuDiUng.Text;

            // --- 1. TOÀN TRẠNG ---
            allFormData["TriGiac"] = txtTriGiac.Text;
            allFormData["DaNiem"] = txtDaNiem.Text;
            allFormData["Phu"] = txtPhu.Text;

            // --- 2. DẤU HIỆU SINH TỒN ---
            allFormData["Mach"] = txtMach.Text;
            allFormData["HuyetAp"] = txtHuyetAp.Text;
            allFormData["NhietDo"] = txtNhietDo.Text;
            allFormData["SpO2"] = txtSpO2.Text;
            allFormData["TanSoTho"] = txtTanSoTho.Text;

            // --- 3. CHỈ SỐ CƠ THỂ ---
            allFormData["CanNang"] = txtCanNang.Text;
            allFormData["ChieuCao"] = txtChieuCao.Text;
            allFormData["BMI"] = txtBMI.Text;

            // --- 4. TUẦN HOÀN ---
            allFormData["TuanHoanTinhChatMach"] = txtTuanHoanTinhChatMach.Text;
            allFormData["TuanHoanDauHieuKhac"] = rtbTuanHoan.Text;

            // --- 5. HÔ HẤP & THÔNG KHÍ ---
            allFormData["HoHapTuTho"] = rtbHoHap.Text;
            allFormData["HoHapCheDoTho"] = rtbHoHapCheDoTho.Text;
            allFormData["HoHapDungTichVT"] = rtbHoHapDungTichVT.Text; // HoHap_DungTichSong
            allFormData["HoHapApLucPS"] = rtbHoHapApLucPS.Text;
            allFormData["HoHapApLucPEEP"] = rtbHoHapApLucPEEP.Text;
            allFormData["HoHapTanSoThoMay"] = txtHoHapTanSoThoMay.Text;
            allFormData["HoHapFIO2"] = txtHoHapFIO2.Text;

            // --- 6. TIÊU HÓA ---
            allFormData["THTinhTrangBung"] = txtTieuHoaTinhTrangBung.Text;
            allFormData["THRoiLoanMuoiNuoc"] = txtTieuHoaRốiLoạnMuối.Text;
            allFormData["THDayBung"] = txtTieuHoaDayBung.Text;
            allFormData["THNon"] = txtTieuHoaNon.Text;
            allFormData["THNhuDongRuot"] = txtTieuHoaNhuDongRuot.Text;
            allFormData["THDaiTien"] = txtTieuHoaDaiTien.Text;

            // --- 7. DINH DƯỠNG ---
            allFormData["DDBieuHienHauMon"] = rtbDinhDuongHauMon.Text; // DinhDuong_HauMonNhanTao
            allFormData["DDCheDoAn"] = rtbDinhDuongCheDoAn.Text;
            allFormData["DDTinhTrangAn"] = txtDinhDuongTinhTrangAn.Text;

            // --- 8. TIẾT NIỆU - SINH DỤC ---
            allFormData["TNTieuTien"] = rtbTietNieu.Text; // TietNieu_HinhThucDiTieu
            allFormData["TNNuocTieuMauSac"] = txtTietNieuMauSacNuocTieu.Text; // TietNieu_MauSacNT
            allFormData["TNNuocTieuSoLuong"] = txtTietNieuSoLuongNuocTieu.Text; // TietNieu_SoLuongNT
            allFormData["TNTieuRatBuot"] = txtTietNieuTieuRat.Text;
            allFormData["TNBoPhanSinhDuc"] = txtTietNieuBoPhanSinhDuc.Text; // TietNieu_BPSD

            // --- 9. THẦN KINH ---
            allFormData["TKLoiNoi"] = txtThanKinhLoiNoi.Text;
            allFormData["TKYeuLiet"] = txtThanKinhYeuLiet.Text;
            allFormData["TKRoiLoanVanDongKhac"] = rtbThanKinh.Text; // ThanKinh_Khac

            // --- 10. TINH THẦN & CƠ XƯƠNG KHỚP ---
            allFormData["CXKGiacNgu"] = txtCoXuongKhopGiacNgu.Text;
            allFormData["CXKVanDong"] = txtCoXuongKhopVanDong.Text; // CXK_VanDongCoXuong
            allFormData["CXKKhac"] = rtbCoXuongKhop.Text;

            // --- 11. NHẬN ĐỊNH KHÁC & NHẬP/XUẤT ---
            allFormData["NDKVetThuongLoet"] = rtbNhanDinhVetThuongLoet.Text;
            allFormData["NDKNhanDinhKhac"] = rtbNhanDinhKhac.Text;
            allFormData["NDKTheoDoiNhapXuat"] = rtbNhanDinhTheoDoiNhapXuat.Text;

            // --- 12. CHẨN ĐOÁN/CAN THIỆP ĐD ---
            allFormData["CDDChuanDoan"] = rtbChanDoanDD.Text; // ChanDoanDieuDuong
            allFormData["CDDCanThiep"] = rtbCanThiepDD.Text; // CanThiepDieuDuong


            // 3. THỰC HIỆN LƯU TRỮ DỮ LIỆU
            bool saveSuccess = SavePatientRecordInternal(allFormData);

            if (saveSuccess)
            {
                MessageBox.Show($"Đã lưu thành công thông tin bệnh nhân {txtHoTen.Text} (Mã BN: {lblMaBenhNhanValue.Text}) vào cơ sở dữ liệu.", "Lưu Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Sau khi lưu thành công, tải lại DataGridView để thấy phiếu vừa lưu
                // LoadPatientMonitorings(lblMaBenhNhanValue.Text); 

                // Thường thì sau khi thêm mới, Form sẽ đóng lại
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}