namespace beauty_store.ViewQuanLiNguoiDung
{
    partial class DanhSachNhanVien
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.fllEmp = new System.Windows.Forms.FlowLayoutPanel();
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.txtEmp = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.fllEmp.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(85)))), ((int)(((byte)(208)))));
            this.label1.Location = new System.Drawing.Point(118, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(342, 36);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nhập ID/Tên nhân viên";
            // 
            // fllEmp
            // 
            this.fllEmp.AutoScroll = true;
            this.fllEmp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.fllEmp.Controls.Add(this.guna2CustomGradientPanel1);
            this.fllEmp.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.fllEmp.Location = new System.Drawing.Point(62, 111);
            this.fllEmp.Name = "fllEmp";
            this.fllEmp.Padding = new System.Windows.Forms.Padding(30, 30, 30, 50);
            this.fllEmp.Size = new System.Drawing.Size(1167, 751);
            this.fllEmp.TabIndex = 3;
            this.fllEmp.WrapContents = false;
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(207)))), ((int)(((byte)(243)))));
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(33, 33);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(8, 8);
            this.guna2CustomGradientPanel1.TabIndex = 0;
            // 
            // txtEmp
            // 
            this.txtEmp.BorderRadius = 18;
            this.txtEmp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmp.DefaultText = "";
            this.txtEmp.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtEmp.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtEmp.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmp.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmp.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmp.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmp.Location = new System.Drawing.Point(508, 38);
            this.txtEmp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtEmp.Name = "txtEmp";
            this.txtEmp.PlaceholderText = "";
            this.txtEmp.SelectedText = "";
            this.txtEmp.Size = new System.Drawing.Size(671, 41);
            this.txtEmp.TabIndex = 4;
            this.txtEmp.TextChanged += new System.EventHandler(this.txtEmp_TextChanged_1);
            // 
            // DanhSachNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Azure;
            this.Controls.Add(this.txtEmp);
            this.Controls.Add(this.fllEmp);
            this.Controls.Add(this.label1);
            this.Name = "DanhSachNhanVien";
            this.Size = new System.Drawing.Size(1300, 908);
            this.Load += new System.EventHandler(this.DanhSachNhanVien_Load);
            this.fllEmp.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel fllEmp;
        private Guna.UI2.WinForms.Guna2TextBox txtEmp;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
    }
}
