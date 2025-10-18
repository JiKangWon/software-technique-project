using beauty_store.database;
using beauty_store.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Linq;

namespace beauty_store.ViewQuanLiKho
{
    public partial class formNhapHang : Form
    {
        private List<HangNhap> chiTietTam = new List<HangNhap>();
        private NhanVien currentNhanVien;

        public formNhapHang(NhanVien nhanVien)
        {
            if (nhanVien == null) throw new ArgumentNullException(nameof(nhanVien), "Nhân viên không được null");
            InitializeComponent();
            currentNhanVien = nhanVien;
            LoadNhaCungCap();
            dtpNgayNhap.Value = DateTime.Now;
        }

        private void LoadNhaCungCap()
        {
            var nccs = NhaCungCapDAO.SelectAll();
            cbNhaCungCap.DataSource = nccs;
            cbNhaCungCap.DisplayMember = "Ten";
            cbNhaCungCap.ValueMember = "NCCID";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSP.Text) || string.IsNullOrEmpty(txtTenSP.Text) || nudSoLuong.Value <= 0)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            int maSP;
            if (!int.TryParse(txtMaSP.Text, out maSP))
            {
                MessageBox.Show("Mã SP phải là số!");
                return;
            }

            decimal giaNhap;
            if (!decimal.TryParse(txtGiaNhap.Text, out giaNhap))
            {
                MessageBox.Show("Giá nhập phải là số!");
                return;
            }

            HangHoa hang = HangHoaDAO.SelectById(maSP);
            if (hang == null)
            {
          
                hang = new HangHoa(
                    0, 
                    txtTenSP.Text,
                    (NhaCungCap)cbNhaCungCap.SelectedItem,
                    giaNhap,
                    0, 
                    0, 
                    null, 
                    null, 
                    dtpHSD.Value,
                    txtGhiChu.Text
                );
                hang = HangHoaDAO.Insert(hang); 
            }

            var hn = new HangNhap(0, null, hang, (int)nudSoLuong.Value, giaNhap);
            chiTietTam.Add(hn);

            dgvChiTietNhap.Rows.Add(txtMaSP.Text, txtTenSP.Text, nudSoLuong.Value, txtGiaNhap.Text, dtpNgayNhap.Value.ToShortDateString(), dtpHSD.Value.ToShortDateString(), txtGhiChu.Text);

            decimal tong = chiTietTam.Sum(it => it.SoLuong * it.DonGiaNhap);
            lblTongTien.Text = $"Tổng giá trị nhập: {tong:N0} VNĐ";

            txtMaSP.Clear(); txtTenSP.Clear(); nudSoLuong.Value = 1; txtGiaNhap.Clear(); txtGhiChu.Clear();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (chiTietTam.Count == 0) return;

            var phieu = new PhieuNhapHang(0, currentNhanVien, dtpNgayNhap.Value, txtGhiChu.Text);
            PhieuNhapHangDAO.InsertWithDetails(phieu, chiTietTam);

            MessageBox.Show("Lưu phiếu nhập thành công!");
            chiTietTam.Clear();
            dgvChiTietNhap.Rows.Clear();
            lblTongTien.Text = "Tổng giá trị nhập: 0 VNĐ";
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            chiTietTam.Clear();
            dgvChiTietNhap.Rows.Clear();
            lblTongTien.Text = "Tổng giá trị nhập: 0 VNĐ";

            txtMaSP.Clear();
            txtTenSP.Clear();
            nudSoLuong.Value = 1;
            txtGiaNhap.Clear();
            txtGhiChu.Clear();
            dtpHSD.Value = DateTime.Now;
            cbNhaCungCap.SelectedIndex = -1;

        }
    }
}