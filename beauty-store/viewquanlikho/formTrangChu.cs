using System;
using System.Windows.Forms;
using beauty_store.model;

namespace beauty_store.ViewQuanLiKho
{
    public partial class formTrangChu : Form
    {
        private NhanVien currentNhanVien;

        public formTrangChu()
        {
            InitializeComponent();
        }

        public formTrangChu(NhanVien nhanVien)
        {
            InitializeComponent();
            currentNhanVien = nhanVien;
        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            formNhapHang frm = new formNhapHang(currentNhanVien);
            frm.ShowDialog();
        }



        private void btnThongKeKho_Click_1(object sender, EventArgs e)
        {
            formThongKeKho frm = new formThongKeKho();
            frm.ShowDialog();
        }

        private void btnDieuChinhKho_Click_1(object sender, EventArgs e)
        {
            formDieuChinhTonKho frm = new formDieuChinhTonKho();
            frm.ShowDialog();
        }

        private void btnCanhBao_Click_1(object sender, EventArgs e)
        {
            formCanhBaoHetHang frm = new formCanhBaoHetHang();
            frm.ShowDialog();
        }
    }
}