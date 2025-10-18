using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class HangHoaDAO
    {
        // Select all HangHoa
        public static List<HangHoa> SelectAll()
        {
            var list = new List<HangHoa>();
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT h.HangID, h.TenHang, h.LoaiHangID, h.NCCID, h.DVT, h.HSD, h.GiaNhap, h.GiaBan, h.SoLuongTon, h.GhiChu,
                                      lh.TenLoaiHang, ncc.Ten AS NCCTen
                               FROM HangHoa h
                               LEFT JOIN LoaiHang lh ON h.LoaiHangID = lh.LoaiHangID
                               LEFT JOIN NhaCungCap ncc ON h.NCCID = ncc.NCCID";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            var loai = r.IsDBNull(r.GetOrdinal("LoaiHangID")) ? null : new LoaiHang(r.GetInt32(r.GetOrdinal("LoaiHangID")), r.GetString(r.GetOrdinal("TenLoaiHang")));
                            var nccId = r.GetInt32(r.GetOrdinal("NCCID"));
                            var nccTen = r.IsDBNull(r.GetOrdinal("NCCTen")) ? "Unknown" : r.GetString(r.GetOrdinal("NCCTen"));
                            var ncc = new NhaCungCap(nccId, nccTen);

                            var hh = new HangHoa(
                                r.GetInt32(r.GetOrdinal("HangID")),
                                r.GetString(r.GetOrdinal("TenHang")),
                                ncc,
                                r.GetDecimal(r.GetOrdinal("GiaNhap")),
                                r.GetDecimal(r.GetOrdinal("GiaBan")),
                                r.GetInt32(r.GetOrdinal("SoLuongTon")),
                                loai,
                                r.IsDBNull(r.GetOrdinal("DVT")) ? null : r.GetString(r.GetOrdinal("DVT")),
                                r.IsDBNull(r.GetOrdinal("HSD")) ? null : (DateTime?)r.GetDateTime(r.GetOrdinal("HSD")),
                                r.IsDBNull(r.GetOrdinal("GhiChu")) ? null : r.GetString(r.GetOrdinal("GhiChu"))
                            );
                            list.Add(hh);
                        }
                    }
                }
            }
            return list;
        }

        // Select by ID
        public static HangHoa SelectById(int id)
        {
            HangHoa hh = null;
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT h.HangID, h.TenHang, h.LoaiHangID, h.NCCID, h.DVT, h.HSD, h.GiaNhap, h.GiaBan, h.SoLuongTon, h.GhiChu,
                                      lh.TenLoaiHang, ncc.Ten AS NCCTen
                               FROM HangHoa h
                               LEFT JOIN LoaiHang lh ON h.LoaiHangID = lh.LoaiHangID
                               LEFT JOIN NhaCungCap ncc ON h.NCCID = ncc.NCCID
                               WHERE h.HangID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            var loai = r.IsDBNull(r.GetOrdinal("LoaiHangID")) ? null : new LoaiHang(r.GetInt32(r.GetOrdinal("LoaiHangID")), r.GetString(r.GetOrdinal("TenLoaiHang")));
                            var nccId = r.GetInt32(r.GetOrdinal("NCCID"));
                            var nccTen = r.IsDBNull(r.GetOrdinal("NCCTen")) ? "Unknown" : r.GetString(r.GetOrdinal("NCCTen"));
                            var ncc = new NhaCungCap(nccId, nccTen);

                            hh = new HangHoa(
                                r.GetInt32(r.GetOrdinal("HangID")),
                                r.GetString(r.GetOrdinal("TenHang")),
                                ncc,
                                r.GetDecimal(r.GetOrdinal("GiaNhap")),
                                r.GetDecimal(r.GetOrdinal("GiaBan")),
                                r.GetInt32(r.GetOrdinal("SoLuongTon")),
                                loai,
                                r.IsDBNull(r.GetOrdinal("DVT")) ? null : r.GetString(r.GetOrdinal("DVT")),
                                r.IsDBNull(r.GetOrdinal("HSD")) ? null : (DateTime?)r.GetDateTime(r.GetOrdinal("HSD")),
                                r.IsDBNull(r.GetOrdinal("GhiChu")) ? null : r.GetString(r.GetOrdinal("GhiChu"))
                            );
                        }
                    }
                }
            }
            return hh;
        }

        // Insert HangHoa
        public static HangHoa Insert(HangHoa hh)
        {
            if (hh == null) throw new ArgumentNullException(nameof(hh));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"INSERT INTO HangHoa (TenHang, LoaiHangID, NCCID, DVT, HSD, GiaNhap, GiaBan, SoLuongTon, GhiChu)
                               VALUES (@ten, @loai, @ncc, @dvt, @hsd, @gn, @gb, @slt, @gc);
                               SELECT CAST(SCOPE_IDENTITY() AS int);";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", hh.TenHang);
                    cmd.Parameters.AddWithValue("@loai", (object)hh.LoaiHang?.LoaiHangID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ncc", hh.NhaCungCap.NCCID);
                    cmd.Parameters.AddWithValue("@dvt", (object)hh.DVT ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@hsd", (object)hh.HSD ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@gn", hh.GiaNhap);
                    cmd.Parameters.AddWithValue("@gb", hh.GiaBan);
                    cmd.Parameters.AddWithValue("@slt", hh.SoLuongTon);
                    cmd.Parameters.AddWithValue("@gc", (object)hh.GhiChu ?? DBNull.Value);
                    conn.Open();
                    int newId = Convert.ToInt32(cmd.ExecuteScalar());
                    hh.HangID = newId; // Cập nhật HangID cho đối tượng
                    return hh; // Trả về HangHoa đã cập nhật
                }
            }
        }

        // Update HangHoa
        public static int Update(HangHoa hh)
        {
            if (hh == null) throw new ArgumentNullException(nameof(hh));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"UPDATE HangHoa SET TenHang=@ten, LoaiHangID=@loai, NCCID=@ncc, DVT=@dvt, HSD=@hsd, GiaNhap=@gn, GiaBan=@gb, SoLuongTon=@slt, GhiChu=@gc WHERE HangID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", hh.TenHang);
                    cmd.Parameters.AddWithValue("@loai", (object)hh.LoaiHang?.LoaiHangID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ncc", hh.NhaCungCap.NCCID);
                    cmd.Parameters.AddWithValue("@dvt", (object)hh.DVT ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@hsd", (object)hh.HSD ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@gn", hh.GiaNhap);
                    cmd.Parameters.AddWithValue("@gb", hh.GiaBan);
                    cmd.Parameters.AddWithValue("@slt", hh.SoLuongTon);
                    cmd.Parameters.AddWithValue("@gc", (object)hh.GhiChu ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", hh.HangID);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Delete HangHoa
        public static int Delete(int id)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "DELETE FROM HangHoa WHERE HangID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Adjust tồn kho
        public static int Adjust(int hangId, int newSoLuong, string lyDo)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                using (var cmd = new SqlCommand("sp_AdjustTonKho", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HangID", hangId);
                    cmd.Parameters.AddWithValue("@NewSoLuong", newSoLuong);
                    cmd.Parameters.AddWithValue("@LyDo", lyDo);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}