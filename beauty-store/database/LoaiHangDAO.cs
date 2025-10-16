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
    internal class LoaiHangDAO
    {
        public static List<LoaiHang> SelectAll()
        {
            var list = new List<LoaiHang>();
            string sql = "SELECT LoaiHangID, TenLoaiHang FROM LoaiHang";

            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new LoaiHang(
                            r.GetInt32(r.GetOrdinal("LoaiHangID")),
                            r.GetString(r.GetOrdinal("TenLoaiHang"))
                        ));
                    }
                }
            }
            return list;
        }

        public static LoaiHang SelectById(int id)
        {
            LoaiHang obj = null;
            string sql = "SELECT LoaiHangID, TenLoaiHang FROM LoaiHang WHERE LoaiHangID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        obj = new LoaiHang(r.GetInt32(0), r.GetString(1));
                }
            }
            return obj;
        }

        public static int Insert(LoaiHang item)
        {
            string sql = "INSERT INTO LoaiHang (TenLoaiHang) VALUES (@ten)";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ten", item.TenLoaiHang);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Insert(List<LoaiHang> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Insert(it);
            return cnt;
        }

        public static int Update(LoaiHang item)
        {
            string sql = "UPDATE LoaiHang SET TenLoaiHang=@ten WHERE LoaiHangID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ten", item.TenLoaiHang);
                cmd.Parameters.AddWithValue("@id", item.LoaiHangID);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Delete(LoaiHang item) => Delete(item.LoaiHangID);

        public static int Delete(List<LoaiHang> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Delete(it.LoaiHangID);
            return cnt;
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM LoaiHang WHERE LoaiHangID=@id";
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
