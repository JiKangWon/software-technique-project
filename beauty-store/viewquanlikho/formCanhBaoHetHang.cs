using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using beauty_store.database;

namespace beauty_store.ViewQuanLiKho
{
    public partial class formCanhBaoHetHang : Form
    {
        public formCanhBaoHetHang()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var conn = DAOConnection.GetConnection())
            {
                conn.Open();

                using (var cmd = new SqlCommand("SELECT * FROM fn_GetHangSapHet()", conn))
                using (var r = cmd.ExecuteReader())
                {
                    dgvHetHang.Rows.Clear();
                    while (r.Read())
                    {
                        dgvHetHang.Rows.Add(r["HangID"], r["TenHang"], r["SoLuongTon"], r["NCC"]);
                    }
                }

                using (var cmd = new SqlCommand("SELECT * FROM fn_GetHangSapHetHan()", conn))
                using (var r = cmd.ExecuteReader())
                {
                    dgvHetHan.Rows.Clear();
                    while (r.Read())
                    {
                        dgvHetHan.Rows.Add(r["HangID"], r["TenHang"], ((DateTime)r["HSD"]).ToShortDateString(), r["NCC"]);
                    }
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}