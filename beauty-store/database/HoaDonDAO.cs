using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class HoaDonDAO
    {
        // Select all (basic)
        public static List<HoaDon> SelectAll()
        {
            var list = new List<HoaDon>();
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT HoaDonID, KhachHangID, NhanVienID, NgayLapHD, TongTien, GiamGia, ThanhTien, GhiChu, xacNhan
                               FROM HoaDon ORDER BY NgayLapHD DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            NhanVien nv = NhanVienDAO.SelectById(r.GetInt32(r.GetOrdinal("NhanVienID")));
                            KhachHang kh = null;
                            if (!r.IsDBNull(r.GetOrdinal("KhachHangID")))
                                kh = KhachHangDAO.SelectById(r.GetInt32(r.GetOrdinal("KhachHangID")));

                            var hd = new HoaDon(
                                r.GetInt32(r.GetOrdinal("HoaDonID")),
                                nv,
                                kh,
                                r.IsDBNull(r.GetOrdinal("NgayLapHD")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("NgayLapHD")),
                                r.IsDBNull(r.GetOrdinal("TongTien")) ? 0m : r.GetDecimal(r.GetOrdinal("TongTien")),
                                r.IsDBNull(r.GetOrdinal("GiamGia")) ? 0m : r.GetDecimal(r.GetOrdinal("GiamGia")),
                                r.IsDBNull(r.GetOrdinal("ThanhTien")) ? 0m : r.GetDecimal(r.GetOrdinal("ThanhTien")),
                                r.IsDBNull(r.GetOrdinal("GhiChu")) ? null : r.GetString(r.GetOrdinal("GhiChu")),
                                r.IsDBNull(r.GetOrdinal("xacNhan")) ? false : Convert.ToBoolean(r.GetValue(r.GetOrdinal("xacNhan"))),
                                null
                            );

                            // Optionally load chi tiết lazily later
                            list.Add(hd);
                        }
                    }
                }
            }
            return list;
        }

        // Select by ID (loads chi tiết)
        public static HoaDon SelectById(int id)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT HoaDonID, KhachHangID, NhanVienID, NgayLapHD, TongTien, GiamGia, ThanhTien, GhiChu, xacNhan
                               FROM HoaDon WHERE HoaDonID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            NhanVien nv = NhanVienDAO.SelectById(r.GetInt32(r.GetOrdinal("NhanVienID")));
                            KhachHang kh = null;
                            if (!r.IsDBNull(r.GetOrdinal("KhachHangID")))
                                kh = KhachHangDAO.SelectById(r.GetInt32(r.GetOrdinal("KhachHangID")));

                            var hd = new HoaDon(
                                r.GetInt32(r.GetOrdinal("HoaDonID")),
                                nv,
                                kh,
                                r.IsDBNull(r.GetOrdinal("NgayLapHD")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("NgayLapHD")),
                                r.IsDBNull(r.GetOrdinal("TongTien")) ? 0m : r.GetDecimal(r.GetOrdinal("TongTien")),
                                r.IsDBNull(r.GetOrdinal("GiamGia")) ? 0m : r.GetDecimal(r.GetOrdinal("GiamGia")),
                                r.IsDBNull(r.GetOrdinal("ThanhTien")) ? 0m : r.GetDecimal(r.GetOrdinal("ThanhTien")),
                                r.IsDBNull(r.GetOrdinal("GhiChu")) ? null : r.GetString(r.GetOrdinal("GhiChu")),
                                r.IsDBNull(r.GetOrdinal("xacNhan")) ? false : Convert.ToBoolean(r.GetValue(r.GetOrdinal("xacNhan"))),
                                null
                            );

                            // Load details
                            hd.ChiTiet = CTHDDAO.SelectByHoaDonId(hd.HoaDonID);
                            // For each CTHD, set HoaDon reference to hd (replace temporary)
                            foreach (var ct in hd.ChiTiet) ct.HoaDon = hd;

                            return hd;
                        }
                    }
                }
            }
            return null;
        }

        // Insert HoaDon + CTHD transactionally; updates HangHoa.SoLuongTon (decrease)
        public static int InsertWithDetails(HoaDon hd)
        {
            if (hd == null) throw new ArgumentNullException(nameof(hd));
            if (hd.ChiTiet == null) hd.ChiTiet = new List<CTHD>();

            using (var conn = DAOConnection.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert HoaDon
                        using (var cmd = new SqlCommand(@"
INSERT INTO HoaDon (KhachHangID, NhanVienID, NgayLapHD, TongTien, GiamGia, ThanhTien, GhiChu, xacNhan)
VALUES (@kh, @nv, @ngay, @tong, @giam, @thanh, @ghi, @xac);
SELECT CAST(SCOPE_IDENTITY() AS int);", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@kh", (object)hd.KhachHang?.NguoiDung?.NguoiDungID ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@nv", hd.NhanVien.NguoiDung.NguoiDungID);
                            cmd.Parameters.AddWithValue("@ngay", (object)hd.NgayLapHD ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@tong", hd.TongTien);
                            cmd.Parameters.AddWithValue("@giam", hd.GiamGia);
                            cmd.Parameters.AddWithValue("@thanh", hd.ThanhTien);
                            cmd.Parameters.AddWithValue("@ghi", (object)hd.GhiChu ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@xac", hd.XacNhan ? 1 : 0);
                            hd.HoaDonID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Insert each CTHD and update stock
                        foreach (var ct in hd.ChiTiet)
                        {
                            using (var cmd = new SqlCommand(@"
INSERT INTO CTHD (HoaDonID, HangID, SoLuong, DonGia)
VALUES (@hd, @hang, @sl, @dg);
SELECT CAST(SCOPE_IDENTITY() AS int);", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@hd", hd.HoaDonID);
                                cmd.Parameters.AddWithValue("@hang", ct.HangHoa.HangID);
                                cmd.Parameters.AddWithValue("@sl", ct.SoLuong);
                                cmd.Parameters.AddWithValue("@dg", ct.DonGia);
                                ct.CTHDID = Convert.ToInt32(cmd.ExecuteScalar());
                                ct.HoaDon = hd;
                            }

                            // decrease stock
                            using (var cmd = new SqlCommand("UPDATE HangHoa SET SoLuongTon = SoLuongTon - @sl WHERE HangID = @hang", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@sl", ct.SoLuong);
                                cmd.Parameters.AddWithValue("@hang", ct.HangHoa.HangID);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return hd.HoaDonID;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // Update HoaDon (not updating ChiTiet list) - to update header info
        public static int Update(HoaDon hd)
        {
            if (hd == null) throw new ArgumentNullException(nameof(hd));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"UPDATE HoaDon SET KhachHangID=@kh, NhanVienID=@nv, NgayLapHD=@ngay,
                               TongTien=@tong, GiamGia=@giam, ThanhTien=@thanh, GhiChu=@ghi, xacNhan=@xac
                               WHERE HoaDonID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kh", (object)hd.KhachHang?.NguoiDung?.NguoiDungID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@nv", hd.NhanVien.NguoiDung.NguoiDungID);
                    cmd.Parameters.AddWithValue("@ngay", (object)hd.NgayLapHD ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tong", hd.TongTien);
                    cmd.Parameters.AddWithValue("@giam", hd.GiamGia);
                    cmd.Parameters.AddWithValue("@thanh", hd.ThanhTien);
                    cmd.Parameters.AddWithValue("@ghi", (object)hd.GhiChu ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@xac", hd.XacNhan ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", hd.HoaDonID);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Delete HoaDon and its details transactionally (and restore stock if desired)
        // restoreStock = true => add back quantities to HangHoa.SoLuongTon
        public static int Delete(int id, bool restoreStock = false)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        if (restoreStock)
                        {
                            // get chi tiết
                            var details = CTHDDAO.SelectByHoaDonId(id);
                            foreach (var ct in details)
                            {
                                using (var cmd = new SqlCommand("UPDATE HangHoa SET SoLuongTon = SoLuongTon + @sl WHERE HangID = @hang", conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@sl", ct.SoLuong);
                                    cmd.Parameters.AddWithValue("@hang", ct.HangHoa.HangID);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // delete CTHD
                        using (var cmd = new SqlCommand("DELETE FROM CTHD WHERE HoaDonID = @id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }

                        // delete HoaDon
                        using (var cmd = new SqlCommand("DELETE FROM HoaDon WHERE HoaDonID = @id", conn, tx))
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

        // Confirm invoice (set xacNhan = 1)
        public static int ConfirmInvoice(int hoaDonId)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "UPDATE HoaDon SET xacNhan = 1 WHERE HoaDonID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", hoaDonId);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Get invoices for a customer
        public static List<HoaDon> SelectByKhachHang(int khachHangNguoiDungId)
        {
            var list = new List<HoaDon>();
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT HoaDonID FROM HoaDon WHERE KhachHangID = @kh ORDER BY NgayLapHD DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kh", khachHangNguoiDungId);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(SelectById(r.GetInt32(0)));
                        }
                    }
                }
            }
            return list;
        }

        // Select by date range
        public static List<HoaDon> SelectByDateRange(DateTime from, DateTime to)
        {
            var list = new List<HoaDon>();
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT HoaDonID FROM HoaDon WHERE NgayLapHD BETWEEN @from AND @to ORDER BY NgayLapHD DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@from", from);
                    cmd.Parameters.AddWithValue("@to", to);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(SelectById(r.GetInt32(0)));
                        }
                    }
                }
            }
            return list;
        }
    }
}
