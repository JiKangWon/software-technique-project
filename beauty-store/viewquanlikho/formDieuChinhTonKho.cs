using beauty_store.database;
using beauty_store.model;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace beauty_store.ViewQuanLiKho
{
    public partial class formDieuChinhTonKho : Form
    {
        public formDieuChinhTonKho()
        {
            InitializeComponent();
            LoadLichSu();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtMaSP.Text, out id)) return;

            int newSL = (int)nudSoLuongMoi.Value;
            string lyDo = txtLyDo.Text;

            if (string.IsNullOrEmpty(lyDo))
            {
                MessageBox.Show("Vui lòng nhập lý do!");
                return;
            }

            HangHoaDAO.Adjust(id, newSL, lyDo);
            MessageBox.Show("Điều chỉnh thành công!");
            LoadLichSu();
            btnLamMoi_Click(sender, e);
        }
        private void btnTim_Click_1(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtMaSP.Text, out id)) return;

            var hang = HangHoaDAO.SelectById(id);
            if (hang == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm!");
                return;
            }

            txtTenSP.Text = hang.TenHang;
            txtSoLuongHienTai.Text = hang.SoLuongTon.ToString();
            nudSoLuongMoi.Value = hang.SoLuongTon;
        }



        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaSP.Clear(); txtTenSP.Clear(); txtSoLuongHienTai.Clear(); nudSoLuongMoi.Value = 0; txtLyDo.Clear();
        }

        private void LoadLichSu()
        {
            var audits = AuditHangHoaDAO.SelectAll();
            dgvLichSuDieuChinh.Rows.Clear();
            foreach (var a in audits)
            {
                var hang = HangHoaDAO.SelectById(a.HangID);
                dgvLichSuDieuChinh.Rows.Add(a.HangID, hang?.TenHang, a.OldSoLuong, a.NewSoLuong, a.LyDo, a.ActionTime.ToShortDateString(), a.ActionBy);
            }
        }


    }
}