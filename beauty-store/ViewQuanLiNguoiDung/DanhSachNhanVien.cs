using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using beauty_store.database;
using beauty_store.model;
using Guna.UI2.WinForms;

namespace beauty_store.ViewQuanLiNguoiDung
{
    public partial class DanhSachNhanVien : UserControl
    {
        private NguoiDung quanLi;
        private Home home;
        List<NhanVienJoin> listNhanVien;
        public DanhSachNhanVien()
        {
            InitializeComponent();
            listNhanVien = NhanVienJoinDAO.SelectAll();
            setBorderRadius();
        }
        public DanhSachNhanVien(NguoiDung quanLi)
        {
            this.quanLi = quanLi;
            InitializeComponent();
            listNhanVien = NhanVienJoinDAO.SelectAll();
            setBorderRadius();
        }
        public DanhSachNhanVien(Home home)
        {
            this.quanLi = home.QuanLi;
            this.home = home;
            InitializeComponent();
            listNhanVien = NhanVienJoinDAO.SelectAll();
            setBorderRadius();
        }
        private void setBorderRadius()
        {
            guna2Elipse1.TargetControl = this.fllEmp;
            guna2Elipse1.BorderRadius = 40;
        }
        private void DanhSachNhanVien_Load(object sender, EventArgs e)
        {
            FillData();
        }
        private void FillData()
        {
            EmptyData();
            foreach (NhanVienJoin nv in listNhanVien)
            {
                NhanVienRow nvRow = new NhanVienRow(nv, home);
                nvRow.Margin = new Padding(0, 0, 0, 20);
                Guna2Elipse ge = new Guna2Elipse();
                ge.TargetControl = nvRow;
                ge.BorderRadius = 15;
                fllEmp.Controls.Add(nvRow);
            }
        }
        private void FillData(List<NhanVienJoin> lstNV)
        {
            EmptyData();
            foreach (NhanVienJoin nv in lstNV)
            {
                NhanVienRow nvRow = new NhanVienRow(nv, home);
                nvRow.Margin = new Padding(0, 0, 0, 20);

                Guna2Elipse ge = new Guna2Elipse();
                ge.TargetControl = nvRow;
                ge.BorderRadius = 15;
                fllEmp.Controls.Add(nvRow);
            }
        }
        private void FillData(NhanVienJoin nhanVien)
        {
            EmptyData();
            NhanVienRow nvRow = new NhanVienRow(nhanVien, home);
            nvRow.Margin = new Padding(0, 0, 0, 20);

            Guna2Elipse ge = new Guna2Elipse();
            ge.TargetControl = nvRow;
            ge.BorderRadius = 15;
            fllEmp.Controls.Add(nvRow);
        }
        private void EmptyData()
        {
            fllEmp.Controls.Clear();
        }
        private void txtEmp_TextChanged(object sender, EventArgs e)
        {
            string inputID = txtEmp.Text;
            if(inputID=="")
            {
                FillData();
                return;
            }

            bool check = int.TryParse(inputID, out int nhanVienID);
            if (check) { 
                NhanVienJoin nhanVien = NhanVienJoinDAO.SelectById(nhanVienID);
                if (nhanVien != null) {
                    FillData(nhanVien);
                } else
                {
                    EmptyData();
                }
            } else
            {
                EmptyData();
            }
        }

        private void txtEmp_TextChanged_1(object sender, EventArgs e)
        {
            findEmp();
        }
        private void findEmp()
        {
            string inputData = txtEmp.Text;
            if (inputData == "")
            {
                FillData();
                return;
            }
            List<NhanVienJoin> listFindNV = new List<NhanVienJoin>();
            foreach (NhanVienJoin nv in listNhanVien)
            {
                bool check = int.TryParse(inputData, out int nhanVienID);
                if (check)
                {
                    if(nv.NhanVienID == nhanVienID)
                    {
                        listFindNV.Add(nv);
                    }
                }
                else
                {
                    if(nv.HoTen.Contains(inputData)|| nv.Username.Contains(inputData))
                    {
                        listFindNV.Add(nv);
                    }
                }
            }
            FillData(listFindNV);
        }

    }
}
