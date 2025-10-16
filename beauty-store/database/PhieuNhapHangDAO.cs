using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class PhieuNhapHangDAO
    {
        // Select all PhieuNhap (with basic NhanVien info)
        public static List<PhieuNhapHang> SelectAll()
        {
            var list = new List<PhieuNhapHang>();
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT p.ID, p.NhanVienID, p.NgayNhap, p.GhiChu,
                                      u.NguoiDungID, u.HoTen, u.TK
                               FROM Phieu_Nhap_Hang p
                               LEFT JOIN NhanVien nv ON p.NhanVienID = nv.NhanVienID
                               LEFT JOIN NguoiDung u ON nv.NhanVienID = u.NguoiDungID";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            NhanVien nv = null;
                            if (!r.IsDBNull(r.GetOrdinal("NhanVienID")))
                            {
                                var nd = NguoiDungDAO.SelectById(r.GetInt32(r.GetOrdinal("NhanVienID")));
                                if (nd != null)
                                    nv = NhanVienDAO.SelectById(nd.NguoiDungID); // may be null if not present
                            }

                            var phieu = new PhieuNhapHang(
                                r.GetInt32(r.GetOrdinal("ID")),
                                nv,
                                r.IsDBNull(r.GetOrdinal("NgayNhap")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("NgayNhap")),
                                r.IsDBNull(r.GetOrdinal("GhiChu")) ? null : r.GetString(r.GetOrdinal("GhiChu"))
                            );
                            list.Add(phieu);
                        }
                    }
                }
            }
            return list;
        }

        // Select by ID (and load chi tiết)
        public static PhieuNhapHang SelectById(int id)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT ID, NhanVienID, NgayNhap, GhiChu FROM Phieu_Nhap_Hang WHERE ID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            NhanVien nv = null;
                            if (!r.IsDBNull(r.GetOrdinal("NhanVienID")))
                            {
                                int nvId = r.GetInt32(r.GetOrdinal("NhanVienID"));
                                nv = NhanVienDAO.SelectById(nvId);
                            }

                            var phieu = new PhieuNhapHang(
                                r.GetInt32(r.GetOrdinal("ID")),
                                nv,
                                r.IsDBNull(r.GetOrdinal("NgayNhap")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("NgayNhap")),
                                r.IsDBNull(r.GetOrdinal("GhiChu")) ? null : r.GetString(r.GetOrdinal("GhiChu"))
                            );

                            // Load chi tiết
                            phieu = LoadChiTiet(phieu);
                            return phieu;
                        }
                    }
                }
            }
            return null;
        }

        // Load chi tiết (HangNhap) for a PhieuNhapHang
        public static PhieuNhapHang LoadChiTiet(PhieuNhapHang p)
        {
            if (p == null) return null;
            p = p ?? throw new ArgumentNullException(nameof(p));
            var list = HangNhapDAO.SelectByPhieuNhapId(p.ID);
            // Assign PhieuNhap property for each HangNhap to point to p
            foreach (var hn in list) hn.PhieuNhap = p;
            // We don't have a collection field inside PhieuNhapHang model by default; if you want one, add it.
            // For convenience, return p (the caller can keep list separately).
            return p;
        }

        // Insert PhieuNhap only (no chi tiết)
        public static int Insert(PhieuNhapHang pnh)
        {
            if (pnh == null) throw new ArgumentNullException(nameof(pnh));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"INSERT INTO Phieu_Nhap_Hang (NhanVienID, NgayNhap, GhiChu)
                               VALUES (@nv, @ngay, @ghi);
                               SELECT CAST(SCOPE_IDENTITY() AS int);";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nv", pnh.NhanVien.NguoiDung.NguoiDungID);
                    cmd.Parameters.AddWithValue("@ngay", (object)pnh.NgayNhap ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ghi", (object)pnh.GhiChu ?? DBNull.Value);
                    conn.Open();
                    var id = Convert.ToInt32(cmd.ExecuteScalar());
                    pnh.ID = id;
                    return id;
                }
            }
        }

        // Update PhieuNhap
        public static int Update(PhieuNhapHang pnh)
        {
            if (pnh == null) throw new ArgumentNullException(nameof(pnh));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"UPDATE Phieu_Nhap_Hang
                               SET NhanVienID=@nv, NgayNhap=@ngay, GhiChu=@ghi
                               WHERE ID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nv", pnh.NhanVien.NguoiDung.NguoiDungID);
                    cmd.Parameters.AddWithValue("@ngay", (object)pnh.NgayNhap ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ghi", (object)pnh.GhiChu ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", pnh.ID);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Delete PhieuNhap (cần xóa chi tiết trước hoặc dùng cascade)
        public static int Delete(int id)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // delete chi tiết
                        using (var cmd = new SqlCommand("DELETE FROM HangNhap WHERE PhieuNhap_ID = @id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }

                        // delete phiếu
                        using (var cmd = new SqlCommand("DELETE FROM Phieu_Nhap_Hang WHERE ID = @id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            int rows = cmd.ExecuteNonQuery();
                            tx.Commit();
                            return rows;
                        }
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // Insert PhieuNhap + HangNhap list transactionally and update HangHoa.SoLuongTon
        public static int InsertWithDetails(PhieuNhapHang phieu, List<HangNhap> chiTiet)
        {
            if (phieu == null) throw new ArgumentNullException(nameof(phieu));
            if (chiTiet == null) chiTiet = new List<HangNhap>();

            using (var conn = DAOConnection.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert Phieu
                        using (var cmd = new SqlCommand(@"
INSERT INTO Phieu_Nhap_Hang (NhanVienID, NgayNhap, GhiChu)
VALUES (@nv, @ngay, @ghi);
SELECT CAST(SCOPE_IDENTITY() AS int);", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@nv", phieu.NhanVien.NguoiDung.NguoiDungID);
                            cmd.Parameters.AddWithValue("@ngay", (object)phieu.NgayNhap ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@ghi", (object)phieu.GhiChu ?? DBNull.Value);
                            phieu.ID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Insert chi tiết + update tồn kho
                        foreach (var item in chiTiet)
                        {
                            using (var cmd = new SqlCommand(@"
                                INSERT INTO HangNhap (PhieuNhap_ID, HangID, SoLuong, DonGiaNhap)
                                VALUES (@phieu, @hang, @sl, @dg);
                                SELECT CAST(SCOPE_IDENTITY() AS int);", 
                                conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@phieu", phieu.ID);
                                cmd.Parameters.AddWithValue("@hang", item.HangHoa.HangID);
                                cmd.Parameters.AddWithValue("@sl", item.SoLuong);
                                cmd.Parameters.AddWithValue("@dg", item.DonGiaNhap);
                                int newId = Convert.ToInt32(cmd.ExecuteScalar());
                                item.ID = newId;
                            }

                            // update stock
                            using (var cmd = new SqlCommand("UPDATE HangHoa SET SoLuongTon = SoLuongTon + @sl WHERE HangID = @hang", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@sl", item.SoLuong);
                                cmd.Parameters.AddWithValue("@hang", item.HangHoa.HangID);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return phieu.ID;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
