using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class NhaCungCapDAO
    {
        public static List<NhaCungCap> SelectAll()
        {
            var list = new List<NhaCungCap>();
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "SELECT NCCID, Ten, DiaChi, SDT, Email FROM NhaCungCap";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new NhaCungCap(
                                r.GetInt32(0),
                                r.GetString(1),
                                r.IsDBNull(2) ? null : r.GetString(2),
                                r.IsDBNull(3) ? null : r.GetString(3),
                                r.IsDBNull(4) ? null : r.GetString(4)
                            ));
                        }
                    }
                }
            }
            return list;
        }

        public static NhaCungCap SelectById(int id)
        {
            NhaCungCap ncc = null;
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "SELECT NCCID, Ten, DiaChi, SDT, Email FROM NhaCungCap WHERE NCCID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                            ncc = new NhaCungCap(r.GetInt32(0), r.GetString(1),
                                r.IsDBNull(2) ? null : r.GetString(2),
                                r.IsDBNull(3) ? null : r.GetString(3),
                                r.IsDBNull(4) ? null : r.GetString(4));
                    }
                }
            }
            return ncc;
        }

        public static int Insert(NhaCungCap ncc)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"INSERT INTO NhaCungCap (Ten, DiaChi, SDT, Email)
                               VALUES (@ten, @diachi, @sdt, @email); SELECT CAST(SCOPE_IDENTITY() AS int);";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", ncc.Ten);
                    cmd.Parameters.AddWithValue("@diachi", (object)ncc.DiaChi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sdt", (object)ncc.SDT ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", (object)ncc.Email ?? DBNull.Value);
                    conn.Open();
                    var id = Convert.ToInt32(cmd.ExecuteScalar());
                    ncc.NCCID = id;
                    return id;
                }
            }
        }

        public static int Update(NhaCungCap ncc)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"UPDATE NhaCungCap SET Ten=@ten, DiaChi=@diachi, SDT=@sdt, Email=@email WHERE NCCID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", ncc.Ten);
                    cmd.Parameters.AddWithValue("@diachi", (object)ncc.DiaChi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sdt", (object)ncc.SDT ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", (object)ncc.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", ncc.NCCID);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int Delete(int id)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "DELETE FROM NhaCungCap WHERE NCCID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
