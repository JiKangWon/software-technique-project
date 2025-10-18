using System;
using System.Drawing;
using System.Windows.Forms;
using static Guna.UI2.WinForms.Suite.Descriptions;
using static System.Net.Mime.MediaTypeNames;

namespace beauty_store.ViewQuanLiKho
{
    partial class formCanhBaoHetHang
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTieuDe;
        private Button btnLamMoi;
        private GroupBox groupHetHang;
        private GroupBox groupHetHan;
        private DataGridView dgvHetHang;
        private DataGridView dgvHetHan;

        private DataGridViewTextBoxColumn colMaSP;
        private DataGridViewTextBoxColumn colTenSP;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colNCC;

        private DataGridViewTextBoxColumn colMaSP2;
        private DataGridViewTextBoxColumn colTenSP2;
        private DataGridViewTextBoxColumn colHSD;
        private DataGridViewTextBoxColumn colNCC2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.groupHetHang = new System.Windows.Forms.GroupBox();
            this.dgvHetHang = new System.Windows.Forms.DataGridView();
            this.colMaSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNCC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupHetHan = new System.Windows.Forms.GroupBox();
            this.dgvHetHan = new System.Windows.Forms.DataGridView();
            this.colMaSP2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSP2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHSD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNCC2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupHetHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHetHang)).BeginInit();
            this.groupHetHan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHetHan)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(30, 15, 0, 0);
            this.lblTieuDe.Size = new System.Drawing.Size(1080, 70);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "📢 CẢNH BÁO HÀNG HÓA";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(920, 80);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(130, 40);
            this.btnLamMoi.TabIndex = 1;
            this.btnLamMoi.Text = "🔄 Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // groupHetHang
            // 
            this.groupHetHang.BackColor = System.Drawing.Color.White;
            this.groupHetHang.Controls.Add(this.dgvHetHang);
            this.groupHetHang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupHetHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.groupHetHang.Location = new System.Drawing.Point(30, 130);
            this.groupHetHang.Name = "groupHetHang";
            this.groupHetHang.Size = new System.Drawing.Size(1020, 210);
            this.groupHetHang.TabIndex = 2;
            this.groupHetHang.TabStop = false;
            this.groupHetHang.Text = "📦 Hàng sắp hoặc đã hết";
            // 
            // dgvHetHang
            // 
            this.dgvHetHang.AllowUserToAddRows = false;
            this.dgvHetHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHetHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvHetHang.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHetHang.ColumnHeadersHeight = 29;
            this.dgvHetHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaSP,
            this.colTenSP,
            this.colSoLuong,
            this.colNCC});
            this.dgvHetHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHetHang.GridColor = System.Drawing.Color.LightGray;
            this.dgvHetHang.Location = new System.Drawing.Point(3, 26);
            this.dgvHetHang.Name = "dgvHetHang";
            this.dgvHetHang.ReadOnly = true;
            this.dgvHetHang.RowHeadersVisible = false;
            this.dgvHetHang.RowHeadersWidth = 51;
            this.dgvHetHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHetHang.Size = new System.Drawing.Size(1014, 181);
            this.dgvHetHang.TabIndex = 0;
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
            // colSoLuong
            // 
            this.colSoLuong.HeaderText = "Số lượng tồn";
            this.colSoLuong.MinimumWidth = 6;
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            // 
            // colNCC
            // 
            this.colNCC.HeaderText = "Nhà cung cấp";
            this.colNCC.MinimumWidth = 6;
            this.colNCC.Name = "colNCC";
            this.colNCC.ReadOnly = true;
            // 
            // groupHetHan
            // 
            this.groupHetHan.BackColor = System.Drawing.Color.White;
            this.groupHetHan.Controls.Add(this.dgvHetHan);
            this.groupHetHan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupHetHan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.groupHetHan.Location = new System.Drawing.Point(30, 370);
            this.groupHetHan.Name = "groupHetHan";
            this.groupHetHan.Size = new System.Drawing.Size(1020, 210);
            this.groupHetHan.TabIndex = 3;
            this.groupHetHan.TabStop = false;
            this.groupHetHan.Text = "⏰ Hàng sắp hoặc đã hết hạn";
            // 
            // dgvHetHan
            // 
            this.dgvHetHan.AllowUserToAddRows = false;
            this.dgvHetHan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHetHan.BackgroundColor = System.Drawing.Color.White;
            this.dgvHetHan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHetHan.ColumnHeadersHeight = 29;
            this.dgvHetHan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaSP2,
            this.colTenSP2,
            this.colHSD,
            this.colNCC2});
            this.dgvHetHan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHetHan.GridColor = System.Drawing.Color.LightGray;
            this.dgvHetHan.Location = new System.Drawing.Point(3, 26);
            this.dgvHetHan.Name = "dgvHetHan";
            this.dgvHetHan.ReadOnly = true;
            this.dgvHetHan.RowHeadersVisible = false;
            this.dgvHetHan.RowHeadersWidth = 51;
            this.dgvHetHan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHetHan.Size = new System.Drawing.Size(1014, 181);
            this.dgvHetHan.TabIndex = 0;
            // 
            // colMaSP2
            // 
            this.colMaSP2.HeaderText = "Mã SP";
            this.colMaSP2.MinimumWidth = 6;
            this.colMaSP2.Name = "colMaSP2";
            this.colMaSP2.ReadOnly = true;
            // 
            // colTenSP2
            // 
            this.colTenSP2.HeaderText = "Tên sản phẩm";
            this.colTenSP2.MinimumWidth = 6;
            this.colTenSP2.Name = "colTenSP2";
            this.colTenSP2.ReadOnly = true;
            // 
            // colHSD
            // 
            this.colHSD.HeaderText = "Hạn sử dụng";
            this.colHSD.MinimumWidth = 6;
            this.colHSD.Name = "colHSD";
            this.colHSD.ReadOnly = true;
            // 
            // colNCC2
            // 
            this.colNCC2.HeaderText = "Nhà cung cấp";
            this.colNCC2.MinimumWidth = 6;
            this.colNCC2.Name = "colNCC2";
            this.colNCC2.ReadOnly = true;
            // 
            // formCanhBaoHetHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1080, 620);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.groupHetHang);
            this.Controls.Add(this.groupHetHan);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "formCanhBaoHetHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cảnh báo hàng hóa";
            this.groupHetHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHetHang)).EndInit();
            this.groupHetHan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHetHan)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion
    }
}
