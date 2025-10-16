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
    internal class HangNhapDAO
    {
        public static List<HangNhap> SelectAll()
        {
            var list = new List<HangNhap>();
            string sql = "SELECT ID, PhieuNhap_ID, HangID FROM HangNhap";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new HangNhap(
                            r.GetInt32(r.GetOrdinal("ID")),
                            r.GetInt32(r.GetOrdinal("PhieuNhap_ID")),
                            r.GetInt32(r.GetOrdinal("HangID"))
                        ));
                    }
                }
            }
            return list;
        }

        public static HangNhap SelectById(int id)
        {
            HangNhap obj = null;
            string sql = "SELECT ID, PhieuNhap_ID, HangID FROM HangNhap WHERE ID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        obj = new HangNhap(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2));
                }
            }
            return obj;
        }

        public static int Insert(HangNhap item)
        {
            string sql = "INSERT INTO HangNhap (PhieuNhap_ID, HangID) VALUES (@pn, @hang)";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@pn", item.PhieuNhap_ID);
                cmd.Parameters.AddWithValue("@hang", item.HangID);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Insert(List<HangNhap> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Insert(it);
            return cnt;
        }

        public static int Update(HangNhap item)
        {
            string sql = "UPDATE HangNhap SET PhieuNhap_ID=@pn, HangID=@hang WHERE ID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@pn", item.PhieuNhap_ID);
                cmd.Parameters.AddWithValue("@hang", item.HangID);
                cmd.Parameters.AddWithValue("@id", item.ID);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Delete(HangNhap item) => Delete(item.ID);

        public static int Delete(List<HangNhap> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Delete(it.ID);
            return cnt;
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM HangNhap WHERE ID=@id";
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
