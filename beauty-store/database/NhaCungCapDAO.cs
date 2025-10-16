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
    internal class NhaCungCapDAO
    {
        public static List<NhaCungCap> SelectAll()
        {
            var list = new List<NhaCungCap>();
            string sql = "SELECT NCCID, Ten, DiaChi, SDT, Email FROM NhaCungCap";

            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var ncc = new NhaCungCap(
                            r.GetInt32(r.GetOrdinal("NCCID")),
                            r.GetString(r.GetOrdinal("Ten")),
                            r.IsDBNull(r.GetOrdinal("DiaChi")) ? null : r.GetString(r.GetOrdinal("DiaChi")),
                            r.IsDBNull(r.GetOrdinal("SDT")) ? null : r.GetString(r.GetOrdinal("SDT")),
                            r.IsDBNull(r.GetOrdinal("Email")) ? null : r.GetString(r.GetOrdinal("Email"))
                        );
                        list.Add(ncc);
                    }
                }
            }
            return list;
        }

        public static NhaCungCap SelectById(int id)
        {
            NhaCungCap ncc = null;
            string sql = "SELECT NCCID, Ten, DiaChi, SDT, Email FROM NhaCungCap WHERE NCCID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        ncc = new NhaCungCap(
                            r.GetInt32(r.GetOrdinal("NCCID")),
                            r.GetString(r.GetOrdinal("Ten")),
                            r.IsDBNull(r.GetOrdinal("DiaChi")) ? null : r.GetString(r.GetOrdinal("DiaChi")),
                            r.IsDBNull(r.GetOrdinal("SDT")) ? null : r.GetString(r.GetOrdinal("SDT")),
                            r.IsDBNull(r.GetOrdinal("Email")) ? null : r.GetString(r.GetOrdinal("Email"))
                        );
                    }
                }
            }
            return ncc;
        }

        public static int Insert(NhaCungCap item)
        {
            string sql = "INSERT INTO NhaCungCap (Ten, DiaChi, SDT, Email) VALUES (@ten, @dc, @sdt, @email)";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ten", item.Ten);
                cmd.Parameters.AddWithValue("@dc", (object)item.DiaChi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@sdt", (object)item.SDT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@email", (object)item.Email ?? DBNull.Value);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Insert(List<NhaCungCap> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Insert(it);
            return cnt;
        }

        public static int Update(NhaCungCap item)
        {
            string sql = "UPDATE NhaCungCap SET Ten=@ten, DiaChi=@dc, SDT=@sdt, Email=@email WHERE NCCID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ten", item.Ten);
                cmd.Parameters.AddWithValue("@dc", (object)item.DiaChi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@sdt", (object)item.SDT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@email", (object)item.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", item.NCCID);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Delete(NhaCungCap item) => Delete(item.NCCID);

        public static int Delete(List<NhaCungCap> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Delete(it.NCCID);
            return cnt;
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM NhaCungCap WHERE NCCID=@id";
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