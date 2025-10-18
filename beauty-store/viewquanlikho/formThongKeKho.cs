using beauty_store.database;
using beauty_store.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace beauty_store.ViewQuanLiKho
{
    public partial class formThongKeKho : Form
    {
        public formThongKeKho()
        {
            InitializeComponent();
            LoadFilters();
        }

        private void LoadFilters()
        {
            var nccs = NhaCungCapDAO.SelectAll();
            nccs.Insert(0, new NhaCungCap(0, "-- Tất cả --"));
            cbNhaCungCap.DataSource = nccs;
            cbNhaCungCap.DisplayMember = "Ten";
            cbNhaCungCap.ValueMember = "NCCID";

            var lhs = LoaiHangDAO.SelectAll();
            lhs.Insert(0, new LoaiHang(0, "-- Tất cả --"));
            cbLoaiHang.DataSource = lhs;
            cbLoaiHang.DisplayMember = "TenLoaiHang";
            cbLoaiHang.ValueMember = "LoaiHangID";
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            int? nccId = (int)cbNhaCungCap.SelectedValue > 0 ? (int?)cbNhaCungCap.SelectedValue : null;
            int? lhId = (int)cbLoaiHang.SelectedValue > 0 ? (int?)cbLoaiHang.SelectedValue : null;
            DateTime? tuNgay = dtpTuNgay.Value.Date;
            DateTime? denNgay = dtpDenNgay.Value.Date;

            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand("sp_ThongKeKho", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NCCID", nccId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@LoaiHangID", lhId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay ?? (object)DBNull.Value);

                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    dgvThongKe.Rows.Clear();
                    int tongTon = 0;
                    decimal tongGiaTri = 0m;

                    while (r.Read())
                    {
                        int slTon = r.GetInt32(r.GetOrdinal("SoLuongTon"));
                        decimal giaTri = r.GetDecimal(r.GetOrdinal("GiaTriTon"));
                        dgvThongKe.Rows.Add(r["HangID"], r["TenHang"], r["TenLoaiHang"], slTon, r["GiaNhap"], r["GiaBan"], giaTri);

                        tongTon += slTon;
                        tongGiaTri += giaTri;
                    }

                    lblTongTon.Text = $"Tổng số lượng tồn: {tongTon}";
                    lblTongGiaTri.Text = $"Tổng giá trị tồn: {tongGiaTri:N0} VNĐ";
                }
            }
        }


        private void btnLamMoi_Click_1(object sender, EventArgs e)
        {
            cbNhaCungCap.SelectedIndex = 0;
            cbLoaiHang.SelectedIndex = 0;
            dtpTuNgay.Value = DateTime.Now;
            dtpDenNgay.Value = DateTime.Now;
            dgvThongKe.Rows.Clear();
            lblTongTon.Text = "Tổng số lượng tồn: 0";
            lblTongGiaTri.Text = "Tổng giá trị tồn: 0 VNĐ";
        }
    }
}