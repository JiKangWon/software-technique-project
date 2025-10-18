using System;
using System.Collections.Generic;
using System.Data; 
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class NhanVienDAO
    {
        public static List<NhanVien> SelectAll()
        {
            var result = new List<NhanVien>();
            var allUsers = NguoiDungDAO.SelectAll();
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
                        var nvMap = new Dictionary<int, NhanVien>();
                        var pendingQuanLi = new List<(int nvId, int? qId)>();

                        while (r.Read())
                        {
                            int id = r.GetInt32(r.GetOrdinal("NhanVienID"));
                            if (!userMap.ContainsKey(id)) continue;

                            var nd = userMap[id];
                            var nv = new NhanVien(
                                nd,
                                r.IsDBNull(r.GetOrdinal("NgThue")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("NgThue")),
                                r.IsDBNull(r.GetOrdinal("Luong")) ? 0m : r.GetDecimal(r.GetOrdinal("Luong")),
                                r.IsDBNull(r.GetOrdinal("isActive")) ? true : Convert.ToBoolean(r.GetValue(r.GetOrdinal("isActive"))),
                                r.IsDBNull(r.GetOrdinal("NgayNghiViec")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("NgayNghiViec")),
                                null
                            );
                            nvMap[id] = nv;
                            result.Add(nv);

                            int? qid = r.IsDBNull(r.GetOrdinal("quanLiID")) ? (int?)null : r.GetInt32(r.GetOrdinal("quanLiID"));
                            pendingQuanLi.Add((id, qid));
                        }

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
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "SELECT NhanVienID, NgThue, Luong, isActive, NgayNghiViec, quanLiID FROM NhanVien WHERE NhanVienID=@id";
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
                                var qNd = NguoiDungDAO.SelectById(qid.Value);
                                if (qNd != null)
                                {
                                    var qNv = SelectById(qid.Value);
                                    nv.QuanLi = qNv;
                                }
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
            if (nv.NguoiDung == null) throw new ArgumentNullException(nameof(nv.NguoiDung), "NguoiDung trong NhanVien không được null");
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "INSERT INTO NhanVien (NhanVienID, NgThue, Luong, isActive, NgayNghiViec, quanLiID) VALUES (@id, @ngthue, @luong, @active, @ngaynghiviec, @quanli);";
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
            if (nv.NguoiDung == null) throw new ArgumentNullException(nameof(nv.NguoiDung), "NguoiDung trong NhanVien không được null");
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "UPDATE NhanVien SET NgThue=@ngthue, Luong=@luong, isActive=@active, NgayNghiViec=@ngaynghiviec, quanLiID=@quanli WHERE NhanVienID = @id";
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
                cmd.Parameters.AddWithValue("@LyDo", lyDo ?? string.Empty);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}