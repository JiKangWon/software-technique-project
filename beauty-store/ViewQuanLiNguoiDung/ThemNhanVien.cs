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

namespace beauty_store.ViewQuanLiNguoiDung
{
    public partial class ThemNhanVien : UserControl
    {
        private NguoiDung quanLi;
        private Home home;

        public ThemNhanVien()
        {
            InitializeComponent();
            dtpBrd.CustomFormat = "dd/MM/yyyy";
            cbbGender.Items.Add("M");
            cbbGender.Items.Add("F");

        }
        public ThemNhanVien(NguoiDung quanLi)
        {
            this.quanLi = quanLi;
            InitializeComponent();
            dtpBrd.CustomFormat = "dd/MM/yyyy";
            cbbGender.Items.Add("M");
            cbbGender.Items.Add("F");

        }

        public ThemNhanVien(NguoiDung quanLi, Home home)
        {
            this.quanLi = quanLi;
            this.home = home;
            InitializeComponent();
            dtpBrd.CustomFormat = "dd/MM/yyyy";
            cbbGender.Items.Add("M");
            cbbGender.Items.Add("F");

        }
        private void InitializeStyle()
        {
            Style.Style.LocationCenterWidth(lblTitle);
            Style.Style.LocationCenterWidth(btnSubmit);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Excute();
        }
        private void Excute()
        {
            string hoTen = txtName.Text;
            char gioiTinh = cbbGender.SelectedItem.ToString()[0];
            DateTime ngaySinh = dtpBrd.Value;
            string diaChi = txtAddress.Text;
            string sdt = txtPnb.Text;
            string tk = txtAccount.Text;
            string password = txtPass.Text;
            string confirmPassword = txtCfmPass.Text;
            string salary = txtSal.Text;
            decimal luong;
            Decimal.TryParse(txtSal.Text, out luong);

            byte[] mk = NguoiDung.HashPassword(password);
            // Validation thành công
            NguoiDung nguoiDung = new NguoiDung(hoTen, gioiTinh, ngaySinh, diaChi, sdt, tk, mk);
            if (NguoiDungDAO.insert(nguoiDung) != 1)
            {
                MessageBox.Show("Có lỗi xảy ra khi thêm nhân viên mới!");
                return;
            }
            NhanVien nhanVien = new NhanVien(nguoiDung.NguoiDungID, luong, quanLi.NguoiDungID);
            if (NhanVienDAO.Insert(nhanVien) != 1)
            {
                MessageBox.Show("Có lỗi xảy ra khi thêm nhân viên mới!");
                NguoiDungDAO.delete(nguoiDung.NguoiDungID);
                return;
            }
            MessageBox.Show("Thêm nhân viên mới thành công");
            this.home.showEmployeeList();
        }

        private void ThemNhanVien_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Excute();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
