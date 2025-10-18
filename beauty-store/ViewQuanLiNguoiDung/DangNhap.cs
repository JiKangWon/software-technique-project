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
using beauty_store.Style;
using beauty_store.ViewQuanLiKho;
using Guna.UI2.WinForms;

namespace beauty_store.ViewQuanLiNguoiDung
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
            setBorderRadius();
            Style.Style.LocationCenter(this, panel1);
        }

        private void setBorderRadius()
        {
            guna2Elipse1.TargetControl = panel1;
            guna2Elipse1.BorderRadius = 50;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Excute();
        }

        public void Excute()
        {
            string username = txtUser.Text;
            string password = txtPass.Text;
            byte[] mk = NguoiDung.HashPassword(password);
            NguoiDung nguoiDung = NguoiDungDAO.SelectByUsername(username);
            if (nguoiDung == null)
            {
                MessageBox.Show("Username không tồn tại");
                return;
            }
            if (!mk.SequenceEqual(nguoiDung.MK))
            {
                MessageBox.Show("Mật khẩu không chính xác");
                return;
            }

            NhanVien nv = NhanVienDAO.SelectById(nguoiDung.NguoiDungID);
            if (nv == null)
            {
                MessageBox.Show("Không tìm thấy thông tin nhân viên tương ứng với tài khoản này. Vui lòng liên hệ quản lý.");
                return;
            }

            txtUser.Text = "";
            txtPass.Text = "";

            if (nv.QuanLi == null) // Quản lý
            {
                Home home = new Home(nv, this);
                home.Show();
                this.Hide();
            }
            else // Nhân viên kho
            {
                formTrangChu trangChu = new formTrangChu(nv);
                trangChu.Show();
                this.Hide();
            }
        }

        private void DangNhap_Load(object sender, EventArgs e)
        {
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Excute();
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            Exit();
        }

        public void Exit()
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}