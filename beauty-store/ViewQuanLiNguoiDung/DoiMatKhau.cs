using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using beauty_store.database;
using beauty_store.model;
using beauty_store.util;

namespace beauty_store.ViewQuanLiNguoiDung
{
    public partial class DoiMatKhau : UserControl
    {
        private NhanVien nhanVien;
        private Home home;
        public DoiMatKhau(NhanVien nhanVien, Home home)
        {
            this.nhanVien = nhanVien;
            this.home = home;
            InitializeComponent();
        }
        public DoiMatKhau()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChangePassword(); 
        }

        private void ChangePassword()
        {
            string oldPassword = txtOld.Text;
            string newPassword = txtNew.Text;
            string cfmPassword = txtCfm.Text;
            byte[] mkCu = NguoiDung.HashPassword(oldPassword);
            if (!mkCu.SequenceEqual(nhanVien.NguoiDung.MK))
            {
                MessageBox.Show("Mật khẩu cũ không đúng");
                return;
            }
            if (!newPassword.Equals(cfmPassword))
            {
                MessageBox.Show("Mật khẩu mới không khớp");
                return;
            }
            byte[] mkMoi = NguoiDung.HashPassword(cfmPassword);
            nhanVien.NguoiDung.MK = mkMoi;
            NguoiDungDAO.Update(nhanVien.NguoiDung);
            MessageBox.Show("Đổi mật khẩu thành công");
            this.home.DangXuat();
        }

        private void DoiMatKhau_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            ChangePassword();
        }
    }
}
