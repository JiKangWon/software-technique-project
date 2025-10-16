using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class HangHoaDAO
    {
        public static List<HangHoa> SelectAll()
        {
            var list = new List<HangHoa>();
            using (var conn = DAOConnection.GetConnection())
            {
                // Left join LoaiHang and NhaCungCap
                string sql = @"
SELECT h.HangID, h.TenHang, h.LoaiHangID, l.TenLoaiHang,
       h.NCCID, n.Ten AS NCC_Ten, n.DiaChi AS NCC_DiaChi, n.SDT AS NCC_SDT, n.Email AS NCC_Email,
       h.DVT, h.HSD, h.GiaNhap, h.GiaBan, h.SoLuongTon, h.GhiChu
FROM HangHoa h
LEFT JOIN LoaiHang l ON h.LoaiHangID = l.LoaiHangID
LEFT JOIN NhaCungCap n ON h.NCCID = n.NCCID";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            var ncc = new NhaCungCap(
                                r.GetInt32(r.GetOrdinal("NCCID")),
                                r.IsDBNull(r.GetOrdinal("NCC_Ten")) ? string.Empty : r.GetString(r.GetOrdinal("NCC_Ten")),
                                r.IsDBNull(r.GetOrdinal("NCC_DiaChi")) ? null : r.GetString(r.GetOrdinal("NCC_DiaChi")),
                                r.IsDBNull(r.GetOrdinal("NCC_SDT")) ? null : r.GetString(r.GetOrdinal("NCC_SDT")),
                                r.IsDBNull(r.GetOrdinal("NCC_Email")) ? null : r.GetString(r.GetOrdinal("NCC_Email"))
                            );

                            LoaiHang loai = null;
                            if (!r.IsDBNull(r.GetOrdinal("LoaiHangID")))
                                loai = new LoaiHang(r.GetInt32(r.GetOrdinal("LoaiHangID")),
                                                    r.IsDBNull(r.GetOrdinal("TenLoaiHang")) ? string.Empty : r.GetString(r.GetOrdinal("TenLoaiHang")));

                            var hh = new HangHoa(
                                r.GetInt32(r.GetOrdinal("HangID")),
                                r.GetString(r.GetOrdinal("TenHang")),
                                ncc,
                                r.GetDecimal(r.GetOrdinal("GiaNhap")),
                                r.GetDecimal(r.GetOrdinal("GiaBan")),
                                r.IsDBNull(r.GetOrdinal("SoLuongTon")) ? 0 : r.GetInt32(r.GetOrdinal("SoLuongTon")),
                                loai,
                                r.IsDBNull(r.GetOrdinal("DVT")) ? null : r.GetString(r.GetOrdinal("DVT")),
                                r.IsDBNull(r.GetOrdinal("HSD")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("HSD")),
                                r.IsDBNull(r.GetOrdinal("GhiChu")) ? null : r.GetString(r.GetOrdinal("GhiChu"))
                            );

                            list.Add(hh);
                        }
                    }
                }
            }
            return list;
        }

        public static HangHoa SelectById(int id)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"
SELECT h.HangID, h.TenHang, h.LoaiHangID, l.TenLoaiHang,
       h.NCCID, n.Ten AS NCC_Ten, n.DiaChi AS NCC_DiaChi, n.SDT AS NCC_SDT, n.Email AS NCC_Email,
       h.DVT, h.HSD, h.GiaNhap, h.GiaBan, h.SoLuongTon, h.GhiChu
FROM HangHoa h
LEFT JOIN LoaiHang l ON h.LoaiHangID = l.LoaiHangID
LEFT JOIN NhaCungCap n ON h.NCCID = n.NCCID
WHERE h.HangID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            var ncc = new NhaCungCap(
                                r.GetInt32(r.GetOrdinal("NCCID")),
                                r.IsDBNull(r.GetOrdinal("NCC_Ten")) ? string.Empty : r.GetString(r.GetOrdinal("NCC_Ten")),
                                r.IsDBNull(r.GetOrdinal("NCC_DiaChi")) ? null : r.GetString(r.GetOrdinal("NCC_DiaChi")),
                                r.IsDBNull(r.GetOrdinal("NCC_SDT")) ? null : r.GetString(r.GetOrdinal("NCC_SDT")),
                                r.IsDBNull(r.GetOrdinal("NCC_Email")) ? null : r.GetString(r.GetOrdinal("NCC_Email"))
                            );

                            LoaiHang loai = null;
                            if (!r.IsDBNull(r.GetOrdinal("LoaiHangID")))
                                loai = new LoaiHang(r.GetInt32(r.GetOrdinal("LoaiHangID")),
                                                    r.IsDBNull(r.GetOrdinal("TenLoaiHang")) ? string.Empty : r.GetString(r.GetOrdinal("TenLoaiHang")));

                            return new HangHoa(
                                r.GetInt32(r.GetOrdinal("HangID")),
                                r.GetString(r.GetOrdinal("TenHang")),
                                ncc,
                                r.GetDecimal(r.GetOrdinal("GiaNhap")),
                                r.GetDecimal(r.GetOrdinal("GiaBan")),
                                r.IsDBNull(r.GetOrdinal("SoLuongTon")) ? 0 : r.GetInt32(r.GetOrdinal("SoLuongTon")),
                                loai,
                                r.IsDBNull(r.GetOrdinal("DVT")) ? null : r.GetString(r.GetOrdinal("DVT")),
                                r.IsDBNull(r.GetOrdinal("HSD")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("HSD")),
                                r.IsDBNull(r.GetOrdinal("GhiChu")) ? null : r.GetString(r.GetOrdinal("GhiChu"))
                            );
                        }
                    }
                }
            }
            return null;
        }

        public static int Insert(HangHoa hh)
        {
            if (hh == null) throw new ArgumentNullException(nameof(hh));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"
INSERT INTO HangHoa (TenHang, LoaiHangID, NCCID, DVT, HSD, GiaNhap, GiaBan, SoLuongTon, GhiChu)
VALUES (@ten, @loai, @ncc, @dvt, @hsd, @gian, @giab, @ton, @ghichu);
SELECT CAST(SCOPE_IDENTITY() AS int);";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", hh.TenHang);
                    cmd.Parameters.AddWithValue("@loai", (object)hh.LoaiHang?.LoaiHangID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ncc", hh.NhaCungCap.NCCID);
                    cmd.Parameters.AddWithValue("@dvt", (object)hh.DVT ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@hsd", (object)hh.HSD ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@gian", hh.GiaNhap);
                    cmd.Parameters.AddWithValue("@giab", hh.GiaBan);
                    cmd.Parameters.AddWithValue("@ton", hh.SoLuongTon);
                    cmd.Parameters.AddWithValue("@ghichu", (object)hh.GhiChu ?? DBNull.Value);

                    conn.Open();
                    int id = Convert.ToInt32(cmd.ExecuteScalar());
                    hh.HangID = id;
                    return id;
                }
            }
        }

        public static int Update(HangHoa hh)
        {
            if (hh == null) throw new ArgumentNullException(nameof(hh));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"
UPDATE HangHoa
SET TenHang=@ten, LoaiHangID=@loai, NCCID=@ncc, DVT=@dvt, HSD=@hsd, GiaNhap=@gian, GiaBan=@giab, SoLuongTon=@ton, GhiChu=@ghichu
WHERE HangID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", hh.TenHang);
                    cmd.Parameters.AddWithValue("@loai", (object)hh.LoaiHang?.LoaiHangID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ncc", hh.NhaCungCap.NCCID);
                    cmd.Parameters.AddWithValue("@dvt", (object)hh.DVT ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@hsd", (object)hh.HSD ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@gian", hh.GiaNhap);
                    cmd.Parameters.AddWithValue("@giab", hh.GiaBan);
                    cmd.Parameters.AddWithValue("@ton", hh.SoLuongTon);
                    cmd.Parameters.AddWithValue("@ghichu", (object)hh.GhiChu ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", hh.HangID);

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int Delete(int id)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "DELETE FROM HangHoa WHERE HangID=@id";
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
