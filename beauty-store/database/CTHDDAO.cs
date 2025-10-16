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
    internal class CTHDDAO
    {
        public static List<CTHD> SelectAll()
        {
            var list = new List<CTHD>();
            string sql = "SELECT CTHDID, HoaDonID, HangID, SoLuong, DonGia, GiamGia FROM CTHD";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new CTHD(
                            r.GetInt32(r.GetOrdinal("CTHDID")),
                            r.GetInt32(r.GetOrdinal("HoaDonID")),
                            r.GetInt32(r.GetOrdinal("HangID")),
                            r.GetDecimal(r.GetOrdinal("SoLuong")),
                            r.GetDecimal(r.GetOrdinal("DonGia")),
                            r.GetDecimal(r.GetOrdinal("GiamGia"))
                        ));
                    }
                }
            }
            return list;
        }

        public static CTHD SelectById(int id)
        {
            CTHD obj = null;
            string sql = "SELECT CTHDID, HoaDonID, HangID, SoLuong, DonGia, GiamGia FROM CTHD WHERE CTHDID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        obj = new CTHD(
                            r.GetInt32(0),
                            r.GetInt32(1),
                            r.GetInt32(2),
                            r.GetDecimal(3),
                            r.GetDecimal(4),
                            r.GetDecimal(5)
                        );
                }
            }
            return obj;
        }

        public static int Insert(CTHD item)
        {
            string sql = @"INSERT INTO CTHD (HoaDonID, HangID, SoLuong, DonGia, GiamGia)
                           VALUES (@hd, @hang, @sl, @dg, @gg)";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@hd", item.HoaDonID);
                cmd.Parameters.AddWithValue("@hang", item.HangID);
                cmd.Parameters.AddWithValue("@sl", item.SoLuong);
                cmd.Parameters.AddWithValue("@dg", item.DonGia);
                cmd.Parameters.AddWithValue("@gg", item.GiamGia);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Insert(List<CTHD> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Insert(it);
            return cnt;
        }

        public static int Update(CTHD item)
        {
            string sql = @"UPDATE CTHD SET HoaDonID=@hd, HangID=@hang, SoLuong=@sl, DonGia=@dg, GiamGia=@gg WHERE CTHDID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@hd", item.HoaDonID);
                cmd.Parameters.AddWithValue("@hang", item.HangID);
                cmd.Parameters.AddWithValue("@sl", item.SoLuong);
                cmd.Parameters.AddWithValue("@dg", item.DonGia);
                cmd.Parameters.AddWithValue("@gg", item.GiamGia);
                cmd.Parameters.AddWithValue("@id", item.CTHDID);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Delete(CTHD item) => Delete(item.CTHDID);

        public static int Delete(List<CTHD> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Delete(it.CTHDID);
            return cnt;
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM CTHD WHERE CTHDID=@id";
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
