using BVUB_PhieuTheoDoi.DAO;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using PhieuTheoDoi_BVUB;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.Shared;

namespace BVUB_PhieuTheoDoi
{
    public partial class Form1 : Form
    {
        // Lưu trữ toàn bộ dữ liệu để có thể lọc mà không cần query lại DB
        private DataTable allSheetData;

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;

            // 1. Sự kiện khi chọn Mã BN mới (ComboBox)
            if (cmbMaBenhNhan != null)
            {
                this.cmbMaBenhNhan.SelectedIndexChanged += cmbMaBenhNhan_SelectedIndexChanged;
            }

            // 2. Sự kiện khi chọn hàng trong DataGridView (Binding chi tiết)
            this.dgvTheoDoi.SelectionChanged += dgvTheoDoi_SelectionChanged;

            // Sự kiện Nút
            //this.btnAddPatient.Click += btnAddPatient_Click;
            //this.btnUpdatePatient.Click += btnUpdatePatient_Click;
            this.btnResetColumns.Click += btnResetColumns_Click;

            // Thông tin bệnh nhân trên Form chính chỉ để xem (TextBoxs sẽ là ReadOnly)
            SetPatientInfoReadOnly(true);
        }

        #region Logic Khởi tạo và Tải Dữ liệu

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadAllData();
        }

        /// <summary>
        /// Tải toàn bộ dữ liệu từ DB, điền vào ComboBox và DataGridView.
        /// </summary>
        private void LoadAllData()
        {
            try
            {
                // Truy vấn JOIN: ĐÃ SỬA LỖI TÊN CỘT DÙNG 'MS.ThoiGianTao'
                string query = @"
                   SELECT
    P.PatientID, P.MaBenhNhan, P.HoTen, P.Tuoi, P.Phong, P.Giuong, P.ChanDoan, P.TienSuDiUng, P.GioiTinh,
    MS.SheetID, MS.ThoiGianTao,
    MS.SinhTon_TanSoTho, MS.SinhTon_HuyetAp, MS.ToanTrang_TriGiac, MS.SinhTon_Mach, MS.SinhTon_HuyetAp,
	MS.SinhTon_NhietDo, MS.SinhTon_SpO2, MS.SinhTon_TanSoTho, MS.CSCT_CanNang, MS.CSCT_ChieuCao, MS.CSCT_BMI,
	MS.TuanHoan_TinhChatMach, MS.TuanHoan_Khac, Ms.HoHap_TuTho, MS.HoHap_CheDoTho, Ms.HoHap_DungTichSong,
	MS.HoHap_ApLucPS, MS.HoHap_ApLucPEEP, MS.HoHap_TanSoThoMay, MS.HoHap_FIO2, MS.TieuHoa_TinhTrangBung,
    -- CÁC CỘT BỊ THIẾU ĐƯỢC THÊM VÀO ĐÂY:
    MS.TieuHoa_Non,
    MS.TieuHoa_NhuDongRuot,
    MS.TieuHoa_DaiTien,
    MS.DinhDuong_HauMonNhanTao,
    MS.DinhDuong_CheDoAn,
    MS.DinhDuong_TinhTrangAn,
    MS.TietNieu_HinhThucDiTieu,
    MS.TietNieu_MauSacNT,
    MS.TietNieu_SoLuongNT,
    MS.TietNieu_TieuRatBuot,
    MS.TietNieu_BPSD,
    MS.ThanKinh_LoiNoi,
    MS.ThanKinh_YeuLiet,
    MS.ThanKinh_Khac,
    MS.CXK_GiacNgu,
    MS.CXK_VanDongCoXuong,
    MS.CXK_Khac,
    MS.NDK_VetThuongLoet,
    MS.NDK_NhanDinhKhac,
    MS.NDK_TheoDoiNhapXuat,
    -- HẾT CÁC CỘT BỊ THIẾU
	MS.TieuHoa_RoiLoanMuoiNuoc, MS.TieuHoa_DayBung
    ,MS.ChanDoanDieuDuong, MS.CanThiepDieuDuong
FROM Patient AS P
JOIN MonitoringSheet AS MS ON P.PatientID = MS.PatientID
ORDER BY P.MaBenhNhan, MS.ThoiGianTao DESC";

                allSheetData = DataProvider.Instance.ExecuteQuery(query);

                PopulateMaBenhNhanComboBox();

                // Lần đầu tải, hiển thị dữ liệu của bệnh nhân đầu tiên
                if (cmbMaBenhNhan.Items.Count > 0)
                {
                    cmbMaBenhNhan.SelectedIndex = 0;
                }
                else
                {
                    dgvTheoDoi.DataSource = null;
                    ClearPatientInfo();
                }

                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Điền các mã bệnh nhân duy nhất vào ComboBox.
        /// </summary>
        private void PopulateMaBenhNhanComboBox()
        {
            if (cmbMaBenhNhan == null) return;
            cmbMaBenhNhan.Items.Clear();
            if (allSheetData == null || allSheetData.Rows.Count == 0) return;

            // Lấy danh sách các Mã BN duy nhất
            var maBNList = allSheetData.AsEnumerable()
                                      .Select(row => row.Field<string>("MaBenhNhan"))
                                      .Distinct()
                                      .OrderBy(ma => ma)
                                      .ToList();

            foreach (var maBN in maBNList)
            {
                cmbMaBenhNhan.Items.Add(maBN);
            }
        }

        private void FormatDataGridView()
        {
            if (dgvTheoDoi.DataSource == null || dgvTheoDoi.Columns.Count == 0) return;

            // Ẩn các cột kỹ thuật
            if (dgvTheoDoi.Columns.Contains("PatientID")) dgvTheoDoi.Columns["PatientID"].Visible = false;
            if (dgvTheoDoi.Columns.Contains("SheetID")) dgvTheoDoi.Columns["SheetID"].Visible = false;

            // Đổi tên Header
            if (dgvTheoDoi.Columns.Contains("MaBenhNhan")) dgvTheoDoi.Columns["MaBenhNhan"].HeaderText = "Mã BN";
            if (dgvTheoDoi.Columns.Contains("HoTen")) dgvTheoDoi.Columns["HoTen"].HeaderText = "Họ Tên";
            if (dgvTheoDoi.Columns.Contains("ChanDoan")) dgvTheoDoi.Columns["ChanDoan"].HeaderText = "Chẩn đoán Bệnh";
            if (dgvTheoDoi.Columns.Contains("ThoiGianTao")) dgvTheoDoi.Columns["ThoiGianTao"].HeaderText = "Thời gian";

            dgvTheoDoi.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        #endregion

        #region Logic Lọc và Binding Dữ liệu

        /// <summary>
        /// Xử lý khi Mã BN được chọn trong ComboBox (Lọc DataGridView).
        /// </summary>
        private void cmbMaBenhNhan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMaBenhNhan.SelectedItem == null || allSheetData == null)
            {
                dgvTheoDoi.DataSource = null;
                ClearPatientInfo();
                return;
            }

            string selectedMaBN = cmbMaBenhNhan.SelectedItem.ToString();

            // 1. Lọc dữ liệu theo Mã BN
            DataView dv = new DataView(allSheetData);
            // Dùng Replace để bảo đảm lọc an toàn
            dv.RowFilter = $"MaBenhNhan = '{selectedMaBN.Replace("'", "''")}'";

            // 2. Gán dữ liệu đã lọc cho DataGridView
            dgvTheoDoi.DataSource = dv.ToTable();

            // 3. Hiển thị Mã BN đã chọn lên TextBox
            txtMaBenhNhan.Text = selectedMaBN; // Dùng txtMaBenhNhan để hiển thị Mã BN

            // 4. Tự động chọn hàng đầu tiên trong lưới đã lọc (Nếu có)
            if (dgvTheoDoi.Rows.Count > 0)
            {
                dgvTheoDoi.Rows[0].Selected = true;
                // Hàm dgvTheoDoi_SelectionChanged sẽ tự động được kích hoạt
            }
            else
            {
                ClearPatientInfo();
            }
        }


        /// <summary>
        /// Xử lý sự kiện khi chọn hàng trong DataGridView để hiển thị thông tin chi tiết.
        /// </summary>
        private void dgvTheoDoi_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTheoDoi.SelectedRows.Count == 0 || dgvTheoDoi.DataSource == null)
            {
                // Chỉ xóa thông tin chi tiết, giữ lại Mã BN đã chọn trên ComboBox/TextBox
                ClearDetailInfo();
                return;
            }

            try
            {
                DataGridViewRow selectedRow = dgvTheoDoi.SelectedRows[0];

                // --- 1. Load thông tin Hành chính lên các TextBox chỉ đọc ---
                // txtMaBenhNhan đã được cập nhật từ cmbMaBenhNhan_SelectedIndexChanged
                txtHoTen.Text = selectedRow.Cells["HoTen"].Value?.ToString() ?? string.Empty;
                txtTuoi.Text = selectedRow.Cells["Tuoi"].Value?.ToString() ?? string.Empty;
                txtPhong.Text = selectedRow.Cells["Phong"].Value?.ToString() ?? string.Empty;
                txtGiuong.Text = selectedRow.Cells["Giuong"].Value?.ToString() ?? string.Empty;
                txtGioiTinh.Text = selectedRow.Cells["GioiTinh"].Value?.ToString() ?? string.Empty;
                txtChanDoan.Text = selectedRow.Cells["ChanDoan"].Value?.ToString() ?? string.Empty;

                // Xử lý Checkbox Dị ứng
                string diUng = selectedRow.Cells["TienSuDiUng"].Value?.ToString() ?? "Không";
                if (diUng.ToLower() == "không" || string.IsNullOrWhiteSpace(diUng))
                {
                    chkDiUngKhong.Checked = true;
                    chkDiUngCo.Checked = false;
                    txtTienSuDiUng.Text = "Không";
                }
                else
                {
                    chkDiUngCo.Checked = true;
                    chkDiUngKhong.Checked = false;
                    txtTienSuDiUng.Text = diUng;
                }

                // --- 2. Load chi tiết Chẩn đoán và Can thiệp (Mục 15 & 16) ---
                rtbChanDoanDD.Text = selectedRow.Cells["ChanDoanDieuDuong"].Value?.ToString() ?? "Không có chẩn đoán";
                rtbCanThiepDD.Text = selectedRow.Cells["CanThiepDieuDuong"].Value?.ToString() ?? "Không có can thiệp";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi hiển thị chi tiết: {ex.Message}", "Lỗi Binding", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearDetailInfo();
            }
        }

        // Xóa tất cả thông tin
        private void ClearPatientInfo()
        {
            if (cmbMaBenhNhan != null) cmbMaBenhNhan.SelectedIndex = -1;
            if (txtMaBenhNhan != null) txtMaBenhNhan.Text = string.Empty;
            ClearDetailInfo();
        }

        // Xóa thông tin chi tiết (Giữ lại Mã BN trên ComboBox/TextBox)
        private void ClearDetailInfo()
        {
            if (txtHoTen != null) txtHoTen.Text = string.Empty;
            if (txtTuoi != null) txtTuoi.Text = string.Empty;
            if (txtPhong != null) txtPhong.Text = string.Empty;
            if (txtGiuong != null) txtGiuong.Text = string.Empty;
            if (txtGioiTinh != null) txtGioiTinh.Text = string.Empty;
            if (txtChanDoan != null) txtChanDoan.Text = string.Empty;

            if (rtbChanDoanDD != null) rtbChanDoanDD.Text = string.Empty;
            if (rtbCanThiepDD != null) rtbCanThiepDD.Text = string.Empty;

            if (chkDiUngCo != null) chkDiUngCo.Checked = false;
            if (chkDiUngKhong != null) chkDiUngKhong.Checked = true;
            if (txtTienSuDiUng != null) txtTienSuDiUng.Text = "Không";
        }

        #endregion

        #region Logic Nút Chức năng

        //private void btnAddPatient_Click(object sender, EventArgs e)
        //{
        //    // Logic mở form thêm bệnh nhân
        //    // Cần có file fFormAddPatient.cs
        //    // Example: fFormAddPatient fAdd = new fFormAddPatient();
        //    // if (fAdd.ShowDialog() == DialogResult.OK) { LoadAllData(); }
        //    MessageBox.Show("Chức năng Thêm Bệnh Nhân sẽ được thực hiện khi fFormAddPatient.cs được cung cấp.", "Thông báo");
        //}

        //private void btnUpdatePatient_Click(object sender, EventArgs e)
        //{
        //    // Logic mở form cập nhật phiếu theo dõi
        //    // Cần có file fFormUpdatePatient.cs
        //    // Example:
        //    // if (dgvTheoDoi.SelectedRows.Count == 0) { return; }
        //    // int sheetId = (int)dgvTheoDoi.SelectedRows[0].Cells["SheetID"].Value;
        //    // using (fFormUpdatePatient fUpdate = new fFormUpdatePatient(sheetId))
        //    // {
        //    //     if (fUpdate.ShowDialog() == DialogResult.OK) { LoadAllData(); }
        //    // }
        //    MessageBox.Show("Chức năng Sửa Phiếu Theo Dõi sẽ được thực hiện khi fFormUpdatePatient.cs được cung cấp.", "Thông báo");
        //}

        private void btnResetColumns_Click(object sender, EventArgs e)
        {
            LoadAllData(); // Tải lại toàn bộ dữ liệu từ DB
        }

        #endregion

        #region Hàm Hỗ trợ
        /// <summary>
        /// Đặt tất cả các trường thông tin hành chính là chỉ đọc (ReadOnly = true).
        /// </summary>
        private void SetPatientInfoReadOnly(bool readOnly)
        {
            if (txtMaBenhNhan != null) txtMaBenhNhan.ReadOnly = readOnly;
            if (txtHoTen != null) txtHoTen.ReadOnly = readOnly;
            if (txtTuoi != null) txtTuoi.ReadOnly = readOnly;
            if (txtPhong != null) txtPhong.ReadOnly = readOnly;
            if (txtGiuong != null) txtGiuong.ReadOnly = readOnly;
            if (txtGioiTinh != null) txtGioiTinh.ReadOnly = readOnly;
            if (txtChanDoan != null) txtChanDoan.ReadOnly = readOnly;
            if (txtTienSuDiUng != null) txtTienSuDiUng.ReadOnly = readOnly;

            // RichTextBoxes cũng chỉ để xem
            if (rtbChanDoanDD != null) rtbChanDoanDD.ReadOnly = readOnly;
            if (rtbCanThiepDD != null) rtbCanThiepDD.ReadOnly = readOnly;

            // Checkbox bị Disable
            if (chkDiUngCo != null) chkDiUngCo.Enabled = !readOnly;
            if (chkDiUngKhong != null) chkDiUngKhong.Enabled = !readOnly;
        }
        #endregion

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            fFormAddPatient frmAddPatient = new fFormAddPatient();
            frmAddPatient.Show();
        }

        private void btnUpdatePatient_Click(object sender, EventArgs e)
        {
            if (dgvTheoDoi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một phiếu theo dõi để cập nhật.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Lấy SheetID từ hàng được chọn
                // DataGridView của bạn hiển thị cột SheetID, nên ta truy cập qua tên cột
                object sheetIDValue = dgvTheoDoi.SelectedRows[0].Cells["SheetID"].Value;

                if (sheetIDValue == null || sheetIDValue is DBNull)
                {
                    MessageBox.Show("Không tìm thấy SheetID hợp lệ cho phiếu theo dõi này.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int sheetId = Convert.ToInt32(sheetIDValue);

                // 3. Khởi tạo và mở Form Cập nhật, TRUYỀN SheetID vào
                using (fFormUpdatePatient fUpdate = new fFormUpdatePatient(sheetId))
                {
                    // Hiển thị form dưới dạng Dialog và kiểm tra kết quả
                    if (fUpdate.ShowDialog() == DialogResult.OK)
                    {
                        // 4. Nếu cập nhật thành công, tải lại toàn bộ dữ liệu
                        LoadAllData();
                        MessageBox.Show("Đã cập nhật dữ liệu thành công và làm mới danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form cập nhật: Vui lòng kiểm tra DataGridView có cột 'SheetID' kiểu số nguyên. Chi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        //private void btnReport_Click(object sender, EventArgs e)
        //{
        //    if (dgvTheoDoi.SelectedRows.Count == 0)
        //    {
        //        MessageBox.Show("Vui lòng chọn một phiếu theo dõi để xem báo cáo.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }

        //    DataTable dtReportData = null;
        //    int selectedSheetId = 0;

        //    try
        //    {
        //        // 1. Lấy SheetID của hàng đang được chọn
        //        object sheetIDValue = dgvTheoDoi.SelectedRows[0].Cells["SheetID"].Value;

        //        if (sheetIDValue == null || sheetIDValue is DBNull)
        //        {
        //            MessageBox.Show("Không tìm thấy SheetID hợp lệ.", "Lỗi Dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        // Đảm bảo SheetID là số nguyên
        //        if (int.TryParse(sheetIDValue.ToString(), out selectedSheetId) == false)
        //        {
        //            MessageBox.Show("SheetID không hợp lệ.", "Lỗi Dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        // 2. KẾT XUẤT NGUỒN DỮ LIỆU TỪ DATABASE
        //        string query = $@"
        //    SELECT p.*, m.*
        //    FROM Patient p
        //    LEFT JOIN MonitoringSheet m ON p.PatientID = m.PatientID
        //    WHERE m.SheetID = {selectedSheetId}"; // Lọc dữ liệu theo SheetID

        //        dtReportData = DataProvider.Instance.ExecuteQuery(query);

        //        if (dtReportData == null || dtReportData.Rows.Count == 0)
        //        {
        //            MessageBox.Show("Không lấy được dữ liệu chi tiết cho phiếu theo dõi này.", "Lỗi Truy vấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        // 3. ỨNG DỤNG LOGIC BẠN GỬI VÀ KHẮC PHỤC LỖI CẤU HÌNH

        //        // **KHẮC PHỤC LỖI TÊN CLASS: Dùng CrystalReport (KHÔNG có số 1)**
        //        // Tên class Report của bạn trong Solution Explorer là CrystalReport.rpt
        //        CrystalReport1 report = new CrystalReport1();

        //        // Gán nguồn dữ liệu (DataTable)
        //        report.SetDataSource(dtReportData);

        //        // ✨ KHẮC PHỤC LỖI DATABASE LOGIN ✨
        //        // Buộc Report chỉ sử dụng DataTable được gán, không tự kết nối lại DB

        //        // MỞ FORM VÀ TRUYỀN REPORT ĐÃ CÓ DỮ LIỆU
        //        // **KHẮC PHỤC LỖI HIỂN THỊ TRỐNG: Dùng Constructor có tham số**
        //        fFormReport frmBaoCao = new fFormReport(report);
        //        frmBaoCao.ShowDialog();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Lỗi hiển thị báo cáo: {ex.Message}.\nLỗi thường do:\n1. Thiếu 3 References CrystalDecisions.\n2. Lỗi gán trường trong Report Designer.", "Lỗi Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void ExportReportToPDF(CrystalReport1 report)
        {
            // Cấu hình hộp thoại Save File để chọn nơi lưu và đặt tên file
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                // 🚨 THAY ĐỔI 1: Thay đổi filter sang PDF
                saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                saveFileDialog.FileName = "PhieuTheoDoi_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"); // Tên file mặc định

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = saveFileDialog.FileName;

                        ExportOptions exportOptions = new ExportOptions();

                        // 🚨 THAY ĐỔI 2: Thay đổi ExportFormatType sang PDF
                        exportOptions.ExportFormatType = ExportFormatType.PortableDocFormat; // Sử dụng định dạng PDF
                        exportOptions.ExportDestinationType = ExportDestinationType.DiskFile;

                        // Cấu hình DiskFileDestinationOptions (Nơi lưu)
                        DiskFileDestinationOptions diskOptions = new DiskFileDestinationOptions
                        {
                            DiskFileName = filePath
                        };
                        exportOptions.DestinationOptions = diskOptions;

                        // (Không cần ExcelFormatOptions hay PDFFormatOptions đơn giản ở đây)

                        // 4. Thực hiện lệnh xuất file
                        report.Export(exportOptions);

                        MessageBox.Show($"Đã xuất báo cáo thành công sang PDF tại: {filePath}", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi xuất PDF: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ExportReportToExcel(CrystalReport1 report)
        {
            // Cấu hình hộp thoại Save File để chọn nơi lưu và đặt tên file
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Files (*.xls)|*.xls"; // Chỉ cho phép lưu dạng .xls
                saveFileDialog.FileName = "PhieuTheoDoi_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"); // Tên file mặc định

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = saveFileDialog.FileName;

                        // 1. Khởi tạo ExportOptions
                        ExportOptions exportOptions = new ExportOptions();

                        // 2. Cấu hình định dạng xuất (Excel)
                        ExcelFormatOptions excelFormatOptions = new ExcelFormatOptions
                        {
                            // Tùy chọn: Bạn có thể thêm các tùy chọn khác nếu cần
                        };

                        // 3. Cấu hình DiskFileDestinationOptions (Nơi lưu)
                        DiskFileDestinationOptions diskOptions = new DiskFileDestinationOptions
                        {
                            DiskFileName = filePath
                        };

                        exportOptions.ExportFormatType = ExportFormatType.Excel;
                        exportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
                        exportOptions.ExportFormatOptions = excelFormatOptions;
                        exportOptions.DestinationOptions = diskOptions;

                        // 4. Thực hiện lệnh xuất file
                        report.Export(exportOptions);

                        MessageBox.Show($"Đã xuất báo cáo thành công sang Excel tại: {filePath}", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi xuất Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem có hàng nào được chọn không
            if (dgvTheoDoi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một phiếu theo dõi để xuất báo cáo.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dtReportData = null;
            int selectedSheetId = 0;

            try
            {
                // Lấy SheetID của hàng đang được chọn
                object sheetIDValue = dgvTheoDoi.SelectedRows[0].Cells["SheetID"].Value;

                if (sheetIDValue == null || sheetIDValue is DBNull)
                {
                    MessageBox.Show("Không tìm thấy SheetID hợp lệ.", "Lỗi Dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Đảm bảo SheetID là số nguyên
                if (int.TryParse(sheetIDValue.ToString(), out selectedSheetId) == false)
                {
                    MessageBox.Show("SheetID không hợp lệ.", "Lỗi Dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. KẾT XUẤT NGUỒN DỮ LIỆU TỪ DATABASE
                // Truy vấn lấy dữ liệu của phiếu theo dõi đã chọn (dùng SheetID)
                string query = $@"
            SELECT p.*, m.*
            FROM Patient p
            LEFT JOIN MonitoringSheet m ON p.PatientID = m.PatientID
            WHERE m.SheetID = {selectedSheetId}";

                // Giả sử DataProvider.Instance.ExecuteQuery là hàm truy vấn DB
                dtReportData = DataProvider.Instance.ExecuteQuery(query);

                if (dtReportData == null || dtReportData.Rows.Count == 0)
                {
                    MessageBox.Show("Không lấy được dữ liệu chi tiết cho phiếu theo dõi này.", "Lỗi Truy vấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3. TẠO REPORT và GÁN DỮ LIỆU
                CrystalReport1 report = new CrystalReport1();
                report.SetDataSource(dtReportData);

                // 4. Gọi hàm xuất Excel
                ExportReportToPDF(report);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xử lý báo cáo: {ex.Message}.\nLỗi thường do:\n1. Tên cột 'SheetID' không tồn tại trong DataGridView.\n2. Lỗi cấu hình Crystal Report (CrystalReport1).", "Lỗi Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddPatient_Click_1(object sender, EventArgs e)
        {
            fFormAddPatient frmAddPatient = new fFormAddPatient();
            frmAddPatient.Show();
        }
    }
}