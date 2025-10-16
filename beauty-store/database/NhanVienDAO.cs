using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class NhanVienDAO
    {
        // Load all NhanVien and map QuanLi via dictionary
        public static List<NhanVien> SelectAll()
        {
            var result = new List<NhanVien>();
            // pre-load all users (NguoiDung) to map by ID
            var allUsers = NguoiDungDAO.SelectAll(); // returns users with isDeleted=0
            var userMap = new Dictionary<int, NguoiDung>();
            foreach (var u in allUsers) userMap[u.NguoiDungID] = u;

            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "SELECT NhanVienID, NgThue, Luong, isActive, NgayNghiViec, quanLiID FROM NhanVien";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        // temporary map NhanVienID -> NhanVien (without QuanLi yet)
                        var nvMap = new Dictionary<int, NhanVien>();
                        var pendingQuanLi = new List<(int nvId, int? qId)>();

                        while (r.Read())
                        {
                            int id = r.GetInt32(r.GetOrdinal("NhanVienID"));
                            if (!userMap.ContainsKey(id)) continue; // skip if user missing

                            var nd = userMap[id];
                            var nv = new NhanVien(
                                nd,
                                r.IsDBNull(r.GetOrdinal("NgThue")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("NgThue")),
                                r.IsDBNull(r.GetOrdinal("Luong")) ? 0m : r.GetDecimal(r.GetOrdinal("Luong")),
                                r.IsDBNull(r.GetOrdinal("isActive")) ? true : Convert.ToBoolean(r.GetValue(r.GetOrdinal("isActive"))),
                                r.IsDBNull(r.GetOrdinal("NgayNghiViec")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("NgayNghiViec")),
                                null // quanLi set later
                            );
                            nvMap[id] = nv;
                            result.Add(nv);

                            int? qid = r.IsDBNull(r.GetOrdinal("quanLiID")) ? (int?)null : r.GetInt32(r.GetOrdinal("quanLiID"));
                            pendingQuanLi.Add((id, qid));
                        }

                        // second pass: assign QuanLi from nvMap
                        foreach (var p in pendingQuanLi)
                        {
                            if (p.qId.HasValue && nvMap.ContainsKey(p.qId.Value) && nvMap.ContainsKey(p.nvId))
                            {
                                nvMap[p.nvId].QuanLi = nvMap[p.qId.Value];
                            }
                        }
                    }
                }
            }
            return result;
        }

        public static NhanVien SelectById(int nguoiDungId)
        {
            // nguoiDungId = NhanVienID
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"
SELECT NhanVienID, NgThue, Luong, isActive, NgayNghiViec, quanLiID
FROM NhanVien WHERE NhanVienID=@id";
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
                            var nv = new NhanVien(
                                nd,
                                r.IsDBNull(r.GetOrdinal("NgThue")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("NgThue")),
                                r.IsDBNull(r.GetOrdinal("Luong")) ? 0m : r.GetDecimal(r.GetOrdinal("Luong")),
                                r.IsDBNull(r.GetOrdinal("isActive")) ? true : Convert.ToBoolean(r.GetValue(r.GetOrdinal("isActive"))),
                                r.IsDBNull(r.GetOrdinal("NgayNghiViec")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("NgayNghiViec")),
                                null
                            );

                            int? qid = r.IsDBNull(r.GetOrdinal("quanLiID")) ? (int?)null : r.GetInt32(r.GetOrdinal("quanLiID"));
                            if (qid.HasValue)
                            {
                                var qNd = SelectById(qid.Value);
                                nv.QuanLi = qNd;
                            }
                            return nv;
                        }
                    }
                }
            }
            return null;
        }

        public static int Insert(NhanVien nv)
        {
            if (nv == null) throw new ArgumentNullException(nameof(nv));
            // nv.NguoiDung must exist with NguoiDungID
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"
INSERT INTO NhanVien (NhanVienID, NgThue, Luong, isActive, NgayNghiViec, quanLiID)
VALUES (@id, @ngthue, @luong, @active, @ngaynghiviec, @quanli);";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", nv.NguoiDung.NguoiDungID);
                    cmd.Parameters.AddWithValue("@ngthue", (object)nv.NgThue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@luong", nv.Luong);
                    cmd.Parameters.AddWithValue("@active", nv.IsActive ? 1 : 0);
                    cmd.Parameters.AddWithValue("@ngaynghiviec", (object)nv.NgayNghiViec ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@quanli", (object)nv.QuanLi?.NguoiDung?.NguoiDungID ?? DBNull.Value);

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int Update(NhanVien nv)
        {
            if (nv == null) throw new ArgumentNullException(nameof(nv));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"
UPDATE NhanVien
SET NgThue=@ngthue, Luong=@luong, isActive=@active, NgayNghiViec=@ngaynghiviec, quanLiID=@quanli
WHERE NhanVienID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ngthue", (object)nv.NgThue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@luong", nv.Luong);
                    cmd.Parameters.AddWithValue("@active", nv.IsActive ? 1 : 0);
                    cmd.Parameters.AddWithValue("@ngaynghiviec", (object)nv.NgayNghiViec ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@quanli", (object)nv.QuanLi?.NguoiDung?.NguoiDungID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", nv.NguoiDung.NguoiDungID);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int Delete(int nguoiDungId)
        {
            // hard delete — nếu bạn dùng soft-delete ở NguoiDung thì nên set NguoiDung.isDeleted
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "DELETE FROM NhanVien WHERE NhanVienID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", nguoiDungId);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
        public static int Offboard(int nhanVienID, string lyDo)
        {
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand("sp_OffboardNhanVien", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NhanVienID", nhanVienID);
                cmd.Parameters.AddWithValue("@LyDo", lyDo);

                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery(); // trả về số dòng bị ảnh hưởng
            }
        }
    }
}
