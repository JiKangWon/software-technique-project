using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class CTHDDAO
    {
        // Select details by HoaDonID
        public static List<CTHD> SelectByHoaDonId(int hoaDonId)
        {
            var list = new List<CTHD>();
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT CTHDID, HoaDonID, HangID, SoLuong, DonGia
                               FROM CTHD WHERE HoaDonID = @hd";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@hd", hoaDonId);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            // create a temporary HoaDon object containing only id to avoid recursion
                            var hdtmp = new HoaDon();
                            hdtmp.HoaDonID = r.GetInt32(r.GetOrdinal("HoaDonID"));

                            var hang = HangHoaDAO.SelectById(r.GetInt32(r.GetOrdinal("HangID")));

                            var ct = new CTHD(
                                r.GetInt32(r.GetOrdinal("CTHDID")),
                                hdtmp,
                                hang,
                                r.GetDecimal(r.GetOrdinal("SoLuong")),
                                r.GetDecimal(r.GetOrdinal("DonGia"))
                            );
                            list.Add(ct);
                        }
                    }
                }
            }
            return list;
        }

        // Select by CTHDID
        public static CTHD SelectById(int id)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"SELECT CTHDID, HoaDonID, HangID, SoLuong, DonGia FROM CTHD WHERE CTHDID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            var hdtmp = new HoaDon { HoaDonID = r.GetInt32(r.GetOrdinal("HoaDonID")) };
                            var hang = HangHoaDAO.SelectById(r.GetInt32(r.GetOrdinal("HangID")));
                            return new CTHD(
                                r.GetInt32(r.GetOrdinal("CTHDID")),
                                hdtmp,
                                hang,
                                r.GetDecimal(r.GetOrdinal("SoLuong")),
                                r.GetDecimal(r.GetOrdinal("DonGia"))
                            );
                        }
                    }
                }
            }
            return null;
        }

        // Insert one CTHD (non-transactional)
        public static int Insert(CTHD ct)
        {
            if (ct == null) throw new ArgumentNullException(nameof(ct));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"INSERT INTO CTHD (HoaDonID, HangID, SoLuong, DonGia)
                               VALUES (@hd, @hang, @sl, @dg);
                               SELECT CAST(SCOPE_IDENTITY() AS int);";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@hd", ct.HoaDon.HoaDonID);
                    cmd.Parameters.AddWithValue("@hang", ct.HangHoa.HangID);
                    cmd.Parameters.AddWithValue("@sl", ct.SoLuong);
                    cmd.Parameters.AddWithValue("@dg", ct.DonGia);
                    conn.Open();
                    int id = Convert.ToInt32(cmd.ExecuteScalar());
                    ct.CTHDID = id;
                    return id;
                }
            }
        }

        // Update CTHD
        public static int Update(CTHD ct)
        {
            if (ct == null) throw new ArgumentNullException(nameof(ct));
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = @"UPDATE CTHD SET HoaDonID=@hd, HangID=@hang, SoLuong=@sl, DonGia=@dg WHERE CTHDID=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@hd", ct.HoaDon.HoaDonID);
                    cmd.Parameters.AddWithValue("@hang", ct.HangHoa.HangID);
                    cmd.Parameters.AddWithValue("@sl", ct.SoLuong);
                    cmd.Parameters.AddWithValue("@dg", ct.DonGia);
                    cmd.Parameters.AddWithValue("@id", ct.CTHDID);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Delete by CTHDID
        public static int Delete(int id)
        {
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "DELETE FROM CTHD WHERE CTHDID = @id";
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
