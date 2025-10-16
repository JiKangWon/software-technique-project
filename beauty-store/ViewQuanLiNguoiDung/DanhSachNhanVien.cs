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
        private Home home;
        List<NhanVien> listNhanVien;
        public DanhSachNhanVien()
        {
            InitializeComponent();
            listNhanVien = NhanVienDAO.SelectAll();
            setBorderRadius();
        }
        public DanhSachNhanVien(Home home)
        {
            this.home = home;
            InitializeComponent();
            listNhanVien = NhanVienDAO.SelectAll();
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
            foreach (NhanVien nv in listNhanVien)
            {
                NhanVienRow nvRow = new NhanVienRow(nv, home);
                nvRow.Margin = new Padding(0, 0, 0, 20);
                Guna2Elipse ge = new Guna2Elipse();
                ge.TargetControl = nvRow;
                ge.BorderRadius = 15;
                fllEmp.Controls.Add(nvRow);
            }
        }
        private void FillData(List<NhanVien> lstNV)
        {
            EmptyData();
            foreach (NhanVien nv in lstNV)
            {
                NhanVienRow nvRow = new NhanVienRow(nv, home);
                nvRow.Margin = new Padding(0, 0, 0, 20);

                Guna2Elipse ge = new Guna2Elipse();
                ge.TargetControl = nvRow;
                ge.BorderRadius = 15;
                fllEmp.Controls.Add(nvRow);
            }
        }
        private void FillData(NhanVien nhanVien)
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
            findEmp();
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
            List<NhanVien> listFindNV = new List<NhanVien>();
            foreach (NhanVien nv in listNhanVien)
            {
                bool check = int.TryParse(inputData, out int nhanVienID);
                if (check)
                {
                    if(nv.NguoiDung.NguoiDungID == nhanVienID)
                    {
                        listFindNV.Add(nv);
                    }
                }
                else
                {
                    if(nv.NguoiDung.HoTen.Contains(inputData)|| nv.NguoiDung.TK.Contains(inputData))
                    {
                        listFindNV.Add(nv);
                    }
                }
            }
            FillData(listFindNV);
        }

    }
}
