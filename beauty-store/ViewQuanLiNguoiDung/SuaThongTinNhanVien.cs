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

namespace beauty_store.ViewQuanLiNguoiDung
{
    public partial class SuaThongTinNhanVien : UserControl
    {
        private NhanVienJoin nhanVien;
        private Home home;
        public SuaThongTinNhanVien()
        {
            InitializeComponent();
            cbbGender.Items.Add("M");
            cbbGender.Items.Add("F");
            ShowThongTin();
            InitializeStyle();
        }
        public SuaThongTinNhanVien(NhanVienJoin nhanVien)
        {
            this.nhanVien = nhanVien;
            InitializeComponent();
            cbbGender.Items.Add("M");
            cbbGender.Items.Add("F");
            ShowThongTin();
            InitializeStyle();
        }
        public SuaThongTinNhanVien(NhanVienJoin nhanVien, Home home)
        {
            this.home = home;
            this.nhanVien = nhanVien;
            InitializeComponent();
            cbbGender.Items.Add("M");
            cbbGender.Items.Add("F");
            ShowThongTin();
            InitializeStyle();
        }
        private void InitializeStyle()
        {
            Style.Style.LocationCenterWidth(this, btnSubmit);
            Style.Style.LocationCenterWidth(this, lblTitle);
            Style.Style.LocationCenterWidth(this, label1);
            Style.Style.LocationCenterWidth(this, label2);
            Style.Style.LocationCenterWidth(this, label3);
            Style.Style.LocationCenterWidth(this, label4);
            Style.Style.LocationCenterWidth(this, label5);
            Style.Style.LocationCenterWidth(this, label9);
            Style.Style.LocationCenterWidth(this, txtName);
            Style.Style.LocationCenterWidth(this, txtAddress);
            Style.Style.LocationCenterWidth(this, txtPnb);
            Style.Style.LocationCenterWidth(this, txtSal);
            Style.Style.LocationCenterWidth(this, cbbGender);
            Style.Style.LocationCenterWidth(this, dtpBrd);
            if (nhanVien.QuanLiID == 0)
            {
                this.txtSal.Enabled = false;
            }


        }
        private void SuaThongTinNhanVien_Load(object sender, EventArgs e)
        {

        }
        private void ShowThongTin()
        {
            txtName.Text = nhanVien.HoTen;
            cbbGender.SelectedItem = nhanVien.GioiTinh.ToString();
            dtpBrd.Value = nhanVien.NgSinh;
            txtAddress.Text = nhanVien.DiaChi;
            txtPnb.Text = nhanVien.SDT;
            txtSal.Text = nhanVien.Luong.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Excute();
        }
        private void Excute()
        {
            string name = txtName.Text;
            char gender = cbbGender.SelectedItem.ToString()[0];
            DateTime brd = dtpBrd.Value;
            string address = txtAddress.Text;
            string phone = txtPnb.Text;
            string salary = txtSal.Text;
            bool check = decimal.TryParse(salary, out decimal luong);

            // TODO: validation

            // Update
            nhanVien.HoTen = name;
            nhanVien.GioiTinh = gender;
            nhanVien.NgSinh = brd;
            nhanVien.DiaChi = address;
            nhanVien.SDT = phone;
            nhanVien.Luong = luong;

            NguoiDung nd = new NguoiDung(nhanVien);
            NhanVien nv = new NhanVien(nhanVien);
            NguoiDungDAO.updateWithoutPassword(nd);
            NhanVienDAO.Update(nv);

            MessageBox.Show("Sửa thông tin nhân viên thành công");
            this.home.showEmployeeList();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Excute();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
