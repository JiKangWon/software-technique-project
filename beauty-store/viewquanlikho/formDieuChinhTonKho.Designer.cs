using System;
using System.Drawing;
using System.Windows.Forms;

namespace beauty_store.ViewQuanLiKho
{
    partial class formDieuChinhTonKho
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlThongTin;
        private Label lblMaSP;
        private TextBox txtMaSP;
        private Label lblTenSP;
        private TextBox txtTenSP;
        private Label lblSoLuongHienTai;
        private TextBox txtSoLuongHienTai;
        private Label lblSoLuongMoi;
        private NumericUpDown nudSoLuongMoi;
        private Label lblLyDo;
        private TextBox txtLyDo;
        private Button btnTim;
        private Button btnLuu;
        private Button btnLamMoi;
        private DataGridView dgvLichSuDieuChinh;
        private Label lblLichSu;

        private DataGridViewTextBoxColumn colMaSP;
        private DataGridViewTextBoxColumn colTenSP;
        private DataGridViewTextBoxColumn colSLTruoc;
        private DataGridViewTextBoxColumn colSLSau;
        private DataGridViewTextBoxColumn colLyDo;
        private DataGridViewTextBoxColumn colNgayDC;
        private DataGridViewTextBoxColumn colNguoiThucHien;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlThongTin = new System.Windows.Forms.Panel();
            this.lblMaSP = new System.Windows.Forms.Label();
            this.txtMaSP = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.lblTenSP = new System.Windows.Forms.Label();
            this.txtTenSP = new System.Windows.Forms.TextBox();
            this.lblSoLuongHienTai = new System.Windows.Forms.Label();
            this.txtSoLuongHienTai = new System.Windows.Forms.TextBox();
            this.lblSoLuongMoi = new System.Windows.Forms.Label();
            this.nudSoLuongMoi = new System.Windows.Forms.NumericUpDown();
            this.lblLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvLichSuDieuChinh = new System.Windows.Forms.DataGridView();
            this.colMaSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSLTruoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSLSau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLyDo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayDC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNguoiThucHien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblLichSu = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongMoi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuDieuChinh)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 70);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(30, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(391, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "⚙️ ĐIỀU CHỈNH TỒN KHO";
            // 
            // pnlThongTin
            // 
            this.pnlThongTin.BackColor = System.Drawing.Color.White;
            this.pnlThongTin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThongTin.Controls.Add(this.lblMaSP);
            this.pnlThongTin.Controls.Add(this.txtMaSP);
            this.pnlThongTin.Controls.Add(this.btnTim);
            this.pnlThongTin.Controls.Add(this.lblTenSP);
            this.pnlThongTin.Controls.Add(this.txtTenSP);
            this.pnlThongTin.Controls.Add(this.lblSoLuongHienTai);
            this.pnlThongTin.Controls.Add(this.txtSoLuongHienTai);
            this.pnlThongTin.Controls.Add(this.lblSoLuongMoi);
            this.pnlThongTin.Controls.Add(this.nudSoLuongMoi);
            this.pnlThongTin.Controls.Add(this.lblLyDo);
            this.pnlThongTin.Controls.Add(this.txtLyDo);
            this.pnlThongTin.Controls.Add(this.btnLuu);
            this.pnlThongTin.Controls.Add(this.btnLamMoi);
            this.pnlThongTin.Location = new System.Drawing.Point(30, 90);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Size = new System.Drawing.Size(1040, 170);
            this.pnlThongTin.TabIndex = 1;
            // 
            // lblMaSP
            // 
            this.lblMaSP.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaSP.Location = new System.Drawing.Point(30, 25);
            this.lblMaSP.Name = "lblMaSP";
            this.lblMaSP.Size = new System.Drawing.Size(124, 23);
            this.lblMaSP.TabIndex = 0;
            this.lblMaSP.Text = "Mã sản phẩm:";
            // 
            // txtMaSP
            // 
            this.txtMaSP.Location = new System.Drawing.Point(160, 22);
            this.txtMaSP.Name = "txtMaSP";
            this.txtMaSP.Size = new System.Drawing.Size(160, 30);
            this.txtMaSP.TabIndex = 1;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(341, 20);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(84, 32);
            this.btnTim.TabIndex = 2;
            this.btnTim.Text = "🔍 Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click_1);
            // 
            // lblTenSP
            // 
            this.lblTenSP.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenSP.Location = new System.Drawing.Point(471, 25);
            this.lblTenSP.Name = "lblTenSP";
            this.lblTenSP.Size = new System.Drawing.Size(125, 23);
            this.lblTenSP.TabIndex = 3;
            this.lblTenSP.Text = "Tên sản phẩm:";
            // 
            // txtTenSP
            // 
            this.txtTenSP.Location = new System.Drawing.Point(628, 22);
            this.txtTenSP.Name = "txtTenSP";
            this.txtTenSP.ReadOnly = true;
            this.txtTenSP.Size = new System.Drawing.Size(200, 30);
            this.txtTenSP.TabIndex = 4;
            // 
            // lblSoLuongHienTai
            // 
            this.lblSoLuongHienTai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSoLuongHienTai.Location = new System.Drawing.Point(30, 70);
            this.lblSoLuongHienTai.Name = "lblSoLuongHienTai";
            this.lblSoLuongHienTai.Size = new System.Drawing.Size(100, 23);
            this.lblSoLuongHienTai.TabIndex = 5;
            this.lblSoLuongHienTai.Text = "SL hiện tại:";
            // 
            // txtSoLuongHienTai
            // 
            this.txtSoLuongHienTai.Location = new System.Drawing.Point(150, 70);
            this.txtSoLuongHienTai.Name = "txtSoLuongHienTai";
            this.txtSoLuongHienTai.ReadOnly = true;
            this.txtSoLuongHienTai.Size = new System.Drawing.Size(160, 30);
            this.txtSoLuongHienTai.TabIndex = 6;
            // 
            // lblSoLuongMoi
            // 
            this.lblSoLuongMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSoLuongMoi.Location = new System.Drawing.Point(471, 71);
            this.lblSoLuongMoi.Name = "lblSoLuongMoi";
            this.lblSoLuongMoi.Size = new System.Drawing.Size(100, 23);
            this.lblSoLuongMoi.TabIndex = 7;
            this.lblSoLuongMoi.Text = "SL mới:";
            // 
            // nudSoLuongMoi
            // 
            this.nudSoLuongMoi.Location = new System.Drawing.Point(628, 69);
            this.nudSoLuongMoi.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudSoLuongMoi.Name = "nudSoLuongMoi";
            this.nudSoLuongMoi.Size = new System.Drawing.Size(100, 30);
            this.nudSoLuongMoi.TabIndex = 8;
            // 
            // lblLyDo
            // 
            this.lblLyDo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLyDo.Location = new System.Drawing.Point(30, 115);
            this.lblLyDo.Name = "lblLyDo";
            this.lblLyDo.Size = new System.Drawing.Size(100, 23);
            this.lblLyDo.TabIndex = 9;
            this.lblLyDo.Text = "Lý do điều chỉnh:";
            // 
            // txtLyDo
            // 
            this.txtLyDo.Location = new System.Drawing.Point(180, 112);
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.Size = new System.Drawing.Size(350, 30);
            this.txtLyDo.TabIndex = 10;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(600, 110);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(150, 35);
            this.btnLuu.TabIndex = 11;
            this.btnLuu.Text = "💾 Lưu thay đổi";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(770, 110);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(150, 35);
            this.btnLamMoi.TabIndex = 12;
            this.btnLamMoi.Text = "🔄 Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // dgvLichSuDieuChinh
            // 
            this.dgvLichSuDieuChinh.AllowUserToAddRows = false;
            this.dgvLichSuDieuChinh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichSuDieuChinh.ColumnHeadersHeight = 29;
            this.dgvLichSuDieuChinh.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaSP,
            this.colTenSP,
            this.colSLTruoc,
            this.colSLSau,
            this.colLyDo,
            this.colNgayDC,
            this.colNguoiThucHien});
            this.dgvLichSuDieuChinh.Location = new System.Drawing.Point(30, 319);
            this.dgvLichSuDieuChinh.Name = "dgvLichSuDieuChinh";
            this.dgvLichSuDieuChinh.ReadOnly = true;
            this.dgvLichSuDieuChinh.RowHeadersWidth = 51;
            this.dgvLichSuDieuChinh.Size = new System.Drawing.Size(1040, 325);
            this.dgvLichSuDieuChinh.TabIndex = 3;
            // 
            // colMaSP
            // 
            this.colMaSP.HeaderText = "Mã SP";
            this.colMaSP.MinimumWidth = 6;
            this.colMaSP.Name = "colMaSP";
            this.colMaSP.ReadOnly = true;
            // 
            // colTenSP
            // 
            this.colTenSP.HeaderText = "Tên sản phẩm";
            this.colTenSP.MinimumWidth = 6;
            this.colTenSP.Name = "colTenSP";
            this.colTenSP.ReadOnly = true;
            // 
            // colSLTruoc
            // 
            this.colSLTruoc.HeaderText = "SL trước";
            this.colSLTruoc.MinimumWidth = 6;
            this.colSLTruoc.Name = "colSLTruoc";
            this.colSLTruoc.ReadOnly = true;
            // 
            // colSLSau
            // 
            this.colSLSau.HeaderText = "SL sau";
            this.colSLSau.MinimumWidth = 6;
            this.colSLSau.Name = "colSLSau";
            this.colSLSau.ReadOnly = true;
            // 
            // colLyDo
            // 
            this.colLyDo.HeaderText = "Lý do";
            this.colLyDo.MinimumWidth = 6;
            this.colLyDo.Name = "colLyDo";
            this.colLyDo.ReadOnly = true;
            // 
            // colNgayDC
            // 
            this.colNgayDC.HeaderText = "Ngày điều chỉnh";
            this.colNgayDC.MinimumWidth = 6;
            this.colNgayDC.Name = "colNgayDC";
            this.colNgayDC.ReadOnly = true;
            // 
            // colNguoiThucHien
            // 
            this.colNguoiThucHien.HeaderText = "Người thực hiện";
            this.colNguoiThucHien.MinimumWidth = 6;
            this.colNguoiThucHien.Name = "colNguoiThucHien";
            this.colNguoiThucHien.ReadOnly = true;
            // 
            // lblLichSu
            // 
            this.lblLichSu.AutoSize = true;
            this.lblLichSu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLichSu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblLichSu.Location = new System.Drawing.Point(30, 270);
            this.lblLichSu.Name = "lblLichSu";
            this.lblLichSu.Size = new System.Drawing.Size(272, 25);
            this.lblLichSu.TabIndex = 2;
            this.lblLichSu.Text = "📜 Lịch sử điều chỉnh tồn kho";
            // 
            // formDieuChinhTonKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlThongTin);
            this.Controls.Add(this.lblLichSu);
            this.Controls.Add(this.dgvLichSuDieuChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "formDieuChinhTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Điều chỉnh tồn kho";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlThongTin.ResumeLayout(false);
            this.pnlThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongMoi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuDieuChinh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
    }
}
