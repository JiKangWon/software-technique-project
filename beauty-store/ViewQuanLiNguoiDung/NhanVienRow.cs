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
    public partial class NhanVienRow : UserControl
    {
        private NhanVienJoin nhanVien;
        private Home home;
        public NhanVienRow()
        {
            this.home = null;
            this.nhanVien = null;
            InitializeComponent();
        }
        public NhanVienRow(NhanVienJoin nhanVien)
        {
            this.nhanVien = nhanVien;
            this.home = null;
            InitializeComponent();
            FillData();
        }
        public NhanVienRow(NhanVienJoin nhanVien, Home home)
        {
            this.nhanVien = nhanVien;
            this.home = home;
            InitializeComponent();
            FillData();
        }

        private void FillData()
        {
            lblName.Text = nhanVien.HoTen;
            lblGender.Text = (nhanVien.GioiTinh.ToString().Equals("M")) ? "Nam" : "Nữ";
            lblBrd.Text = nhanVien.NgSinh.ToString("dd/MM/yyyy");
            lblAddress.Text = nhanVien.DiaChi;
            lblPnb.Text = nhanVien.SDT;
            lblAccount.Text = nhanVien.Username;
            lblHiredDate.Text = nhanVien.NgayThue.ToString("dd/MM/yyyy");
            lblSalary.Text = nhanVien.Luong.ToString()+"VNĐ";
            this.btnSoftDel.Text = (this.nhanVien.IsActive == 1) ? "Thôi việc" : "Hoàn tác";
        }

        private void NhanVienRow_Load(object sender, EventArgs e)
        {
            FillData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SuaNhanVien();
        }
        private void SuaNhanVien()
        {
            this.home.PanelComponent.Controls.Clear();
            SuaThongTinNhanVien suaThongTin = new SuaThongTinNhanVien(nhanVien, home);
            suaThongTin.Dock = DockStyle.Fill;
            this.home.PanelComponent.Controls.Add(suaThongTin);

        }
        private void btnSoftDel_Click(object sender, EventArgs e)
        {
            changeActive();
        }
        private void changeActive()
        {
            nhanVien.IsActive = (nhanVien.IsActive + 1) % 2;
            NhanVien nv = new NhanVien(nhanVien);
            if(nhanVien.IsActive == 0)
            {
                NhanVienDAO.Offboard(nv.NhanVienID, nhanVien.HoTen + " xin nghỉ vì công việc cá nhân");
            }
            else
            {
                NhanVienDAO.Update(nv);
            }
               FillData();
        }

        private void btnSoftDel_Click_1(object sender, EventArgs e)
        {
            changeActive();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SuaNhanVien();
        }

        private void lblHiredDate_Click(object sender, EventArgs e)
        {

        }
    }
}
