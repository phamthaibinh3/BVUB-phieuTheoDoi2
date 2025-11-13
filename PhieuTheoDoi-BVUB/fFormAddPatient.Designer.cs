namespace BVUB_PhieuTheoDoi
{
    partial class fFormAddPatient
    {
        // Khai báo components
        private System.ComponentModel.IContainer components = null;

        // Khai báo các Controls Hành chính
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblMaBenhNhanValue;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtTuoi;
        private System.Windows.Forms.TextBox txtPhong;
        private System.Windows.Forms.TextBox txtGiuong;
        private System.Windows.Forms.TextBox txtChanDoan;
        private System.Windows.Forms.Label labelMaBN;
        private System.Windows.Forms.Label labelHoTen;
        private System.Windows.Forms.Label labelTuoi;
        private System.Windows.Forms.Label labelGioiTinh;
        private System.Windows.Forms.RadioButton rdbNam;
        private System.Windows.Forms.RadioButton rdbNu;
        private System.Windows.Forms.Label labelPhong;
        private System.Windows.Forms.Label labelGiuong;
        private System.Windows.Forms.Label labelChanDoan;
        private System.Windows.Forms.Label labelKhoa;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Label labelTienSu;
        private System.Windows.Forms.CheckBox chkDiUngCo;
        private System.Windows.Forms.CheckBox chkDiUngKhong;
        private System.Windows.Forms.TextBox txtTienSuDiUng;

        // Khai báo Tab Control và các Tab Page
        private System.Windows.Forms.TabControl tabControlMonitoring;
        private System.Windows.Forms.TabPage tabToanTrang;
        private System.Windows.Forms.TabPage tabSinhTon;
        private System.Windows.Forms.TabPage tabCSCT;
        private System.Windows.Forms.TabPage tabTuanHoan;
        private System.Windows.Forms.TabPage tabHoHap;
        private System.Windows.Forms.TabPage tabTieuHoa;
        private System.Windows.Forms.TabPage tabDinhDuong;
        private System.Windows.Forms.TabPage tabTietNieu;
        private System.Windows.Forms.TabPage tabThanKinh;
        private System.Windows.Forms.TabPage tabCoXuongKhop;
        private System.Windows.Forms.TabPage tabNhanDinhKhac;
        private System.Windows.Forms.TabPage tabChanDoanCanThiep;

        // Controls bên trong Tab Toàn Trạng (1)
        private System.Windows.Forms.TextBox txtTriGiac;
        private System.Windows.Forms.TextBox txtDaNiem;
        private System.Windows.Forms.TextBox txtPhu;
        private System.Windows.Forms.Label labelTriGiac;
        private System.Windows.Forms.Label labelDaNiem;
        private System.Windows.Forms.Label labelPhu;

        // Controls bên trong Tab Sinh Tồn (2)
        private System.Windows.Forms.TextBox txtMach;
        private System.Windows.Forms.TextBox txtHuyetAp;
        private System.Windows.Forms.TextBox txtNhietDo;
        private System.Windows.Forms.TextBox txtSpO2;
        private System.Windows.Forms.TextBox txtTanSoTho; // Thêm Tần số thở vào đây
        private System.Windows.Forms.Label labelMach;
        private System.Windows.Forms.Label labelHuyetAp;
        private System.Windows.Forms.Label labelNhietDo;
        private System.Windows.Forms.Label labelSpO2;
        private System.Windows.Forms.Label labelTanSoTho;

        // Controls bên trong Tab Chỉ Số Cơ Thể (3)
        private System.Windows.Forms.TextBox txtCanNang;
        private System.Windows.Forms.TextBox txtChieuCao;
        private System.Windows.Forms.TextBox txtBMI;
        private System.Windows.Forms.Label labelCanNang;
        private System.Windows.Forms.Label labelChieuCao;
        private System.Windows.Forms.Label labelBMI;

        // Controls bên trong Tab Tuần Hoàn (4)
        private System.Windows.Forms.RichTextBox rtbTuanHoan;
        private System.Windows.Forms.TextBox txtTuanHoanTinhChatMach;
        private System.Windows.Forms.Label labelTuanHoan;
        private System.Windows.Forms.Label labelTuanHoanTC;

        // Controls bên trong Tab Hô Hấp (5)
        private System.Windows.Forms.RichTextBox rtbHoHap; // Mô tả chung
        private System.Windows.Forms.RichTextBox rtbHoHapCheDoTho; // Chế độ thở
        private System.Windows.Forms.RichTextBox rtbHoHapDungTichVT; // Vt (mL)
        private System.Windows.Forms.RichTextBox rtbHoHapApLucPS; // Áp lực PS
        private System.Windows.Forms.RichTextBox rtbHoHapApLucPEEP; // Áp lực PEEP
        private System.Windows.Forms.TextBox txtHoHapTanSoThoMay;
        private System.Windows.Forms.TextBox txtHoHapFIO2;
        private System.Windows.Forms.Label labelHoHap;
        private System.Windows.Forms.Label labelHoHapThongKhi;

        // Controls bên trong Tab Tiêu Hóa (6)
        private System.Windows.Forms.TextBox txtTieuHoaTinhTrangBung;
        private System.Windows.Forms.TextBox txtTieuHoaRốiLoạnMuối;
        private System.Windows.Forms.TextBox txtTieuHoaDayBung;
        private System.Windows.Forms.TextBox txtTieuHoaNon;
        private System.Windows.Forms.TextBox txtTieuHoaNhuDongRuot;
        private System.Windows.Forms.TextBox txtTieuHoaDaiTien;
        private System.Windows.Forms.Label labelTieuHoa;

        // Controls bên trong Tab Dinh Dưỡng (7)
        private System.Windows.Forms.RichTextBox rtbDinhDuongHauMon;
        private System.Windows.Forms.RichTextBox rtbDinhDuongCheDoAn;
        private System.Windows.Forms.TextBox txtDinhDuongTinhTrangAn;
        private System.Windows.Forms.Label labelDinhDuong;

        // Controls bên trong Tab Tiết Niệu (8)
        private System.Windows.Forms.RichTextBox rtbTietNieu; // Hình thức đi tiểu
        private System.Windows.Forms.TextBox txtTietNieuMauSacNuocTieu;
        private System.Windows.Forms.TextBox txtTietNieuSoLuongNuocTieu;
        private System.Windows.Forms.TextBox txtTietNieuTieuRat;
        private System.Windows.Forms.TextBox txtTietNieuBoPhanSinhDuc;
        private System.Windows.Forms.Label labelTietNieu;

        // Controls bên trong Tab Thần Kinh (9)
        private System.Windows.Forms.RichTextBox rtbThanKinh; // Rối loạn vận động, Dấu hiệu khác
        private System.Windows.Forms.TextBox txtThanKinhLoiNoi;
        private System.Windows.Forms.TextBox txtThanKinhYeuLiet;
        private System.Windows.Forms.Label labelThanKinh;

        // Controls bên trong Tab Cơ Xương Khớp (10)
        private System.Windows.Forms.RichTextBox rtbCoXuongKhop; // Tinh thần
        private System.Windows.Forms.TextBox txtCoXuongKhopGiacNgu;
        private System.Windows.Forms.TextBox txtCoXuongKhopVanDong;
        private System.Windows.Forms.Label labelCoXuongKhop;

        // Controls bên trong Tab Nhận Định Khác (11)
        private System.Windows.Forms.RichTextBox rtbNhanDinhKhac; // Nhận định khác, Dẫn lưu, Canh báo
        private System.Windows.Forms.RichTextBox rtbNhanDinhVetThuongLoet; // Vết thương loét
        private System.Windows.Forms.RichTextBox rtbNhanDinhTheoDoiNhapXuat;
        private System.Windows.Forms.Label labelNhanDinhKhac;

        // Controls bên trong Tab Chẩn đoán/Can thiệp (12)
        private System.Windows.Forms.RichTextBox rtbChanDoanDD;
        private System.Windows.Forms.RichTextBox rtbCanThiepDD;
        private System.Windows.Forms.Label labelChanDoanDD;
        private System.Windows.Forms.Label labelCanThiepDD;


        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            // 1. KHỞI TẠO TẤT CẢ CÁC OBJECTS (Giữ nguyên cấu trúc đã tạo)
            this.components = new System.ComponentModel.Container();
            // ... (Khởi tạo tất cả các Controls đã khai báo ở trên) ...

            // Khởi tạo các Controls Hành chính và chung
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblMaBenhNhanValue = new System.Windows.Forms.Label();
            this.labelMaBN = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.labelHoTen = new System.Windows.Forms.Label();
            this.txtTuoi = new System.Windows.Forms.TextBox();
            this.labelTuoi = new System.Windows.Forms.Label();
            this.txtPhong = new System.Windows.Forms.TextBox();
            this.labelPhong = new System.Windows.Forms.Label();
            this.txtGiuong = new System.Windows.Forms.TextBox();
            this.labelGiuong = new System.Windows.Forms.Label();
            this.labelGioiTinh = new System.Windows.Forms.Label();
            this.rdbNam = new System.Windows.Forms.RadioButton();
            this.rdbNu = new System.Windows.Forms.RadioButton();
            this.txtChanDoan = new System.Windows.Forms.TextBox();
            this.labelChanDoan = new System.Windows.Forms.Label();
            this.labelTienSu = new System.Windows.Forms.Label();
            this.chkDiUngCo = new System.Windows.Forms.CheckBox();
            this.chkDiUngKhong = new System.Windows.Forms.CheckBox();
            this.txtTienSuDiUng = new System.Windows.Forms.TextBox();
            this.tabControlMonitoring = new System.Windows.Forms.TabControl();

            // 
            // labelKhoa
            // 
            this.labelKhoa = new System.Windows.Forms.Label();
            this.labelKhoa.AutoSize = true;
            this.labelKhoa.Location = new System.Drawing.Point(50, 100); // Thay đổi vị trí nếu cần
            this.labelKhoa.Name = "labelKhoa";
            this.labelKhoa.Size = new System.Drawing.Size(43, 17);
            this.labelKhoa.TabIndex = 99; // Thay đổi TabIndex
            this.labelKhoa.Text = "Khoa:";
            // 
            // cboKhoa
            // 
            this.cboKhoa = new System.Windows.Forms.ComboBox();
            this.cboKhoa.FormattingEnabled = true;
            this.cboKhoa.Location = new System.Drawing.Point(150, 97); // Thay đổi vị trí nếu cần
            this.cboKhoa.Name = "cboKhoa";
            this.cboKhoa.Size = new System.Drawing.Size(180, 24);
            this.cboKhoa.TabIndex = 100; // Thay đổi TabIndex

            // Thêm controls vào GroupBox (Giả sử GroupBox1 chứa thông tin hành chính)
            // Trong phần this.groupBox1.SuspendLayout();
            this.groupBox1.Controls.Add(this.cboKhoa);
            this.groupBox1.Controls.Add(this.labelKhoa);

            // Khởi tạo các Tab Page
            this.tabToanTrang = new System.Windows.Forms.TabPage();
            this.tabSinhTon = new System.Windows.Forms.TabPage();
            this.tabCSCT = new System.Windows.Forms.TabPage();
            this.tabTuanHoan = new System.Windows.Forms.TabPage();
            this.tabHoHap = new System.Windows.Forms.TabPage();
            this.tabTieuHoa = new System.Windows.Forms.TabPage();
            this.tabDinhDuong = new System.Windows.Forms.TabPage();
            this.tabTietNieu = new System.Windows.Forms.TabPage();
            this.tabThanKinh = new System.Windows.Forms.TabPage();
            this.tabCoXuongKhop = new System.Windows.Forms.TabPage();
            this.tabNhanDinhKhac = new System.Windows.Forms.TabPage();
            this.tabChanDoanCanThiep = new System.Windows.Forms.TabPage();

            // Khởi tạo các Controls bên trong Tab 1-12
            // Tab 1
            this.txtTriGiac = new System.Windows.Forms.TextBox();
            this.labelTriGiac = new System.Windows.Forms.Label();
            this.txtDaNiem = new System.Windows.Forms.TextBox();
            this.labelDaNiem = new System.Windows.Forms.Label();
            this.txtPhu = new System.Windows.Forms.TextBox();
            this.labelPhu = new System.Windows.Forms.Label();

            // Tab 2
            this.txtMach = new System.Windows.Forms.TextBox();
            this.labelMach = new System.Windows.Forms.Label();
            this.txtHuyetAp = new System.Windows.Forms.TextBox();
            this.labelHuyetAp = new System.Windows.Forms.Label();
            this.txtNhietDo = new System.Windows.Forms.TextBox();
            this.labelNhietDo = new System.Windows.Forms.Label();
            this.txtSpO2 = new System.Windows.Forms.TextBox();
            this.labelSpO2 = new System.Windows.Forms.Label();
            this.txtTanSoTho = new System.Windows.Forms.TextBox();
            this.labelTanSoTho = new System.Windows.Forms.Label();

            // Tab 3
            this.txtCanNang = new System.Windows.Forms.TextBox();
            this.txtChieuCao = new System.Windows.Forms.TextBox();
            this.txtBMI = new System.Windows.Forms.TextBox();
            this.labelCanNang = new System.Windows.Forms.Label();
            this.labelChieuCao = new System.Windows.Forms.Label();
            this.labelBMI = new System.Windows.Forms.Label();

            // Tab 4
            this.rtbTuanHoan = new System.Windows.Forms.RichTextBox();
            this.txtTuanHoanTinhChatMach = new System.Windows.Forms.TextBox();
            this.labelTuanHoan = new System.Windows.Forms.Label();
            this.labelTuanHoanTC = new System.Windows.Forms.Label();

            // Tab 5
            this.rtbHoHap = new System.Windows.Forms.RichTextBox();
            this.rtbHoHapCheDoTho = new System.Windows.Forms.RichTextBox();
            this.rtbHoHapDungTichVT = new System.Windows.Forms.RichTextBox();
            this.rtbHoHapApLucPS = new System.Windows.Forms.RichTextBox();
            this.rtbHoHapApLucPEEP = new System.Windows.Forms.RichTextBox();
            this.txtHoHapTanSoThoMay = new System.Windows.Forms.TextBox();
            this.txtHoHapFIO2 = new System.Windows.Forms.TextBox();
            this.labelHoHap = new System.Windows.Forms.Label();
            this.labelHoHapThongKhi = new System.Windows.Forms.Label();

            // Tab 6
            this.txtTieuHoaTinhTrangBung = new System.Windows.Forms.TextBox();
            this.txtTieuHoaRốiLoạnMuối = new System.Windows.Forms.TextBox();
            this.txtTieuHoaDayBung = new System.Windows.Forms.TextBox();
            this.txtTieuHoaNon = new System.Windows.Forms.TextBox();
            this.txtTieuHoaNhuDongRuot = new System.Windows.Forms.TextBox();
            this.txtTieuHoaDaiTien = new System.Windows.Forms.TextBox();
            this.labelTieuHoa = new System.Windows.Forms.Label();

            // Tab 7
            this.rtbDinhDuongHauMon = new System.Windows.Forms.RichTextBox();
            this.rtbDinhDuongCheDoAn = new System.Windows.Forms.RichTextBox();
            this.txtDinhDuongTinhTrangAn = new System.Windows.Forms.TextBox();
            this.labelDinhDuong = new System.Windows.Forms.Label();

            // Tab 8
            this.rtbTietNieu = new System.Windows.Forms.RichTextBox();
            this.txtTietNieuMauSacNuocTieu = new System.Windows.Forms.TextBox();
            this.txtTietNieuSoLuongNuocTieu = new System.Windows.Forms.TextBox();
            this.txtTietNieuTieuRat = new System.Windows.Forms.TextBox();
            this.txtTietNieuBoPhanSinhDuc = new System.Windows.Forms.TextBox();
            this.labelTietNieu = new System.Windows.Forms.Label();

            // Tab 9
            this.rtbThanKinh = new System.Windows.Forms.RichTextBox();
            this.txtThanKinhLoiNoi = new System.Windows.Forms.TextBox();
            this.txtThanKinhYeuLiet = new System.Windows.Forms.TextBox();
            this.labelThanKinh = new System.Windows.Forms.Label();

            // Tab 10
            this.rtbCoXuongKhop = new System.Windows.Forms.RichTextBox();
            this.txtCoXuongKhopGiacNgu = new System.Windows.Forms.TextBox();
            this.txtCoXuongKhopVanDong = new System.Windows.Forms.TextBox();
            this.labelCoXuongKhop = new System.Windows.Forms.Label();

            // Tab 11
            this.rtbNhanDinhKhac = new System.Windows.Forms.RichTextBox();
            this.rtbNhanDinhVetThuongLoet = new System.Windows.Forms.RichTextBox();
            this.rtbNhanDinhTheoDoiNhapXuat = new System.Windows.Forms.RichTextBox();
            this.labelNhanDinhKhac = new System.Windows.Forms.Label();

            // Tab 12
            this.rtbChanDoanDD = new System.Windows.Forms.RichTextBox();
            this.labelChanDoanDD = new System.Windows.Forms.Label();
            this.rtbCanThiepDD = new System.Windows.Forms.RichTextBox();
            this.labelCanThiepDD = new System.Windows.Forms.Label();

            // Bắt đầu gộp GroupBox
            // ... (Phần gộp controls cho designer) ...

            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tabControlMonitoring.SuspendLayout();
            this.tabToanTrang.SuspendLayout();
            this.tabSinhTon.SuspendLayout();
            this.tabCSCT.SuspendLayout();
            this.tabTuanHoan.SuspendLayout();
            this.tabHoHap.SuspendLayout();
            this.tabTieuHoa.SuspendLayout();
            this.tabDinhDuong.SuspendLayout();
            this.tabTietNieu.SuspendLayout();
            this.tabThanKinh.SuspendLayout();
            this.tabCoXuongKhop.SuspendLayout();
            this.tabNhanDinhKhac.SuspendLayout();
            this.tabChanDoanCanThiep.SuspendLayout();
            this.SuspendLayout();

            // 2. THIẾT LẬP THUỘC TÍNH FORM
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 750);
            this.Text = "Thêm Bệnh Nhân Mới";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MaximizeBox = false;

            // Thêm GroupBox vào Form
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);

            // 3. THIẾT LẬP GROUPBOX 1 (Hành chính) - Giữ nguyên layout
            this.groupBox1.Controls.Add(this.txtTienSuDiUng);
            this.groupBox1.Controls.Add(this.chkDiUngCo);
            this.groupBox1.Controls.Add(this.chkDiUngKhong);
            this.groupBox1.Controls.Add(this.labelTienSu);
            this.groupBox1.Controls.Add(this.txtChanDoan);
            this.groupBox1.Controls.Add(this.labelChanDoan);
            this.groupBox1.Controls.Add(this.txtGiuong);
            this.groupBox1.Controls.Add(this.labelGiuong);
            this.groupBox1.Controls.Add(this.txtPhong);
            this.groupBox1.Controls.Add(this.labelPhong);
            this.groupBox1.Controls.Add(this.txtTuoi);
            this.groupBox1.Controls.Add(this.labelTuoi);
            this.groupBox1.Controls.Add(this.txtHoTen);
            this.groupBox1.Controls.Add(this.labelHoTen);
            this.groupBox1.Controls.Add(this.lblMaBenhNhanValue);
            this.groupBox1.Controls.Add(this.labelMaBN);
            this.groupBox1.Controls.Add(this.labelGioiTinh);
            this.groupBox1.Controls.Add(this.rdbNam);
            this.groupBox1.Controls.Add(this.rdbNu);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(926, 200);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "1. Thông tin Hành chính";

            // Định vị các controls trong GroupBox1 (Giữ nguyên)
            this.labelMaBN.AutoSize = true; this.labelMaBN.Location = new System.Drawing.Point(20, 30); this.labelMaBN.Text = "Mã BN:";
            this.lblMaBenhNhanValue.Location = new System.Drawing.Point(130, 27); this.lblMaBenhNhanValue.Name = "lblMaBenhNhanValue"; this.lblMaBenhNhanValue.Size = new System.Drawing.Size(120, 22); this.lblMaBenhNhanValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.lblMaBenhNhanValue.Text = "BNxxxx"; this.lblMaBenhNhanValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.labelHoTen.AutoSize = true; this.labelHoTen.Location = new System.Drawing.Point(300, 30); this.labelHoTen.Text = "Họ Tên:";
            this.txtHoTen.Location = new System.Drawing.Point(410, 27); this.txtHoTen.Name = "txtHoTen"; this.txtHoTen.Size = new System.Drawing.Size(200, 22);

            this.labelTuoi.AutoSize = true; this.labelTuoi.Location = new System.Drawing.Point(650, 30); this.labelTuoi.Text = "Tuổi:";
            this.txtTuoi.Location = new System.Drawing.Point(750, 27); this.txtTuoi.Name = "txtTuoi"; this.txtTuoi.Size = new System.Drawing.Size(100, 22);

            this.labelPhong.AutoSize = true; this.labelPhong.Location = new System.Drawing.Point(20, 70); this.labelPhong.Text = "Phòng:";
            this.txtPhong.Location = new System.Drawing.Point(130, 67); this.txtPhong.Name = "txtPhong"; this.txtPhong.Size = new System.Drawing.Size(120, 22);

            this.labelGiuong.AutoSize = true; this.labelGiuong.Location = new System.Drawing.Point(300, 70); this.labelGiuong.Text = "Giường:";
            this.txtGiuong.Location = new System.Drawing.Point(410, 67); this.txtGiuong.Name = "txtGiuong"; this.txtGiuong.Size = new System.Drawing.Size(100, 22);

            this.labelGioiTinh.AutoSize = true; this.labelGioiTinh.Location = new System.Drawing.Point(550, 70); this.labelGioiTinh.Text = "Giới Tính:";

            this.rdbNam.AutoSize = true; this.rdbNam.Location = new System.Drawing.Point(640, 70); this.rdbNam.Name = "rdbNam"; this.rdbNam.Text = "Nam"; this.rdbNam.Checked = true; // Mặc định chọn Nam
            this.rdbNu.AutoSize = true; this.rdbNu.Location = new System.Drawing.Point(710, 70); this.rdbNu.Name = "rdbNu"; this.rdbNu.Text = "Nữ";

            this.labelChanDoan.AutoSize = true; this.labelChanDoan.Location = new System.Drawing.Point(20, 110); this.labelChanDoan.Text = "Chẩn đoán:";
            this.txtChanDoan.Location = new System.Drawing.Point(130, 107); this.txtChanDoan.Name = "txtChanDoan"; this.txtChanDoan.Size = new System.Drawing.Size(780, 22);

            this.labelTienSu.AutoSize = true; this.labelTienSu.Location = new System.Drawing.Point(20, 150); this.labelTienSu.Text = "Tiền sử Dị ứng:";
            this.chkDiUngCo.AutoSize = true; this.chkDiUngCo.Location = new System.Drawing.Point(130, 150); this.chkDiUngCo.Name = "chkDiUngCo"; this.chkDiUngCo.Text = "Có"; this.chkDiUngCo.Size = new System.Drawing.Size(46, 20); this.chkDiUngCo.UseVisualStyleBackColor = true; this.chkDiUngCo.CheckedChanged += new System.EventHandler(this.chkDiUng_CheckedChanged);

            this.chkDiUngKhong.AutoSize = true; this.chkDiUngKhong.Location = new System.Drawing.Point(200, 150); this.chkDiUngKhong.Name = "chkDiUngKhong"; this.chkDiUngKhong.Text = "Không"; this.chkDiUngKhong.Checked = true; this.chkDiUngKhong.Size = new System.Drawing.Size(71, 20); this.chkDiUngKhong.UseVisualStyleBackColor = true; this.chkDiUngKhong.CheckedChanged += new System.EventHandler(this.chkDiUng_CheckedChanged);

            this.txtTienSuDiUng.Location = new System.Drawing.Point(280, 147); this.txtTienSuDiUng.Name = "txtTienSuDiUng"; this.txtTienSuDiUng.Size = new System.Drawing.Size(630, 22); this.txtTienSuDiUng.Enabled = false;

            // 4. THIẾT LẬP GROUPBOX 2 (Theo dõi Ban đầu) - Giữ nguyên layout
            this.groupBox2.Controls.Add(this.tabControlMonitoring);
            this.groupBox2.Location = new System.Drawing.Point(12, 220);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(926, 450);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "2. Thông tin Theo dõi Ban đầu";

            // tabControlMonitoring
            this.tabControlMonitoring.Controls.Add(this.tabToanTrang);
            this.tabControlMonitoring.Controls.Add(this.tabSinhTon);
            this.tabControlMonitoring.Controls.Add(this.tabCSCT);
            this.tabControlMonitoring.Controls.Add(this.tabTuanHoan);
            this.tabControlMonitoring.Controls.Add(this.tabHoHap);
            this.tabControlMonitoring.Controls.Add(this.tabTieuHoa);
            this.tabControlMonitoring.Controls.Add(this.tabDinhDuong);
            this.tabControlMonitoring.Controls.Add(this.tabTietNieu);
            this.tabControlMonitoring.Controls.Add(this.tabThanKinh);
            this.tabControlMonitoring.Controls.Add(this.tabCoXuongKhop);
            this.tabControlMonitoring.Controls.Add(this.tabNhanDinhKhac);
            this.tabControlMonitoring.Controls.Add(this.tabChanDoanCanThiep);
            this.tabControlMonitoring.Location = new System.Drawing.Point(10, 25);
            this.tabControlMonitoring.Name = "tabControlMonitoring";
            this.tabControlMonitoring.SelectedIndex = 0;
            this.tabControlMonitoring.Size = new System.Drawing.Size(906, 410);
            this.tabControlMonitoring.TabIndex = 0;

            // Thiết lập các Tab Page (Tên tab)
            this.tabToanTrang.Name = "tabToanTrang"; this.tabToanTrang.Text = "1. Toàn Trạng";
            this.tabSinhTon.Name = "tabSinhTon"; this.tabSinhTon.Text = "2. Dấu hiệu Sinh tồn";
            this.tabCSCT.Name = "tabCSCT"; this.tabCSCT.Text = "3. Chỉ Số Cơ Thể";
            this.tabTuanHoan.Name = "tabTuanHoan"; this.tabTuanHoan.Text = "4. Tuần Hoàn";
            this.tabHoHap.Name = "tabHoHap"; this.tabHoHap.Text = "5. Hô Hấp & Thông Khí Cơ Học";
            this.tabTieuHoa.Name = "tabTieuHoa"; this.tabTieuHoa.Text = "6. Tiêu Hóa";
            this.tabDinhDuong.Name = "tabDinhDuong"; this.tabDinhDuong.Text = "7. Dinh Dưỡng";
            this.tabTietNieu.Name = "tabTietNieu"; this.tabTietNieu.Text = "8. Tiết Niệu - Sinh Dục";
            this.tabThanKinh.Name = "tabThanKinh"; this.tabThanKinh.Text = "9. Thần Kinh";
            this.tabCoXuongKhop.Name = "tabCoXuongKhop"; this.tabCoXuongKhop.Text = "10. Tinh Thần & Cơ Xương Khớp";
            this.tabNhanDinhKhac.Name = "tabNhanDinhKhac"; this.tabNhanDinhKhac.Text = "11. Nhận Định Khác & Theo Dõi Nhập/Xuất";
            this.tabChanDoanCanThiep.Name = "tabChanDoanCanThiep"; this.tabChanDoanCanThiep.Text = "Chẩn đoán/Can thiệp ĐD";


            // =========================================================
            // --- CONTROLS TRONG CÁC TAB PAGE (Cập nhật chi tiết) ---
            // =========================================================
            int startY = 10;
            int lineHeight = 35;
            int inputWidth = 700;
            int col2X = 400;

            // --- Controls trong tabToanTrang (1) ---
            this.tabToanTrang.Controls.Add(this.labelTriGiac);
            this.tabToanTrang.Controls.Add(this.txtTriGiac);
            this.tabToanTrang.Controls.Add(this.labelDaNiem);
            this.tabToanTrang.Controls.Add(this.txtDaNiem);
            this.tabToanTrang.Controls.Add(this.labelPhu);
            this.tabToanTrang.Controls.Add(this.txtPhu);

            startY = 10;
            this.labelTriGiac.Location = new System.Drawing.Point(10, startY); this.labelTriGiac.Text = "Tri giác:";
            this.txtTriGiac.Location = new System.Drawing.Point(150, startY); this.txtTriGiac.Name = "txtTriGiac"; this.txtTriGiac.Size = new System.Drawing.Size(inputWidth, 22); startY += lineHeight;

            this.labelDaNiem.Location = new System.Drawing.Point(10, startY); this.labelDaNiem.Text = "Da niêm, mạch:";
            this.txtDaNiem.Location = new System.Drawing.Point(150, startY); this.txtDaNiem.Name = "txtDaNiem"; this.txtDaNiem.Size = new System.Drawing.Size(inputWidth, 22); startY += lineHeight;

            this.labelPhu.Location = new System.Drawing.Point(10, startY); this.labelPhu.Text = "Tình trạng phù:";
            this.txtPhu.Location = new System.Drawing.Point(150, startY); this.txtPhu.Name = "txtPhu"; this.txtPhu.Size = new System.Drawing.Size(inputWidth, 22);

            // --- Controls trong tabSinhTon (2) ---
            this.tabSinhTon.Controls.Add(this.labelMach); this.tabSinhTon.Controls.Add(this.txtMach);
            this.tabSinhTon.Controls.Add(this.labelHuyetAp); this.tabSinhTon.Controls.Add(this.txtHuyetAp);
            this.tabSinhTon.Controls.Add(this.labelNhietDo); this.tabSinhTon.Controls.Add(this.txtNhietDo);
            this.tabSinhTon.Controls.Add(this.labelSpO2); this.tabSinhTon.Controls.Add(this.txtSpO2);
            this.tabSinhTon.Controls.Add(this.labelTanSoTho); this.tabSinhTon.Controls.Add(this.txtTanSoTho); // Tần số thở tự thở

            startY = 10;
            this.labelMach.Location = new System.Drawing.Point(10, startY); this.labelMach.Text = "Tần số mạch (lần/phút):";
            this.txtMach.Location = new System.Drawing.Point(200, startY); this.txtMach.Name = "txtMach"; this.txtMach.Size = new System.Drawing.Size(150, 22);

            this.labelHuyetAp.Location = new System.Drawing.Point(col2X, startY); this.labelHuyetAp.Text = "Huyết áp (mmHg):";
            this.txtHuyetAp.Location = new System.Drawing.Point(col2X + 150, startY); this.txtHuyetAp.Name = "txtHuyetAp"; this.txtHuyetAp.Size = new System.Drawing.Size(150, 22); startY += lineHeight;

            this.labelTanSoTho.Location = new System.Drawing.Point(10, startY); this.labelTanSoTho.Text = "Tần số thở (lần/phút):";
            this.txtTanSoTho.Location = new System.Drawing.Point(200, startY); this.txtTanSoTho.Name = "txtTanSoTho"; this.txtTanSoTho.Size = new System.Drawing.Size(150, 22);

            this.labelNhietDo.Location = new System.Drawing.Point(col2X, startY); this.labelNhietDo.Text = "Nhiệt độ (°C):";
            this.txtNhietDo.Location = new System.Drawing.Point(col2X + 150, startY); this.txtNhietDo.Name = "txtNhietDo"; this.txtNhietDo.Size = new System.Drawing.Size(150, 22); startY += lineHeight;

            this.labelSpO2.Location = new System.Drawing.Point(10, startY); this.labelSpO2.Text = "SpO2 (%):";
            this.txtSpO2.Location = new System.Drawing.Point(200, startY); this.txtSpO2.Name = "txtSpO2"; this.txtSpO2.Size = new System.Drawing.Size(150, 22);

            // --- Controls trong tabCSCT (3) ---
            this.tabCSCT.Controls.Add(this.labelCanNang); this.tabCSCT.Controls.Add(this.txtCanNang);
            this.tabCSCT.Controls.Add(this.labelChieuCao); this.tabCSCT.Controls.Add(this.txtChieuCao);
            this.tabCSCT.Controls.Add(this.labelBMI); this.tabCSCT.Controls.Add(this.txtBMI);

            startY = 10;
            this.labelCanNang.Location = new System.Drawing.Point(10, startY); this.labelCanNang.Text = "Cân nặng (kg):";
            this.txtCanNang.Location = new System.Drawing.Point(150, startY); this.txtCanNang.Name = "txtCanNang"; this.txtCanNang.Size = new System.Drawing.Size(150, 22); startY += lineHeight;

            this.labelChieuCao.Location = new System.Drawing.Point(10, startY); this.labelChieuCao.Text = "Chiều cao (cm):";
            this.txtChieuCao.Location = new System.Drawing.Point(150, startY); this.txtChieuCao.Name = "txtChieuCao"; this.txtChieuCao.Size = new System.Drawing.Size(150, 22); startY += lineHeight;

            this.labelBMI.Location = new System.Drawing.Point(10, startY); this.labelBMI.Text = "BMI:";
            this.txtBMI.Location = new System.Drawing.Point(150, startY); this.txtBMI.Name = "txtBMI"; this.txtBMI.Size = new System.Drawing.Size(150, 22);

            // --- Controls trong tabTuanHoan (4) ---
            this.tabTuanHoan.Controls.Add(this.labelTuanHoan); this.tabTuanHoan.Controls.Add(this.rtbTuanHoan);
            this.tabTuanHoan.Controls.Add(this.labelTuanHoanTC); this.tabTuanHoan.Controls.Add(this.txtTuanHoanTinhChatMach);

            startY = 10;
            this.labelTuanHoanTC.Location = new System.Drawing.Point(10, startY); this.labelTuanHoanTC.Text = "Tính chất mạch:";
            this.txtTuanHoanTinhChatMach.Location = new System.Drawing.Point(150, startY); this.txtTuanHoanTinhChatMach.Name = "txtTuanHoanTinhChatMach"; this.txtTuanHoanTinhChatMach.Size = new System.Drawing.Size(730, 22); startY += lineHeight;

            this.labelTuanHoan.Location = new System.Drawing.Point(10, startY); this.labelTuanHoan.Text = "Dấu hiệu khác:";
            this.rtbTuanHoan.Location = new System.Drawing.Point(10, startY + 20); this.rtbTuanHoan.Name = "rtbTuanHoan"; this.rtbTuanHoan.Size = new System.Drawing.Size(880, 320);

            // --- Controls trong tabHoHap (5) ---
            this.tabHoHap.Controls.Add(this.labelHoHap); this.tabHoHap.Controls.Add(this.rtbHoHap);
            this.tabHoHap.Controls.Add(this.labelHoHapThongKhi);
            this.tabHoHap.Controls.Add(this.rtbHoHapCheDoTho);
            this.tabHoHap.Controls.Add(this.rtbHoHapDungTichVT);
            this.tabHoHap.Controls.Add(this.rtbHoHapApLucPS);
            this.tabHoHap.Controls.Add(this.rtbHoHapApLucPEEP);
            this.tabHoHap.Controls.Add(this.txtHoHapTanSoThoMay);
            this.tabHoHap.Controls.Add(this.txtHoHapFIO2);

            this.labelHoHap.Location = new System.Drawing.Point(10, 10); this.labelHoHap.Text = "Hô hấp (Tự thở):";
            this.rtbHoHap.Location = new System.Drawing.Point(10, 30); this.rtbHoHap.Name = "rtbHoHap"; this.rtbHoHap.Size = new System.Drawing.Size(280, 350); this.rtbHoHap.Text = "Tình trạng lồng ngực, nhịp thở, co kéo cơ hô hấp phụ...";

            this.labelHoHapThongKhi.Location = new System.Drawing.Point(320, 10); this.labelHoHapThongKhi.Text = "Thông Khí Cơ Học (Nếu có):";

            this.rtbHoHapCheDoTho.Location = new System.Drawing.Point(320, 30); this.rtbHoHapCheDoTho.Name = "rtbHoHapCheDoTho"; this.rtbHoHapCheDoTho.Size = new System.Drawing.Size(280, 50); this.rtbHoHapCheDoTho.Text = "Chế độ thở được cài đặt:";
            this.rtbHoHapDungTichVT.Location = new System.Drawing.Point(320, 90); this.rtbHoHapDungTichVT.Name = "rtbHoHapDungTichVT"; this.rtbHoHapDungTichVT.Size = new System.Drawing.Size(280, 50); this.rtbHoHapDungTichVT.Text = "Dung tích sống Vt (mL):";

            this.rtbHoHapApLucPS.Location = new System.Drawing.Point(620, 30); this.rtbHoHapApLucPS.Name = "rtbHoHapApLucPS"; this.rtbHoHapApLucPS.Size = new System.Drawing.Size(270, 50); this.rtbHoHapApLucPS.Text = "Áp lực hỗ trợ PS (cmH2O):";
            this.rtbHoHapApLucPEEP.Location = new System.Drawing.Point(620, 90); this.rtbHoHapApLucPEEP.Name = "rtbHoHapApLucPEEP"; this.rtbHoHapApLucPEEP.Size = new System.Drawing.Size(270, 50); this.rtbHoHapApLucPEEP.Text = "Áp lực dương cuối thì thở ra PEEP (cmH2O):";

            this.txtHoHapTanSoThoMay.Location = new System.Drawing.Point(620, 150); this.txtHoHapTanSoThoMay.Name = "txtHoHapTanSoThoMay"; this.txtHoHapTanSoThoMay.Size = new System.Drawing.Size(270, 22); this.txtHoHapTanSoThoMay.Text = "Tần số thở (lần/phút):";
            this.txtHoHapFIO2.Location = new System.Drawing.Point(620, 180); this.txtHoHapFIO2.Name = "txtHoHapFIO2"; this.txtHoHapFIO2.Size = new System.Drawing.Size(270, 22); this.txtHoHapFIO2.Text = "FiO2 (%):";


            // --- Controls trong tabTieuHoa (6) ---
            this.tabTieuHoa.Controls.Add(this.labelTieuHoa);
            this.tabTieuHoa.Controls.Add(this.txtTieuHoaTinhTrangBung);
            this.tabTieuHoa.Controls.Add(this.txtTieuHoaRốiLoạnMuối);
            this.tabTieuHoa.Controls.Add(this.txtTieuHoaDayBung);
            this.tabTieuHoa.Controls.Add(this.txtTieuHoaNon);
            this.tabTieuHoa.Controls.Add(this.txtTieuHoaNhuDongRuot);
            this.tabTieuHoa.Controls.Add(this.txtTieuHoaDaiTien);

            this.labelTieuHoa.Location = new System.Drawing.Point(10, 10); this.labelTieuHoa.Text = "Đánh giá Tiêu Hóa:";

            startY = 30;
            this.txtTieuHoaTinhTrangBung.Location = new System.Drawing.Point(10, startY); this.txtTieuHoaTinhTrangBung.Name = "txtTieuHoaTinhTrangBung"; this.txtTieuHoaTinhTrangBung.Size = new System.Drawing.Size(880, 22); this.txtTieuHoaTinhTrangBung.Text = "Tình trạng bụng:"; startY += lineHeight;

            this.txtTieuHoaRốiLoạnMuối.Location = new System.Drawing.Point(10, startY); this.txtTieuHoaRốiLoạnMuối.Name = "txtTieuHoaRốiLoạnMuối"; this.txtTieuHoaRốiLoạnMuối.Size = new System.Drawing.Size(880, 22); this.txtTieuHoaRốiLoạnMuối.Text = "Rối loạn muối nước:"; startY += lineHeight;

            this.txtTieuHoaDayBung.Location = new System.Drawing.Point(10, startY); this.txtTieuHoaDayBung.Name = "txtTieuHoaDayBung"; this.txtTieuHoaDayBung.Size = new System.Drawing.Size(880, 22); this.txtTieuHoaDayBung.Text = "Đầy bụng, khó tiêu:"; startY += lineHeight;

            this.txtTieuHoaNon.Location = new System.Drawing.Point(10, startY); this.txtTieuHoaNon.Name = "txtTieuHoaNon"; this.txtTieuHoaNon.Size = new System.Drawing.Size(880, 22); this.txtTieuHoaNon.Text = "Nôn (Số lần, tính chất):"; startY += lineHeight;

            this.txtTieuHoaNhuDongRuot.Location = new System.Drawing.Point(10, startY); this.txtTieuHoaNhuDongRuot.Name = "txtTieuHoaNhuDongRuot"; this.txtTieuHoaNhuDongRuot.Size = new System.Drawing.Size(880, 22); this.txtTieuHoaNhuDongRuot.Text = "Nhu động ruột (lần/phút):"; startY += lineHeight;

            this.txtTieuHoaDaiTien.Location = new System.Drawing.Point(10, startY); this.txtTieuHoaDaiTien.Name = "txtTieuHoaDaiTien"; this.txtTieuHoaDaiTien.Size = new System.Drawing.Size(880, 22); this.txtTieuHoaDaiTien.Text = "Đại tiện (số lần, tính chất):";

            // --- Controls trong tabDinhDuong (7) ---
            this.tabDinhDuong.Controls.Add(this.labelDinhDuong);
            this.tabDinhDuong.Controls.Add(this.rtbDinhDuongHauMon);
            this.tabDinhDuong.Controls.Add(this.rtbDinhDuongCheDoAn);
            this.tabDinhDuong.Controls.Add(this.txtDinhDuongTinhTrangAn);

            startY = 10;
            this.labelDinhDuong.Location = new System.Drawing.Point(10, startY); this.labelDinhDuong.Text = "Đánh giá Dinh Dưỡng:"; startY += lineHeight;

            this.rtbDinhDuongHauMon.Location = new System.Drawing.Point(10, startY); this.rtbDinhDuongHauMon.Name = "rtbDinhDuongHauMon"; this.rtbDinhDuongHauMon.Size = new System.Drawing.Size(880, 50); this.rtbDinhDuongHauMon.Text = "Hậu môn nhân tạo:"; startY += 60;

            this.rtbDinhDuongCheDoAn.Location = new System.Drawing.Point(10, startY); this.rtbDinhDuongCheDoAn.Name = "rtbDinhDuongCheDoAn"; this.rtbDinhDuongCheDoAn.Size = new System.Drawing.Size(880, 50); this.rtbDinhDuongCheDoAn.Text = "Chế độ ăn, đường ăn:"; startY += 60;

            this.txtDinhDuongTinhTrangAn.Location = new System.Drawing.Point(10, startY); this.txtDinhDuongTinhTrangAn.Name = "txtDinhDuongTinhTrangAn"; this.txtDinhDuongTinhTrangAn.Size = new System.Drawing.Size(880, 22); this.txtDinhDuongTinhTrangAn.Text = "Tình trạng ăn (ngon/chậm/bỏ):";

            // --- Controls trong tabTietNieu (8) ---
            this.tabTietNieu.Controls.Add(this.labelTietNieu);
            this.tabTietNieu.Controls.Add(this.rtbTietNieu);
            this.tabTietNieu.Controls.Add(this.txtTietNieuMauSacNuocTieu);
            this.tabTietNieu.Controls.Add(this.txtTietNieuSoLuongNuocTieu);
            this.tabTietNieu.Controls.Add(this.txtTietNieuTieuRat);
            this.tabTietNieu.Controls.Add(this.txtTietNieuBoPhanSinhDuc);

            startY = 10;
            this.labelTietNieu.Location = new System.Drawing.Point(10, startY); this.labelTietNieu.Text = "Đánh giá Tiết Niệu - Sinh Dục:"; startY += lineHeight;

            this.rtbTietNieu.Location = new System.Drawing.Point(10, startY); this.rtbTietNieu.Name = "rtbTietNieu"; this.rtbTietNieu.Size = new System.Drawing.Size(880, 50); this.rtbTietNieu.Text = "Hình thức đi tiểu (tự chủ/thông/dẫn lưu):"; startY += 60;

            this.txtTietNieuMauSacNuocTieu.Location = new System.Drawing.Point(10, startY); this.txtTietNieuMauSacNuocTieu.Name = "txtTietNieuMauSacNuocTieu"; this.txtTietNieuMauSacNuocTieu.Size = new System.Drawing.Size(880, 22); this.txtTietNieuMauSacNuocTieu.Text = "Màu sắc nước tiểu:"; startY += lineHeight;

            this.txtTietNieuSoLuongNuocTieu.Location = new System.Drawing.Point(10, startY); this.txtTietNieuSoLuongNuocTieu.Name = "txtTietNieuSoLuongNuocTieu"; this.txtTietNieuSoLuongNuocTieu.Size = new System.Drawing.Size(880, 22); this.txtTietNieuSoLuongNuocTieu.Text = "Số lượng nước tiểu (mL/24h):"; startY += lineHeight;

            this.txtTietNieuTieuRat.Location = new System.Drawing.Point(10, startY); this.txtTietNieuTieuRat.Name = "txtTietNieuTieuRat"; this.txtTietNieuTieuRat.Size = new System.Drawing.Size(880, 22); this.txtTietNieuTieuRat.Text = "Tiểu rắt/buốt:"; startY += lineHeight;

            this.txtTietNieuBoPhanSinhDuc.Location = new System.Drawing.Point(10, startY); this.txtTietNieuBoPhanSinhDuc.Name = "txtTietNieuBoPhanSinhDuc"; this.txtTietNieuBoPhanSinhDuc.Size = new System.Drawing.Size(880, 22); this.txtTietNieuBoPhanSinhDuc.Text = "Bộ phận sinh dục (sưng, viêm...):";

            // --- Controls trong tabThanKinh (9) ---
            this.tabThanKinh.Controls.Add(this.labelThanKinh);
            this.tabThanKinh.Controls.Add(this.rtbThanKinh);
            this.tabThanKinh.Controls.Add(this.txtThanKinhLoiNoi);
            this.tabThanKinh.Controls.Add(this.txtThanKinhYeuLiet);

            startY = 10;
            this.labelThanKinh.Location = new System.Drawing.Point(10, startY); this.labelThanKinh.Text = "Đánh giá Thần Kinh:"; startY += lineHeight;

            this.txtThanKinhLoiNoi.Location = new System.Drawing.Point(10, startY); this.txtThanKinhLoiNoi.Name = "txtThanKinhLoiNoi"; this.txtThanKinhLoiNoi.Size = new System.Drawing.Size(880, 22); this.txtThanKinhLoiNoi.Text = "Lời nói:"; startY += lineHeight;

            this.txtThanKinhYeuLiet.Location = new System.Drawing.Point(10, startY); this.txtThanKinhYeuLiet.Name = "txtThanKinhYeuLiet"; this.txtThanKinhYeuLiet.Size = new System.Drawing.Size(880, 22); this.txtThanKinhYeuLiet.Text = "Yếu/liệt:"; startY += lineHeight;

            this.rtbThanKinh.Location = new System.Drawing.Point(10, startY); this.rtbThanKinh.Name = "rtbThanKinh"; this.rtbThanKinh.Size = new System.Drawing.Size(880, 200); this.rtbThanKinh.Text = "Rối loạn vận động, Dấu hiệu khác:";

            // --- Controls trong tabCoXuongKhop (10) ---
            this.tabCoXuongKhop.Controls.Add(this.labelCoXuongKhop);
            this.tabCoXuongKhop.Controls.Add(this.rtbCoXuongKhop);
            this.tabCoXuongKhop.Controls.Add(this.txtCoXuongKhopGiacNgu);
            this.tabCoXuongKhop.Controls.Add(this.txtCoXuongKhopVanDong);

            startY = 10;
            this.labelCoXuongKhop.Location = new System.Drawing.Point(10, startY); this.labelCoXuongKhop.Text = "Đánh giá Tinh Thần & Cơ Xương Khớp:"; startY += lineHeight;

            this.txtCoXuongKhopGiacNgu.Location = new System.Drawing.Point(10, startY); this.txtCoXuongKhopGiacNgu.Name = "txtCoXuongKhopGiacNgu"; this.txtCoXuongKhopGiacNgu.Size = new System.Drawing.Size(880, 22); this.txtCoXuongKhopGiacNgu.Text = "Giấc ngủ:"; startY += lineHeight;

            this.txtCoXuongKhopVanDong.Location = new System.Drawing.Point(10, startY); this.txtCoXuongKhopVanDong.Name = "txtCoXuongKhopVanDong"; this.txtCoXuongKhopVanDong.Size = new System.Drawing.Size(880, 22); this.txtCoXuongKhopVanDong.Text = "Vận động, cơ xương:"; startY += lineHeight;

            this.rtbCoXuongKhop.Location = new System.Drawing.Point(10, startY); this.rtbCoXuongKhop.Name = "rtbCoXuongKhop"; this.rtbCoXuongKhop.Size = new System.Drawing.Size(880, 200); this.rtbCoXuongKhop.Text = "Khác (vận động, đau...):";

            // --- Controls trong tabNhanDinhKhac (11) ---
            this.tabNhanDinhKhac.Controls.Add(this.labelNhanDinhKhac);
            this.tabNhanDinhKhac.Controls.Add(this.rtbNhanDinhKhac);
            this.tabNhanDinhKhac.Controls.Add(this.rtbNhanDinhVetThuongLoet);
            this.tabNhanDinhKhac.Controls.Add(this.rtbNhanDinhTheoDoiNhapXuat);

            startY = 10;
            this.labelNhanDinhKhac.Location = new System.Drawing.Point(10, startY); this.labelNhanDinhKhac.Text = "11. Nhận Định Khác & Theo Dõi Nhập/Xuất:"; startY += lineHeight;

            this.rtbNhanDinhVetThuongLoet.Location = new System.Drawing.Point(10, startY); this.rtbNhanDinhVetThuongLoet.Name = "rtbNhanDinhVetThuongLoet"; this.rtbNhanDinhVetThuongLoet.Size = new System.Drawing.Size(880, 50); this.rtbNhanDinhVetThuongLoet.Text = "Vết thương loét, Dẫn lưu:"; startY += 60;

            this.rtbNhanDinhKhac.Location = new System.Drawing.Point(10, startY); this.rtbNhanDinhKhac.Name = "rtbNhanDinhKhac"; this.rtbNhanDinhKhac.Size = new System.Drawing.Size(880, 80); this.rtbNhanDinhKhac.Text = "Nhận định khác (Nguy cơ ngã, Canh báo sớm,...)"; startY += 90;

            this.rtbNhanDinhTheoDoiNhapXuat.Location = new System.Drawing.Point(10, startY); this.rtbNhanDinhTheoDoiNhapXuat.Name = "rtbNhanDinhTheoDoiNhapXuat"; this.rtbNhanDinhTheoDoiNhapXuat.Size = new System.Drawing.Size(880, 80); this.rtbNhanDinhTheoDoiNhapXuat.Text = "Theo dõi Nhập/Xuất và Tình trạng xuất:";

            // --- Controls trong tabChanDoanCanThiep (12) ---
            this.tabChanDoanCanThiep.Controls.Add(this.labelChanDoanDD);
            this.tabChanDoanCanThiep.Controls.Add(this.rtbChanDoanDD);
            this.tabChanDoanCanThiep.Controls.Add(this.labelCanThiepDD);
            this.tabChanDoanCanThiep.Controls.Add(this.rtbCanThiepDD);

            startY = 10;
            this.labelChanDoanDD.Location = new System.Drawing.Point(10, startY); this.labelChanDoanDD.Text = "14, 15. Chẩn đoán Điều dưỡng (CBĐD1-4, Mục tiêu):"; startY += 20;
            this.rtbChanDoanDD.Location = new System.Drawing.Point(10, startY); this.rtbChanDoanDD.Name = "rtbChanDoanDD"; this.rtbChanDoanDD.Size = new System.Drawing.Size(870, 150); startY += 160;

            this.labelCanThiepDD.Location = new System.Drawing.Point(10, startY); this.labelCanThiepDD.Text = "16. Can thiệp và Chăm sóc Dinh dưỡng (Thực hiện y lệnh, Chăm sóc...):"; startY += 20;
            this.rtbCanThiepDD.Location = new System.Drawing.Point(10, startY); this.rtbCanThiepDD.Name = "rtbCanThiepDD"; this.rtbCanThiepDD.Size = new System.Drawing.Size(870, 150);


            // 5. THIẾT LẬP NÚT ĐIỀU KHIỂN (Footer)
            this.btnSave.Location = new System.Drawing.Point(730, 690); this.btnSave.Name = "btnSave"; this.btnSave.Size = new System.Drawing.Size(100, 40); this.btnSave.Text = "Lưu Bệnh Nhân"; this.btnSave.UseVisualStyleBackColor = true; this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;

            this.btnCancel.Location = new System.Drawing.Point(838, 690); this.btnCancel.Name = "btnCancel"; this.btnCancel.Size = new System.Drawing.Size(100, 40); this.btnCancel.Text = "Hủy"; this.btnCancel.UseVisualStyleBackColor = true; this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // ... (Phần kết thúc gộp controls) ...
            this.groupBox1.ResumeLayout(false); this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.tabControlMonitoring.ResumeLayout(false);
            this.tabToanTrang.ResumeLayout(false); this.tabToanTrang.PerformLayout();
            this.tabSinhTon.ResumeLayout(false); this.tabSinhTon.PerformLayout();
            this.tabCSCT.ResumeLayout(false); this.tabCSCT.PerformLayout();
            this.tabTuanHoan.ResumeLayout(false); this.tabTuanHoan.PerformLayout();
            this.tabHoHap.ResumeLayout(false); this.tabHoHap.PerformLayout();
            this.tabTieuHoa.ResumeLayout(false); this.tabTieuHoa.PerformLayout();
            this.tabDinhDuong.ResumeLayout(false); this.tabDinhDuong.PerformLayout();
            this.tabTietNieu.ResumeLayout(false); this.tabTietNieu.PerformLayout();
            this.tabThanKinh.ResumeLayout(false); this.tabThanKinh.PerformLayout();
            this.tabCoXuongKhop.ResumeLayout(false); this.tabCoXuongKhop.PerformLayout();
            this.tabNhanDinhKhac.ResumeLayout(false); this.tabNhanDinhKhac.PerformLayout();
            this.tabChanDoanCanThiep.ResumeLayout(false); this.tabChanDoanCanThiep.PerformLayout();
            this.ResumeLayout(false);
        }         
        #endregion
    }
}