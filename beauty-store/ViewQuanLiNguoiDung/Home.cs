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
using beauty_store.ViewQuanLiNguoiDung;

namespace beauty_store
{
    public partial class Home : Form
    {
        private NguoiDung quanLi;
        private NhanVien nhanVien;
        private DangNhap dangNhap;
        public Home()
        {
            quanLi = NguoiDungDAO.selectById(1); 
            this.nhanVien = NhanVienDAO.SelectById(quanLi.NguoiDungID);
            InitializeComponent();
            showEmployeeList();
            FillData();
        }
        public Home(NguoiDung quanLi)
        {
            this.quanLi = quanLi;
            this.nhanVien = NhanVienDAO.SelectById(quanLi.NguoiDungID);
            InitializeComponent();
            showEmployeeList();
            FillData();

        }
        public Home(NguoiDung quanLi, DangNhap dangNhap)
        {
            this.quanLi = quanLi;
            this.nhanVien = NhanVienDAO.SelectById(quanLi.NguoiDungID);
            this.dangNhap = dangNhap;
            InitializeComponent();
            showEmployeeList();
            FillData();

        }
        public NguoiDung QuanLi
        {
            get { return quanLi; }
            set { this.quanLi = value; }
        }
        public NhanVien NhanVien
        {
            get { return nhanVien; }
            set { this.nhanVien= value; }
        }
        public Guna.UI2.WinForms.Guna2Panel PanelComponent
        {
            get { return this.pnlComponent; }
            set { this.pnlComponent = value; }
        }
        public void setBorderRadius(UserControl uc)
        {
            guna2Elipse1.TargetControl = pnlComponent;
            guna2Elipse1.BorderRadius = 50;
            guna2Elipse2.TargetControl = uc;
            guna2Elipse2.BorderRadius = 50;
        }
        public void showEmployeeList()
        {
            EmptyData();
            DanhSachNhanVien danhSachNhanVien = new DanhSachNhanVien(this);
            setBorderRadius(danhSachNhanVien);
            danhSachNhanVien.Dock = DockStyle.Fill;
            pnlComponent.Controls.Add(danhSachNhanVien);
        }

        private void Home_Load(object sender, EventArgs e)
        {
            showEmployeeList();
        }
        public void FillData() 
        {
            this.label2.Text = this.quanLi.HoTen;
        }
        public void ThemNhanVien()
        {
            EmptyData();
            ThemNhanVien themNhanVien = new ThemNhanVien(quanLi, this);
            setBorderRadius(themNhanVien);
            themNhanVien.Dock = DockStyle.Fill;
            pnlComponent.Controls.Add(themNhanVien);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ThemNhanVien();
        }

        public void EmptyData()
        {
            pnlComponent.Controls.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DoiThongTin(this.quanLi);
        }

        private void DoiThongTin(NguoiDung nd)
        {
            NhanVien nv = NhanVienDAO.SelectById(nd.NguoiDungID);
            NhanVienJoin nhanVienJoin = new NhanVienJoin(nd, nv);
            SuaThongTinNhanVien suaThongTinNhanVien = new SuaThongTinNhanVien(nhanVienJoin, this);
            EmptyData();
            setBorderRadius(suaThongTinNhanVien);
            suaThongTinNhanVien.Dock = DockStyle.Fill;
            this.pnlComponent.Controls.Add(suaThongTinNhanVien);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DangXuat();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DoiMatKhau(quanLi);
        }
        public void DoiMatKhau(NguoiDung nd)
        {
            EmptyData();
            DoiMatKhau doiMatKhau = new DoiMatKhau(quanLi, this);
            setBorderRadius(doiMatKhau);
            doiMatKhau.Dock = DockStyle.Fill;
            this.pnlComponent.Controls.Add(doiMatKhau);
        }
        public void DangXuat()
        {
            this.Close();
            dangNhap.Show();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            showEmployeeList();
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            this.dangNhap.Exit();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            ThemNhanVien();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            DoiThongTin(this.quanLi);
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            DoiMatKhau(quanLi);
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            DangXuat();
        }
    }
}
