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
    internal class HangHoaDAO
    {
        public static List<HangHoa> SelectAll()
        {
            var list = new List<HangHoa>();
            string sql = "SELECT HangID, TenHang, LoaiHangID, NCCID, DVT, HSD, GhiChu FROM HangHoa";

            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new HangHoa(
                            r.GetInt32(r.GetOrdinal("HangID")),
                            r.GetString(r.GetOrdinal("TenHang")),
                            r.IsDBNull(r.GetOrdinal("LoaiHangID")) ? (int?)null : r.GetInt32(r.GetOrdinal("LoaiHangID")),
                            r.GetInt32(r.GetOrdinal("NCCID")),
                            r.IsDBNull(r.GetOrdinal("DVT")) ? null : r.GetString(r.GetOrdinal("DVT")),
                            r.IsDBNull(r.GetOrdinal("HSD")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("HSD")),
                            r.IsDBNull(r.GetOrdinal("GhiChu")) ? null : r.GetString(r.GetOrdinal("GhiChu"))
                        ));
                    }
                }
            }
            return list;
        }

        public static HangHoa SelectById(int id)
        {
            HangHoa obj = null;
            string sql = "SELECT HangID, TenHang, LoaiHangID, NCCID, DVT, HSD, GhiChu FROM HangHoa WHERE HangID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        obj = new HangHoa(
                            r.GetInt32(0),
                            r.GetString(1),
                            r.IsDBNull(2) ? (int?)null : r.GetInt32(2),
                            r.GetInt32(3),
                            r.IsDBNull(4) ? null : r.GetString(4),
                            r.IsDBNull(5) ? (DateTime?)null : r.GetDateTime(5),
                            r.IsDBNull(6) ? null : r.GetString(6)
                        );
                }
            }
            return obj;
        }

        public static int Insert(HangHoa item)
        {
            string sql = @"INSERT INTO HangHoa (TenHang, LoaiHangID, NCCID, DVT, HSD, GhiChu)
                           VALUES (@ten, @loai, @ncc, @dvt, @hsd, @ghi)";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ten", item.TenHang);
                cmd.Parameters.AddWithValue("@loai", (object)item.LoaiHangID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ncc", item.NCCID);
                cmd.Parameters.AddWithValue("@dvt", (object)item.DVT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@hsd", (object)item.HSD ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ghi", (object)item.GhiChu ?? DBNull.Value);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Insert(List<HangHoa> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Insert(it);
            return cnt;
        }

        public static int Update(HangHoa item)
        {
            string sql = @"UPDATE HangHoa SET TenHang=@ten, LoaiHangID=@loai, NCCID=@ncc, DVT=@dvt, HSD=@hsd, GhiChu=@ghi
                           WHERE HangID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ten", item.TenHang);
                cmd.Parameters.AddWithValue("@loai", (object)item.LoaiHangID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ncc", item.NCCID);
                cmd.Parameters.AddWithValue("@dvt", (object)item.DVT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@hsd", (object)item.HSD ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ghi", (object)item.GhiChu ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", item.HangID);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Delete(HangHoa item) => Delete(item.HangID);

        public static int Delete(List<HangHoa> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Delete(it.HangID);
            return cnt;
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM HangHoa WHERE HangID=@id";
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
