using System.Drawing;
using System.Windows.Forms;

namespace BVUB_PhieuTheoDoi
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.dgvTheoDoi = new System.Windows.Forms.DataGridView();
            this.cmbMaBenhNhan = new System.Windows.Forms.ComboBox();
            this.txtMaBenhNhan = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.txtTuoi = new System.Windows.Forms.TextBox();
            this.txtPhong = new System.Windows.Forms.TextBox();
            this.txtGiuong = new System.Windows.Forms.TextBox();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.txtGioiTinh = new System.Windows.Forms.TextBox();
            this.txtChanDoan = new System.Windows.Forms.TextBox();
            this.txtTienSuDiUng = new System.Windows.Forms.TextBox();
            this.chkDiUngCo = new System.Windows.Forms.CheckBox();
            this.chkDiUngKhong = new System.Windows.Forms.CheckBox();
            this.rtbChanDoanDD = new System.Windows.Forms.RichTextBox();
            this.rtbCanThiepDD = new System.Windows.Forms.RichTextBox();
            this.btnAddPatient = new System.Windows.Forms.Button();
            this.btnUpdatePatient = new System.Windows.Forms.Button();
            this.btnResetColumns = new System.Windows.Forms.Button();
            this.lblMaBenhNhan = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblTuoi = new System.Windows.Forms.Label();
            this.lblPhong = new System.Windows.Forms.Label();
            this.lblGiuong = new System.Windows.Forms.Label();
            this.lblChanDoan = new System.Windows.Forms.Label();
            this.lblTienSuDiUng = new System.Windows.Forms.Label();
            this.lblChanDoanHeader = new System.Windows.Forms.Label();
            this.lblCanThiepHeader = new System.Windows.Forms.Label();
            this.groupBoxPatientInfo = new System.Windows.Forms.GroupBox();
            this.groupBoxDiagnosis = new System.Windows.Forms.GroupBox();
            this.btnReport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoDoi)).BeginInit();
            this.groupBoxPatientInfo.SuspendLayout();
            this.groupBoxDiagnosis.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTheoDoi
            // 
            this.dgvTheoDoi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTheoDoi.Location = new System.Drawing.Point(12, 170);
            this.dgvTheoDoi.Name = "dgvTheoDoi";
            this.dgvTheoDoi.Size = new System.Drawing.Size(1000, 350);
            this.dgvTheoDoi.TabIndex = 0;
            // 
            // cmbMaBenhNhan
            // 
            this.cmbMaBenhNhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaBenhNhan.FormattingEnabled = true;
            this.cmbMaBenhNhan.Location = new System.Drawing.Point(90, 20);
            this.cmbMaBenhNhan.Name = "cmbMaBenhNhan";
            this.cmbMaBenhNhan.Size = new System.Drawing.Size(150, 21);
            this.cmbMaBenhNhan.TabIndex = 1;
            // 
            // txtMaBenhNhan
            // 
            this.txtMaBenhNhan.Location = new System.Drawing.Point(90, 20);
            this.txtMaBenhNhan.Name = "txtMaBenhNhan";
            this.txtMaBenhNhan.ReadOnly = true;
            this.txtMaBenhNhan.Size = new System.Drawing.Size(150, 20);
            this.txtMaBenhNhan.TabIndex = 1;
            this.txtMaBenhNhan.Visible = false;
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(340, 20);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.ReadOnly = true;
            this.txtHoTen.Size = new System.Drawing.Size(200, 20);
            this.txtHoTen.TabIndex = 2;
            // 
            // txtTuoi
            // 
            this.txtTuoi.Location = new System.Drawing.Point(621, 20);
            this.txtTuoi.Name = "txtTuoi";
            this.txtTuoi.ReadOnly = true;
            this.txtTuoi.Size = new System.Drawing.Size(50, 20);
            this.txtTuoi.TabIndex = 3;
            // 
            // txtPhong
            // 
            this.txtPhong.Location = new System.Drawing.Point(90, 50);
            this.txtPhong.Name = "txtPhong";
            this.txtPhong.ReadOnly = true;
            this.txtPhong.Size = new System.Drawing.Size(150, 20);
            this.txtPhong.TabIndex = 4;
            // 
            // txtGiuong
            // 
            this.txtGiuong.Location = new System.Drawing.Point(340, 50);
            this.txtGiuong.Name = "txtGiuong";
            this.txtGiuong.ReadOnly = true;
            this.txtGiuong.Size = new System.Drawing.Size(50, 20);
            this.txtGiuong.TabIndex = 5;

            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Location = new System.Drawing.Point(700, 50);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(65, 17);
            this.lblGioiTinh.Text = "Giới Tính:";

            // TextBox
            this.txtGioiTinh.Location = new System.Drawing.Point(770, 47); // Sát label
            this.txtGioiTinh.Name = "txtGioiTinh";
            this.txtGioiTinh.Size = new System.Drawing.Size(80, 22);
            this.txtGioiTinh.ReadOnly = true; // Là trường chỉ để xem
            this.txtGioiTinh.BackColor = System.Drawing.SystemColors.Window;

            // 
            // txtChanDoan
            // 
            this.txtChanDoan.Location = new System.Drawing.Point(90, 80);
            this.txtChanDoan.Name = "txtChanDoan";
            this.txtChanDoan.ReadOnly = true;
            this.txtChanDoan.Size = new System.Drawing.Size(450, 20);
            this.txtChanDoan.TabIndex = 6;
            // 
            // txtTienSuDiUng
            // 
            this.txtTienSuDiUng.Location = new System.Drawing.Point(340, 110);
            this.txtTienSuDiUng.Name = "txtTienSuDiUng";
            this.txtTienSuDiUng.ReadOnly = true;
            this.txtTienSuDiUng.Size = new System.Drawing.Size(200, 20);
            this.txtTienSuDiUng.TabIndex = 9;
            // 
            // chkDiUngCo
            // 
            this.chkDiUngCo.AutoSize = true;
            this.chkDiUngCo.Enabled = false;
            this.chkDiUngCo.Location = new System.Drawing.Point(190, 112);
            this.chkDiUngCo.Name = "chkDiUngCo";
            this.chkDiUngCo.Size = new System.Drawing.Size(39, 17);
            this.chkDiUngCo.TabIndex = 7;
            this.chkDiUngCo.Text = "Có";
            this.chkDiUngCo.UseVisualStyleBackColor = true;
            // 
            // chkDiUngKhong
            // 
            this.chkDiUngKhong.AutoSize = true;
            this.chkDiUngKhong.Enabled = false;
            this.chkDiUngKhong.Location = new System.Drawing.Point(250, 112);
            this.chkDiUngKhong.Name = "chkDiUngKhong";
            this.chkDiUngKhong.Size = new System.Drawing.Size(57, 17);
            this.chkDiUngKhong.TabIndex = 8;
            this.chkDiUngKhong.Text = "Không";
            this.chkDiUngKhong.UseVisualStyleBackColor = true;
            // 
            // rtbChanDoanDD
            // 
            this.rtbChanDoanDD.Location = new System.Drawing.Point(10, 35);
            this.rtbChanDoanDD.Name = "rtbChanDoanDD";
            this.rtbChanDoanDD.ReadOnly = true;
            this.rtbChanDoanDD.Size = new System.Drawing.Size(480, 100);
            this.rtbChanDoanDD.TabIndex = 10;
            this.rtbChanDoanDD.Text = "";
            // 
            // rtbCanThiepDD
            // 
            this.rtbCanThiepDD.Location = new System.Drawing.Point(510, 35);
            this.rtbCanThiepDD.Name = "rtbCanThiepDD";
            this.rtbCanThiepDD.ReadOnly = true;
            this.rtbCanThiepDD.Size = new System.Drawing.Size(480, 100);
            this.rtbCanThiepDD.TabIndex = 11;
            this.rtbCanThiepDD.Text = "";
            // 
            // btnAddPatient
            // 
            this.btnAddPatient.Location = new System.Drawing.Point(12, 535);
            this.btnAddPatient.Name = "btnAddPatient";
            this.btnAddPatient.Size = new System.Drawing.Size(120, 30);
            this.btnAddPatient.TabIndex = 12;
            this.btnAddPatient.Text = "Thêm Bệnh Nhân";
            this.btnAddPatient.UseVisualStyleBackColor = true;
            this.btnAddPatient.Click += new System.EventHandler(this.btnAddPatient_Click_1);
            // 
            // btnUpdatePatient
            // 
            this.btnUpdatePatient.Location = new System.Drawing.Point(138, 535);
            this.btnUpdatePatient.Name = "btnUpdatePatient";
            this.btnUpdatePatient.Size = new System.Drawing.Size(120, 30);
            this.btnUpdatePatient.TabIndex = 13;
            this.btnUpdatePatient.Text = "Sửa Phiếu Theo Dõi";
            this.btnUpdatePatient.UseVisualStyleBackColor = true;
            this.btnUpdatePatient.Click += new System.EventHandler(this.btnUpdatePatient_Click);
            // 
            // btnResetColumns
            // 
            this.btnResetColumns.Location = new System.Drawing.Point(264, 535);
            this.btnResetColumns.Name = "btnResetColumns";
            this.btnResetColumns.Size = new System.Drawing.Size(120, 30);
            this.btnResetColumns.TabIndex = 14;
            this.btnResetColumns.Text = "Tải Lại Dữ Liệu";
            this.btnResetColumns.UseVisualStyleBackColor = true;
            // 
            // lblMaBenhNhan
            // 
            this.lblMaBenhNhan.AutoSize = true;
            this.lblMaBenhNhan.Location = new System.Drawing.Point(15, 23);
            this.lblMaBenhNhan.Name = "lblMaBenhNhan";
            this.lblMaBenhNhan.Size = new System.Drawing.Size(43, 13);
            this.lblMaBenhNhan.TabIndex = 10;
            this.lblMaBenhNhan.Text = "Mã BN:";
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(280, 23);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(46, 13);
            this.lblHoTen.TabIndex = 11;
            this.lblHoTen.Text = "Họ Tên:";
            // 
            // lblTuoi
            // 
            this.lblTuoi.AutoSize = true;
            this.lblTuoi.Location = new System.Drawing.Point(570, 23);
            this.lblTuoi.Name = "lblTuoi";
            this.lblTuoi.Size = new System.Drawing.Size(31, 13);
            this.lblTuoi.TabIndex = 12;
            this.lblTuoi.Text = "Tuổi:";
            // 
            // lblPhong
            // 
            this.lblPhong.AutoSize = true;
            this.lblPhong.Location = new System.Drawing.Point(15, 53);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Size = new System.Drawing.Size(41, 13);
            this.lblPhong.TabIndex = 13;
            this.lblPhong.Text = "Phòng:";
            // 
            // lblGiuong
            // 
            this.lblGiuong.AutoSize = true;
            this.lblGiuong.Location = new System.Drawing.Point(280, 53);
            this.lblGiuong.Name = "lblGiuong";
            this.lblGiuong.Size = new System.Drawing.Size(44, 13);
            this.lblGiuong.TabIndex = 14;
            this.lblGiuong.Text = "Giường:";
            // 
            // lblChanDoan
            // 
            this.lblChanDoan.AutoSize = true;
            this.lblChanDoan.Location = new System.Drawing.Point(15, 83);
            this.lblChanDoan.Name = "lblChanDoan";
            this.lblChanDoan.Size = new System.Drawing.Size(63, 13);
            this.lblChanDoan.TabIndex = 15;
            this.lblChanDoan.Text = "Chẩn đoán:";
            // 
            // lblTienSuDiUng
            // 
            this.lblTienSuDiUng.AutoSize = true;
            this.lblTienSuDiUng.Location = new System.Drawing.Point(15, 113);
            this.lblTienSuDiUng.Name = "lblTienSuDiUng";
            this.lblTienSuDiUng.Size = new System.Drawing.Size(79, 13);
            this.lblTienSuDiUng.TabIndex = 16;
            this.lblTienSuDiUng.Text = "Tiền sử Dị ứng:";
            // 
            // lblChanDoanHeader
            // 
            this.lblChanDoanHeader.AutoSize = true;
            this.lblChanDoanHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChanDoanHeader.Location = new System.Drawing.Point(15, 19);
            this.lblChanDoanHeader.Name = "lblChanDoanHeader";
            this.lblChanDoanHeader.Size = new System.Drawing.Size(164, 13);
            this.lblChanDoanHeader.TabIndex = 12;
            this.lblChanDoanHeader.Text = "15. Chẩn đoán Điều dưỡng:";
            // 
            // lblCanThiepHeader
            // 
            this.lblCanThiepHeader.AutoSize = true;
            this.lblCanThiepHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCanThiepHeader.Location = new System.Drawing.Point(515, 19);
            this.lblCanThiepHeader.Name = "lblCanThiepHeader";
            this.lblCanThiepHeader.Size = new System.Drawing.Size(156, 13);
            this.lblCanThiepHeader.TabIndex = 13;
            this.lblCanThiepHeader.Text = "16. Can thiệp Điều dưỡng:";
            // 
            // groupBoxPatientInfo
            // 
            this.groupBoxPatientInfo.Controls.Add(this.cmbMaBenhNhan);
            this.groupBoxPatientInfo.Controls.Add(this.txtMaBenhNhan);
            this.groupBoxPatientInfo.Controls.Add(this.txtHoTen);
            this.groupBoxPatientInfo.Controls.Add(this.txtTuoi);
            this.groupBoxPatientInfo.Controls.Add(this.txtPhong);
            this.groupBoxPatientInfo.Controls.Add(this.txtGiuong);
            this.groupBoxPatientInfo.Controls.Add(this.lblGioiTinh);
            this.groupBoxPatientInfo.Controls.Add(this.txtGioiTinh);
            this.groupBoxPatientInfo.Controls.Add(this.txtChanDoan);
            this.groupBoxPatientInfo.Controls.Add(this.txtTienSuDiUng);
            this.groupBoxPatientInfo.Controls.Add(this.chkDiUngCo);
            this.groupBoxPatientInfo.Controls.Add(this.chkDiUngKhong);
            this.groupBoxPatientInfo.Controls.Add(this.lblMaBenhNhan);
            this.groupBoxPatientInfo.Controls.Add(this.lblHoTen);
            this.groupBoxPatientInfo.Controls.Add(this.lblTuoi);
            this.groupBoxPatientInfo.Controls.Add(this.lblPhong);
            this.groupBoxPatientInfo.Controls.Add(this.lblGiuong);
            this.groupBoxPatientInfo.Controls.Add(this.lblChanDoan);
            this.groupBoxPatientInfo.Controls.Add(this.lblTienSuDiUng);
            this.groupBoxPatientInfo.Location = new System.Drawing.Point(12, 12);
            this.groupBoxPatientInfo.Name = "groupBoxPatientInfo";
            this.groupBoxPatientInfo.Size = new System.Drawing.Size(1000, 145);
            this.groupBoxPatientInfo.TabIndex = 15;
            this.groupBoxPatientInfo.TabStop = false;
            this.groupBoxPatientInfo.Text = "Thông tin Hành chính Bệnh nhân";
            // 
            // groupBoxDiagnosis
            // 
            this.groupBoxDiagnosis.Controls.Add(this.rtbChanDoanDD);
            this.groupBoxDiagnosis.Controls.Add(this.rtbCanThiepDD);
            this.groupBoxDiagnosis.Controls.Add(this.lblChanDoanHeader);
            this.groupBoxDiagnosis.Controls.Add(this.lblCanThiepHeader);
            this.groupBoxDiagnosis.Location = new System.Drawing.Point(12, 575);
            this.groupBoxDiagnosis.Name = "groupBoxDiagnosis";
            this.groupBoxDiagnosis.Size = new System.Drawing.Size(1000, 145);
            this.groupBoxDiagnosis.TabIndex = 16;
            this.groupBoxDiagnosis.TabStop = false;
            this.groupBoxDiagnosis.Text = "Chẩn đoán và Can thiệp Điều dưỡng";
            // 
            // btnReport
            // 
            this.btnReport.Location = new System.Drawing.Point(390, 535);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(120, 30);
            this.btnReport.TabIndex = 17;
            this.btnReport.Text = "In Báo Cáo";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1024, 736);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.groupBoxDiagnosis);
            this.Controls.Add(this.groupBoxPatientInfo);
            this.Controls.Add(this.btnResetColumns);
            this.Controls.Add(this.btnUpdatePatient);
            this.Controls.Add(this.btnAddPatient);
            this.Controls.Add(this.dgvTheoDoi);
            this.Name = "Form1";
            this.Text = "A";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoDoi)).EndInit();
            this.groupBoxPatientInfo.ResumeLayout(false);
            this.groupBoxPatientInfo.PerformLayout();
            this.groupBoxDiagnosis.ResumeLayout(false);
            this.groupBoxDiagnosis.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        // KHU VỰC KHAI BÁO BIẾN
        private System.Windows.Forms.DataGridView dgvTheoDoi;
        private System.Windows.Forms.ComboBox cmbMaBenhNhan; // ComboBox Mã BN
        private System.Windows.Forms.TextBox txtMaBenhNhan; // TextBox hiển thị Mã BN đã chọn
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtTuoi;
        private System.Windows.Forms.TextBox txtPhong;
        private System.Windows.Forms.TextBox txtGiuong;
        private System.Windows.Forms.TextBox txtChanDoan;
        private System.Windows.Forms.TextBox txtTienSuDiUng;
        private System.Windows.Forms.CheckBox chkDiUngCo;
        private System.Windows.Forms.CheckBox chkDiUngKhong;
        private System.Windows.Forms.RichTextBox rtbChanDoanDD;
        private System.Windows.Forms.RichTextBox rtbCanThiepDD;
        private System.Windows.Forms.Button btnAddPatient;
        private System.Windows.Forms.Button btnUpdatePatient;
        private System.Windows.Forms.Button btnResetColumns;
        private System.Windows.Forms.Label lblMaBenhNhan;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblTuoi;
        private System.Windows.Forms.Label lblPhong;
        private System.Windows.Forms.Label lblGiuong;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.TextBox txtGioiTinh;
        private System.Windows.Forms.Label lblChanDoan;
        private System.Windows.Forms.Label lblTienSuDiUng;
        private System.Windows.Forms.Label lblChanDoanHeader;
        private System.Windows.Forms.Label lblCanThiepHeader;
        private System.Windows.Forms.GroupBox groupBoxPatientInfo;
        private System.Windows.Forms.GroupBox groupBoxDiagnosis;
        private Button btnReport;
    }
}