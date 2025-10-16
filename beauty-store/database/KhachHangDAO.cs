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
    internal class KhachHangDAO
    {
        public static List<KhachHang> SelectAll()
        {
            var list = new List<KhachHang>();
            string sql = "SELECT KhachHangID, HangThanhVien, DiemTichLuy FROM KhachHang";

            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var kh = new KhachHang(
                            r.GetInt32(r.GetOrdinal("KhachHangID")),
                            r.IsDBNull(r.GetOrdinal("HangThanhVien")) ? null : r.GetString(r.GetOrdinal("HangThanhVien")),
                            r.IsDBNull(r.GetOrdinal("DiemTichLuy")) ? 0 : r.GetInt32(r.GetOrdinal("DiemTichLuy"))
                        );
                        list.Add(kh);
                    }
                }
            }
            return list;
        }

        public static KhachHang SelectById(int id)
        {
            KhachHang kh = null;
            string sql = "SELECT KhachHangID, HangThanhVien, DiemTichLuy FROM KhachHang WHERE KhachHangID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        kh = new KhachHang(
                            r.GetInt32(r.GetOrdinal("KhachHangID")),
                            r.IsDBNull(r.GetOrdinal("HangThanhVien")) ? null : r.GetString(r.GetOrdinal("HangThanhVien")),
                            r.IsDBNull(r.GetOrdinal("DiemTichLuy")) ? 0 : r.GetInt32(r.GetOrdinal("DiemTichLuy"))
                        );
                    }
                }
            }
            return kh;
        }

        public static int Insert(KhachHang item)
        {
            string sql = "INSERT INTO KhachHang (KhachHangID, HangThanhVien, DiemTichLuy) VALUES (@id, @hang, @diem)";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", item.KhachHangID);
                cmd.Parameters.AddWithValue("@hang", (object)item.HangThanhVien ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@diem", item.DiemTichLuy);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Insert(List<KhachHang> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Insert(it);
            return cnt;
        }

        public static int Update(KhachHang item)
        {
            string sql = "UPDATE KhachHang SET HangThanhVien=@hang, DiemTichLuy=@diem WHERE KhachHangID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@hang", (object)item.HangThanhVien ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@diem", item.DiemTichLuy);
                cmd.Parameters.AddWithValue("@id", item.KhachHangID);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Delete(KhachHang item) => Delete(item.KhachHangID);

        public static int Delete(List<KhachHang> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Delete(it.KhachHangID);
            return cnt;
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM KhachHang WHERE KhachHangID=@id";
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