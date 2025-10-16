using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using beauty_store.model;

namespace beauty_store.database
{
    internal class PhieuNhapHangDAO
    {
        public static List<PhieuNhapHang> SelectAll()
        {
            var list = new List<PhieuNhapHang>();
            string sql = "SELECT ID, IDHangNhap, NhanVienID, NgayNhap, SoLuong, DonGiaNhap, GhiChu FROM Phieu_Nhap_Hang";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new PhieuNhapHang(
                            r.GetInt32(r.GetOrdinal("ID")),
                            r.GetInt32(r.GetOrdinal("IDHangNhap")),
                            r.GetInt32(r.GetOrdinal("NhanVienID")),
                            r.GetDateTime(r.GetOrdinal("NgayNhap")),
                            r.GetInt32(r.GetOrdinal("SoLuong")),
                            r.GetDecimal(r.GetOrdinal("DonGiaNhap")),
                            r.IsDBNull(r.GetOrdinal("GhiChu")) ? null : r.GetString(r.GetOrdinal("GhiChu"))
                        ));
                    }
                }
            }
            return list;
        }

        public static PhieuNhapHang SelectById(int id)
        {
            PhieuNhapHang obj = null;
            string sql = "SELECT ID, IDHangNhap, NhanVienID, NgayNhap, SoLuong, DonGiaNhap, GhiChu FROM Phieu_Nhap_Hang WHERE ID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        obj = new PhieuNhapHang(
                            r.GetInt32(0),
                            r.GetInt32(1),
                            r.GetInt32(2),
                            r.GetDateTime(3),
                            r.GetInt32(4),
                            r.GetDecimal(5),
                            r.IsDBNull(6) ? null : r.GetString(6)
                        );
                }
            }
            return obj;
        }

        public static int Insert(PhieuNhapHang item)
        {
            string sql = @"INSERT INTO Phieu_Nhap_Hang (IDHangNhap, NhanVienID, NgayNhap, SoLuong, DonGiaNhap, GhiChu)
                           VALUES (@idhn, @nv, @ngay, @sl, @dg, @ghi)";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idhn", item.IDHangNhap);
                cmd.Parameters.AddWithValue("@nv", item.NhanVienID);
                cmd.Parameters.AddWithValue("@ngay", item.NgayNhap);
                cmd.Parameters.AddWithValue("@sl", item.SoLuong);
                cmd.Parameters.AddWithValue("@dg", item.DonGiaNhap);
                cmd.Parameters.AddWithValue("@ghi", (object)item.GhiChu ?? DBNull.Value);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Insert(List<PhieuNhapHang> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Insert(it);
            return cnt;
        }

        public static int Update(PhieuNhapHang item)
        {
            string sql = @"UPDATE Phieu_Nhap_Hang SET IDHangNhap=@idhn, NhanVienID=@nv, NgayNhap=@ngay, SoLuong=@sl, DonGiaNhap=@dg, GhiChu=@ghi
                           WHERE ID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idhn", item.IDHangNhap);
                cmd.Parameters.AddWithValue("@nv", item.NhanVienID);
                cmd.Parameters.AddWithValue("@ngay", item.NgayNhap);
                cmd.Parameters.AddWithValue("@sl", item.SoLuong);
                cmd.Parameters.AddWithValue("@dg", item.DonGiaNhap);
                cmd.Parameters.AddWithValue("@ghi", (object)item.GhiChu ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", item.ID);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Delete(PhieuNhapHang item) => Delete(item.ID);

        public static int Delete(List<PhieuNhapHang> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Delete(it.ID);
            return cnt;
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM Phieu_Nhap_Hang WHERE ID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
