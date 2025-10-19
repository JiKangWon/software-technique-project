namespace beauty_store.ViewQuanLiKho
{
    partial class formTrangChu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formTrangChu));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.btnNhapHang = new System.Windows.Forms.Button();
            this.btnThongKeKho = new System.Windows.Forms.Button();
            this.btnDieuChinhKho = new System.Windows.Forms.Button();
            this.btnCanhBao = new System.Windows.Forms.Button();
            this.guna2ImageButton1 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.pnlHeader.Controls.Add(this.guna2ImageButton1);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1080, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🏭 TRANG CHỦ - QUẢN LÝ KHO";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(252)))));
            this.pnlMain.Controls.Add(this.btnNhapHang);
            this.pnlMain.Controls.Add(this.btnThongKeKho);
            this.pnlMain.Controls.Add(this.btnDieuChinhKho);
            this.pnlMain.Controls.Add(this.btnCanhBao);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 80);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1080, 600);
            this.pnlMain.TabIndex = 1;
            // 
            // btnNhapHang
            // 
            this.btnNhapHang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnNhapHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapHang.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnNhapHang.ForeColor = System.Drawing.Color.White;
            this.btnNhapHang.Location = new System.Drawing.Point(120, 100);
            this.btnNhapHang.Name = "btnNhapHang";
            this.btnNhapHang.Size = new System.Drawing.Size(350, 120);
            this.btnNhapHang.TabIndex = 0;
            this.btnNhapHang.Text = "📦 Nhập hàng";
            this.btnNhapHang.UseVisualStyleBackColor = false;
            this.btnNhapHang.Click += new System.EventHandler(this.btnNhapHang_Click);
            // 
            // btnThongKeKho
            // 
            this.btnThongKeKho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnThongKeKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKeKho.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnThongKeKho.ForeColor = System.Drawing.Color.White;
            this.btnThongKeKho.Location = new System.Drawing.Point(610, 100);
            this.btnThongKeKho.Name = "btnThongKeKho";
            this.btnThongKeKho.Size = new System.Drawing.Size(350, 120);
            this.btnThongKeKho.TabIndex = 1;
            this.btnThongKeKho.Text = "📊 Thống kê kho";
            this.btnThongKeKho.UseVisualStyleBackColor = false;
            this.btnThongKeKho.Click += new System.EventHandler(this.btnThongKeKho_Click_1);
            // 
            // btnDieuChinhKho
            // 
            this.btnDieuChinhKho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnDieuChinhKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDieuChinhKho.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnDieuChinhKho.ForeColor = System.Drawing.Color.White;
            this.btnDieuChinhKho.Location = new System.Drawing.Point(120, 320);
            this.btnDieuChinhKho.Name = "btnDieuChinhKho";
            this.btnDieuChinhKho.Size = new System.Drawing.Size(350, 120);
            this.btnDieuChinhKho.TabIndex = 2;
            this.btnDieuChinhKho.Text = "⚙️ Điều chỉnh tồn kho";
            this.btnDieuChinhKho.UseVisualStyleBackColor = false;
            this.btnDieuChinhKho.Click += new System.EventHandler(this.btnDieuChinhKho_Click_1);
            // 
            // btnCanhBao
            // 
            this.btnCanhBao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnCanhBao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCanhBao.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCanhBao.ForeColor = System.Drawing.Color.White;
            this.btnCanhBao.Location = new System.Drawing.Point(610, 320);
            this.btnCanhBao.Name = "btnCanhBao";
            this.btnCanhBao.Size = new System.Drawing.Size(350, 120);
            this.btnCanhBao.TabIndex = 3;
            this.btnCanhBao.Text = "🚨 Cảnh báo hết hàng / hết hạn";
            this.btnCanhBao.UseVisualStyleBackColor = false;
            this.btnCanhBao.Click += new System.EventHandler(this.btnCanhBao_Click_1);
            // 
            // guna2ImageButton1
            // 
            this.guna2ImageButton1.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.Image = ((System.Drawing.Image)(resources.GetObject("guna2ImageButton1.Image")));
            this.guna2ImageButton1.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton1.ImageRotate = 0F;
            this.guna2ImageButton1.ImageSize = new System.Drawing.Size(75, 75);
            this.guna2ImageButton1.Location = new System.Drawing.Point(992, 3);
            this.guna2ImageButton1.Name = "guna2ImageButton1";
            this.guna2ImageButton1.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.Size = new System.Drawing.Size(76, 71);
            this.guna2ImageButton1.TabIndex = 12;
            this.guna2ImageButton1.Click += new System.EventHandler(this.guna2ImageButton1_Click);
            // 
            // formTrangChu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 680);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "formTrangChu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trang chủ - Quản lý kho";
            this.pnlHeader.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Button btnNhapHang;
        private System.Windows.Forms.Button btnThongKeKho;
        private System.Windows.Forms.Button btnDieuChinhKho;
        private System.Windows.Forms.Button btnCanhBao;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton1;
    }
}
