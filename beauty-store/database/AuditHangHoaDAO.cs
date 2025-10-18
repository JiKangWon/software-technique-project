using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class AuditHangHoaDAO
    {
        public static List<AuditHangHoa> SelectAll()
        {
            var list = new List<AuditHangHoa>();
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "SELECT * FROM Audit_HangHoa ORDER BY ActionTime DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            var audit = new AuditHangHoa
                            {
                                AuditID = r.GetInt32(r.GetOrdinal("AuditID")),
                                HangID = r.GetInt32(r.GetOrdinal("HangID")),
                                ActionType = r.GetString(r.GetOrdinal("ActionType")),
                                ActionTime = r.GetDateTime(r.GetOrdinal("ActionTime")),
                                ActionBy = r.IsDBNull(r.GetOrdinal("ActionBy")) ? null : r.GetString(r.GetOrdinal("ActionBy")),
                                OldSoLuong = r.IsDBNull(r.GetOrdinal("OldSoLuong")) ? (int?)null : r.GetInt32(r.GetOrdinal("OldSoLuong")),
                                NewSoLuong = r.IsDBNull(r.GetOrdinal("NewSoLuong")) ? (int?)null : r.GetInt32(r.GetOrdinal("NewSoLuong")),
                                LyDo = r.IsDBNull(r.GetOrdinal("LyDo")) ? null : r.GetString(r.GetOrdinal("LyDo"))
                            };
                            list.Add(audit);
                        }
                    }
                }
            }
            return list;
        }

        public static AuditHangHoa SelectById(int auditId)
        {
            AuditHangHoa audit = null;
            using (var conn = DAOConnection.GetConnection())
            {
                string sql = "SELECT * FROM Audit_HangHoa WHERE AuditID = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", auditId);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            audit = new AuditHangHoa
                            {
                                AuditID = r.GetInt32(r.GetOrdinal("AuditID")),
                                HangID = r.GetInt32(r.GetOrdinal("HangID")),
                                ActionType = r.GetString(r.GetOrdinal("ActionType")),
                                ActionTime = r.GetDateTime(r.GetOrdinal("ActionTime")),
                                ActionBy = r.IsDBNull(r.GetOrdinal("ActionBy")) ? null : r.GetString(r.GetOrdinal("ActionBy")),
                                OldSoLuong = r.IsDBNull(r.GetOrdinal("OldSoLuong")) ? (int?)null : r.GetInt32(r.GetOrdinal("OldSoLuong")),
                                NewSoLuong = r.IsDBNull(r.GetOrdinal("NewSoLuong")) ? (int?)null : r.GetInt32(r.GetOrdinal("NewSoLuong")),
                                LyDo = r.IsDBNull(r.GetOrdinal("LyDo")) ? null : r.GetString(r.GetOrdinal("LyDo"))
                            };
                        }
                    }
                }
            }
            return audit;
        }
    }
}