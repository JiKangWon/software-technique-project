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
using OfficeOpenXml;
using LicenseContext = OfficeOpenXml.LicenseContext; // Thư viện EPPlus

namespace beauty_store.ViewQuanLiKho
{
    public partial class formThongKeKho : Form
    {
        public formThongKeKho()
        {
            InitializeComponent();
            // Thiết lập giấy phép cho EPPlus 5.x
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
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

            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand("sp_ThongKeKho", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NCCID", nccId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@LoaiHangID", lhId ?? (object)DBNull.Value);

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

        private void btnXuatFile_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }

        private void ExportToExcel()
        {
            try
            {
                // Kiểm tra xem có dữ liệu để xuất không
                if (dgvThongKe.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất. Vui lòng thực hiện thống kê trước!");
                    return;
                }

                // Cấu hình EPPlus
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Bỏ qua giấy phép cho mục đích không thương mại

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("ThongKeKho");
                    worksheet.Cells[1, 1].Value = "Mã Hàng";
                    worksheet.Cells[1, 2].Value = "Tên Hàng";
                    worksheet.Cells[1, 3].Value = "Loại Hàng";
                    worksheet.Cells[1, 4].Value = "Số Lượng Tồn";
                    worksheet.Cells[1, 5].Value = "Giá Nhập";
                    worksheet.Cells[1, 6].Value = "Giá Bán";
                    worksheet.Cells[1, 7].Value = "Giá Trị Tồn";

                    // Điền dữ liệu từ DataGridView
                    for (int i = 0; i < dgvThongKe.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvThongKe.Columns.Count; j++)
                        {
                            worksheet.Cells[i + 2, j + 1].Value = dgvThongKe.Rows[i].Cells[j].Value?.ToString() ?? "N/A";
                        }
                    }

                    // Thêm tổng cộng
                    int lastRow = dgvThongKe.Rows.Count + 2;
                    worksheet.Cells[lastRow, 1].Value = "Tổng cộng";
                    worksheet.Cells[lastRow, 4].Value = lblTongTon.Text.Replace("Tổng số lượng tồn: ", "").Trim();
                    worksheet.Cells[lastRow, 7].Value = lblTongGiaTri.Text.Replace("Tổng giá trị tồn: ", "").Trim().Replace(" VNĐ", "");

                    // Định dạng tiêu đề
                    using (var range = worksheet.Cells[1, 1, 1, 7])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    }

                    // Tự động điều chỉnh cột
                    worksheet.Cells[1, 1, lastRow, 7].AutoFitColumns();

                    // Lưu file
                    SaveFileDialog saveFileDialog = new SaveFileDialog
                    {
                        Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*",
                        Title = "Xuất file thống kê",
                        FileName = $"ThongKeKho_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                    };

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        var file = new System.IO.FileInfo(saveFileDialog.FileName);
                        package.SaveAs(file);
                        MessageBox.Show("Xuất file thành công!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất file: {ex.Message}");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cbNhaCungCap.SelectedIndex = 0;
            cbLoaiHang.SelectedIndex = 0;
            dgvThongKe.Rows.Clear();
            lblTongTon.Text = "Tổng số lượng tồn: 0";
            lblTongGiaTri.Text = "Tổng giá trị tồn: 0 VNĐ";
        }
    }
}