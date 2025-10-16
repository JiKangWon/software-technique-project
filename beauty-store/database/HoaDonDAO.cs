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
    internal class HoaDonDAO
    {
        public static List<HoaDon> SelectAll()
        {
            var list = new List<HoaDon>();
            string sql = "SELECT HoaDonID, KhachHangID, NhanVienID, NgayLapHD, TongTien FROM HoaDon";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new HoaDon(
                            r.GetInt32(r.GetOrdinal("HoaDonID")),
                            r.IsDBNull(r.GetOrdinal("KhachHangID")) ? (int?)null : r.GetInt32(r.GetOrdinal("KhachHangID")),
                            r.GetInt32(r.GetOrdinal("NhanVienID")),
                            r.GetDateTime(r.GetOrdinal("NgayLapHD")),
                            r.GetDecimal(r.GetOrdinal("TongTien"))
                        ));
                    }
                }
            }
            return list;
        }

        public static HoaDon SelectById(int id)
        {
            HoaDon obj = null;
            string sql = "SELECT HoaDonID, KhachHangID, NhanVienID, NgayLapHD, TongTien FROM HoaDon WHERE HoaDonID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        obj = new HoaDon(
                            r.GetInt32(0),
                            r.IsDBNull(1) ? (int?)null : r.GetInt32(1),
                            r.GetInt32(2),
                            r.GetDateTime(3),
                            r.GetDecimal(4)
                        );
                }
            }
            return obj;
        }

        public static int Insert(HoaDon item)
        {
            string sql = @"INSERT INTO HoaDon (KhachHangID, NhanVienID, NgayLapHD, TongTien)
                           VALUES (@kh, @nv, @ngay, @tong)";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@kh", (object)item.KhachHangID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@nv", item.NhanVienID);
                cmd.Parameters.AddWithValue("@ngay", item.NgayLapHD);
                cmd.Parameters.AddWithValue("@tong", item.TongTien);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Insert(List<HoaDon> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Insert(it);
            return cnt;
        }

        public static int Update(HoaDon item)
        {
            string sql = @"UPDATE HoaDon SET KhachHangID=@kh, NhanVienID=@nv, NgayLapHD=@ngay, TongTien=@tong WHERE HoaDonID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@kh", (object)item.KhachHangID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@nv", item.NhanVienID);
                cmd.Parameters.AddWithValue("@ngay", item.NgayLapHD);
                cmd.Parameters.AddWithValue("@tong", item.TongTien);
                cmd.Parameters.AddWithValue("@id", item.HoaDonID);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Delete(HoaDon item) => Delete(item.HoaDonID);

        public static int Delete(List<HoaDon> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Delete(it.HoaDonID);
            return cnt;
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM HoaDon WHERE HoaDonID=@id";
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
