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
        private NhanVien nhanVien;
        private Home home;
        public NhanVienRow(NhanVien nhanVien, Home home)
        {
            this.home = home;
            this.nhanVien = nhanVien;
            InitializeComponent();
            InitialStyle();
        }
        public NhanVienRow()
        {
            this.home = null;
            this.nhanVien = null;
            InitializeComponent();
            InitialStyle();
        }
        private void InitialStyle()
        {
            if (nhanVien.QuanLi == null)
            {
                btnEdit.Enabled = false;
                btnOffboard.Enabled = false;
            }
        }
        private void FillData()
        {
            lblName.Text = nhanVien.NguoiDung.HoTen;
            lblGender.Text = (nhanVien.NguoiDung.GioiTinh.ToString().Equals("M")) ? "Nam" : "Nữ";
            lblBrd.Text = nhanVien.NguoiDung.NgSinh.ToString("dd/MM/yyyy");
            lblAddress.Text = nhanVien.NguoiDung.DiaChi;
            lblPnb.Text = nhanVien.NguoiDung.SDT;
            lblAccount.Text = nhanVien.NguoiDung.TK;
            lblHiredDate.Text = nhanVien.NgThue.ToString("dd/MM/yyyy");
            lblSalary.Text = nhanVien.Luong.ToString()+"VNĐ";
            this.btnOffboard.Text = (this.nhanVien.IsActive) ? "Thôi việc" : "Hoàn tác";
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
            nhanVien.IsActive = !nhanVien.IsActive;
            if(!nhanVien.IsActive)
            {
                NhanVienDAO.Offboard(nhanVien.NguoiDung.NguoiDungID, nhanVien.NguoiDung.DiaChi + " xin nghỉ vì công việc cá nhân");
            }
            else
            {
                NhanVienDAO.Update(nhanVien);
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

        private void lblSalary_Click(object sender, EventArgs e)
        {

        }
    }
}
