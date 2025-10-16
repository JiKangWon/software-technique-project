using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class HangNhapDAO
    {
        // Select tất cả HangNhap
        public static List<HangNhap> SelectAll()
        {
            var list = new List<HangNhap>();
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT hn.ID, hn.PhieuNhap_ID, hn.HangID, hn.SoLuong, hn.DonGiaNhap,
                                      h.TenHang, h.GiaNhap, h.GiaBan, h.SoLuongTon
                               FROM HangNhap hn
                               LEFT JOIN HangHoa h ON hn.HangID = h.HangID";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            var phieu = new PhieuNhapHang { ID = r.GetInt32(r.GetOrdinal("PhieuNhap_ID")) };
                            var hang = new HangHoa
                            {
                                HangID = r.GetInt32(r.GetOrdinal("HangID")),
                                TenHang = r.IsDBNull(r.GetOrdinal("TenHang")) ? string.Empty : r.GetString(r.GetOrdinal("TenHang")),
                                GiaNhap = r.IsDBNull(r.GetOrdinal("GiaNhap")) ? 0m : r.GetDecimal(r.GetOrdinal("GiaNhap")),
                                GiaBan = r.IsDBNull(r.GetOrdinal("GiaBan")) ? 0m : r.GetDecimal(r.GetOrdinal("GiaBan")),
                                SoLuongTon = r.IsDBNull(r.GetOrdinal("SoLuongTon")) ? 0 : r.GetInt32(r.GetOrdinal("SoLuongTon"))
                            };

                            var hn = new HangNhap(
                                r.GetInt32(r.GetOrdinal("ID")),
                                phieu,
                                hang,
                                r.GetInt32(r.GetOrdinal("SoLuong")),
                                r.GetDecimal(r.GetOrdinal("DonGiaNhap"))
                            );
                            list.Add(hn);
                        }
                    }
                }
            }
            return list;
        }

        // Select by ID
        public static HangNhap SelectById(int id)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT hn.ID, hn.PhieuNhap_ID, hn.HangID, hn.SoLuong, hn.DonGiaNhap,
                                      h.TenHang, h.GiaNhap, h.GiaBan, h.SoLuongTon
                               FROM HangNhap hn
                               LEFT JOIN HangHoa h ON hn.HangID = h.HangID
                               WHERE hn.ID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            var phieu = new PhieuNhapHang { ID = r.GetInt32(r.GetOrdinal("PhieuNhap_ID")) };
                            var hang = new HangHoa
                            {
                                HangID = r.GetInt32(r.GetOrdinal("HangID")),
                                TenHang = r.IsDBNull(r.GetOrdinal("TenHang")) ? string.Empty : r.GetString(r.GetOrdinal("TenHang")),
                                GiaNhap = r.IsDBNull(r.GetOrdinal("GiaNhap")) ? 0m : r.GetDecimal(r.GetOrdinal("GiaNhap")),
                                GiaBan = r.IsDBNull(r.GetOrdinal("GiaBan")) ? 0m : r.GetDecimal(r.GetOrdinal("GiaBan")),
                                SoLuongTon = r.IsDBNull(r.GetOrdinal("SoLuongTon")) ? 0 : r.GetInt32(r.GetOrdinal("SoLuongTon"))
                            };

                            return new HangNhap(
                                r.GetInt32(r.GetOrdinal("ID")),
                                phieu,
                                hang,
                                r.GetInt32(r.GetOrdinal("SoLuong")),
                                r.GetDecimal(r.GetOrdinal("DonGiaNhap"))
                            );
                        }
                    }
                }
            }
            return null;
        }

        // Select by PhieuNhap ID
        public static List<HangNhap> SelectByPhieuNhapId(int phieuId)
        {
            var list = new List<HangNhap>();
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT hn.ID, hn.PhieuNhap_ID, hn.HangID, hn.SoLuong, hn.DonGiaNhap,
                                      h.TenHang, h.GiaNhap, h.GiaBan, h.SoLuongTon
                               FROM HangNhap hn
                               LEFT JOIN HangHoa h ON hn.HangID = h.HangID
                               WHERE hn.PhieuNhap_ID = @pid";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@pid", phieuId);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            var phieu = new PhieuNhapHang { ID = r.GetInt32(r.GetOrdinal("PhieuNhap_ID")) };
                            var hang = new HangHoa
                            {
                                HangID = r.GetInt32(r.GetOrdinal("HangID")),
                                TenHang = r.IsDBNull(r.GetOrdinal("TenHang")) ? string.Empty : r.GetString(r.GetOrdinal("TenHang")),
                                GiaNhap = r.IsDBNull(r.GetOrdinal("GiaNhap")) ? 0m : r.GetDecimal(r.GetOrdinal("GiaNhap")),
                                GiaBan = r.IsDBNull(r.GetOrdinal("GiaBan")) ? 0m : r.GetDecimal(r.GetOrdinal("GiaBan")),
                                SoLuongTon = r.IsDBNull(r.GetOrdinal("SoLuongTon")) ? 0 : r.GetInt32(r.GetOrdinal("SoLuongTon"))
                            };

                            var hn = new HangNhap(
                                r.GetInt32(r.GetOrdinal("ID")),
                                phieu,
                                hang,
                                r.GetInt32(r.GetOrdinal("SoLuong")),
                                r.GetDecimal(r.GetOrdinal("DonGiaNhap"))
                            );
                            list.Add(hn);
                        }
                    }
                }
            }
            return list;
        }

        // Insert single HangNhap (non-transactional)
        public static int Insert(HangNhap hn)
        {
            if (hn == null) throw new ArgumentNullException(nameof(hn));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"INSERT INTO HangNhap (PhieuNhap_ID, HangID, SoLuong, DonGiaNhap)
                               VALUES (@phieu, @hang, @sl, @dg);
                               SELECT CAST(SCOPE_IDENTITY() AS int);";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@phieu", hn.PhieuNhap.ID);
                    cmd.Parameters.AddWithValue("@hang", hn.HangHoa.HangID);
                    cmd.Parameters.AddWithValue("@sl", hn.SoLuong);
                    cmd.Parameters.AddWithValue("@dg", hn.DonGiaNhap);
                    conn.Open();
                    var id = Convert.ToInt32(cmd.ExecuteScalar());
                    hn.ID = id;
                    return id;
                }
            }
        }

        // Update HangNhap
        public static int Update(HangNhap hn)
        {
            if (hn == null) throw new ArgumentNullException(nameof(hn));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"UPDATE HangNhap SET PhieuNhap_ID=@phieu, HangID=@hang, SoLuong=@sl, DonGiaNhap=@dg WHERE ID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@phieu", hn.PhieuNhap.ID);
                    cmd.Parameters.AddWithValue("@hang", hn.HangHoa.HangID);
                    cmd.Parameters.AddWithValue("@sl", hn.SoLuong);
                    cmd.Parameters.AddWithValue("@dg", hn.DonGiaNhap);
                    cmd.Parameters.AddWithValue("@id", hn.ID);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Delete HangNhap by ID
        public static int Delete(int id)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "DELETE FROM HangNhap WHERE ID=@id";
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
