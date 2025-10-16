using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class KhachHangDAO
    {
        public static List<KhachHang> SelectAll()
        {
            var list = new List<KhachHang>();
            var users = NguoiDungDAO.SelectAll();
            var map = new Dictionary<int, NguoiDung>();
            foreach (var u in users) map[u.NguoiDungID] = u;

            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "SELECT KhachHangID, HangThanhVien, DiemTichLuy FROM KhachHang";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int id = r.GetInt32(0);
                            if (!map.ContainsKey(id)) continue;
                            var kh = new KhachHang(map[id],
                                r.IsDBNull(1) ? null : r.GetString(1),
                                r.IsDBNull(2) ? 0 : r.GetInt32(2));
                            list.Add(kh);
                        }
                    }
                }
            }
            return list;
        }

        public static KhachHang SelectById(int nguoiDungId)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "SELECT KhachHangID, HangThanhVien, DiemTichLuy FROM KhachHang WHERE KhachHangID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", nguoiDungId);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            var nd = NguoiDungDAO.SelectById(nguoiDungId);
                            if (nd == null) return null;
                            return new KhachHang(nd,
                                r.IsDBNull(1) ? null : r.GetString(1),
                                r.IsDBNull(2) ? 0 : r.GetInt32(2));
                        }
                    }
                }
            }
            return null;
        }

        public static int Insert(KhachHang kh)
        {
            if (kh == null) throw new ArgumentNullException(nameof(kh));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"INSERT INTO KhachHang (KhachHangID, HangThanhVien, DiemTichLuy)
                               VALUES (@id, @hang, @diem)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", kh.NguoiDung.NguoiDungID);
                    cmd.Parameters.AddWithValue("@hang", (object)kh.HangThanhVien ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@diem", kh.DiemTichLuy);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int Update(KhachHang kh)
        {
            if (kh == null) throw new ArgumentNullException(nameof(kh));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"UPDATE KhachHang SET HangThanhVien=@hang, DiemTichLuy=@diem WHERE KhachHangID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@hang", (object)kh.HangThanhVien ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@diem", kh.DiemTichLuy);
                    cmd.Parameters.AddWithValue("@id", kh.NguoiDung.NguoiDungID);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int Delete(int nguoiDungId)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "DELETE FROM KhachHang WHERE KhachHangID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", nguoiDungId);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
