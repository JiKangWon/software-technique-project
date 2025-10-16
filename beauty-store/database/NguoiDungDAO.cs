using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using beauty_store.model;

namespace beauty_store.database
{
    internal class NguoiDungDAO
    {
        // Lấy tất cả người dùng (chỉ những bản ghi chưa bị xóa)
        public static List<NguoiDung> SelectAll()
        {
            List<NguoiDung> arrNguoiDung = new List<NguoiDung>();
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = "SELECT * FROM NGUOIDUNG WHERE ISDELETED = 0";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            NguoiDung nd = MapReaderToNguoiDung(reader);
                            arrNguoiDung.Add(nd);
                        }
                    }
                }
            }
            return arrNguoiDung;
        }

        // Lấy theo ID (chỉ khi isDeleted = 0)
        public static NguoiDung SelectById(int id)
        {
            NguoiDung nd = null;
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = "SELECT * FROM NGUOIDUNG WHERE NguoiDungID = @id AND ISDELETED = 0";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            nd = MapReaderToNguoiDung(reader);
                        }
                    }
                }
            }
            return nd;
        }

        // Lấy theo username (chỉ khi isDeleted = 0)
        public static NguoiDung SelectByUsername(string username)
        {
            NguoiDung nd = null;
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = "SELECT * FROM NGUOIDUNG WHERE TK = @tk AND ISDELETED = 0";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@tk", username);
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            nd = MapReaderToNguoiDung(reader);
                        }
                    }
                }
            }
            return nd;
        }

        // Thêm 1 người dùng -> trả về NguoiDungID mới (SCOPE_IDENTITY)
        public static int Insert(NguoiDung nd)
        {
            if (nd == null) throw new ArgumentNullException(nameof(nd));

            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = @"
INSERT INTO NGUOIDUNG (HoTen, GioTinh, NgSinh, DiaChi, SDT, Email, TK, MK, isDeleted)
VALUES (@HoTen, @GioiTinh, @NgSinh, @DiaChi, @SDT, @Email, @TK, @MK, @isDeleted);
SELECT CAST(SCOPE_IDENTITY() AS int);";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@HoTen", nd.HoTen);
                    cmd.Parameters.AddWithValue("@GioiTinh", (object)nd.GioiTinh ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NgSinh", (object)nd.NgSinh ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DiaChi", (object)nd.DiaChi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SDT", (object)nd.SDT ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)nd.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TK", nd.TK);
                    cmd.Parameters.AddWithValue("@MK", nd.MK ?? Array.Empty<byte>());
                    cmd.Parameters.AddWithValue("@isDeleted", nd.IsDeleted ? 1 : 0);

                    connection.Open();
                    object result = cmd.ExecuteScalar();
                    int newId = result != null ? Convert.ToInt32(result) : 0;
                    nd.NguoiDungID = newId;
                    return newId;
                }
            }
        }

        // Thêm nhiều người dùng
        public static int Insert(List<NguoiDung> arrNguoiDung)
        {
            if (arrNguoiDung == null) return 0;
            int count = 0;
            foreach (var nd in arrNguoiDung)
            {
                int id = Insert(nd);
                if (id > 0) count++;
            }
            return count;
        }

        // Cập nhật toàn bộ (cả MK)
        public static int Update(NguoiDung nd)
        {
            if (nd == null) throw new ArgumentNullException(nameof(nd));

            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = @"
UPDATE NGUOIDUNG
SET HoTen = @HoTen,
    GioTinh = @GioiTinh,
    NgSinh = @NgSinh,
    DiaChi = @DiaChi,
    SDT = @SDT,
    Email = @Email,
    TK = @TK,
    MK = @MK,
    isDeleted = @isDeleted
WHERE NguoiDungID = @Id";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@HoTen", nd.HoTen);
                    cmd.Parameters.AddWithValue("@GioiTinh", (object)nd.GioiTinh ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NgSinh", (object)nd.NgSinh ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DiaChi", (object)nd.DiaChi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SDT", (object)nd.SDT ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)nd.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TK", nd.TK);
                    cmd.Parameters.AddWithValue("@MK", nd.MK ?? Array.Empty<byte>());
                    cmd.Parameters.AddWithValue("@isDeleted", nd.IsDeleted ? 1 : 0);
                    cmd.Parameters.AddWithValue("@Id", nd.NguoiDungID);

                    connection.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Cập nhật không thay đổi mật khẩu (MK)
        public static int UpdateWithoutPassword(NguoiDung nd)
        {
            if (nd == null) throw new ArgumentNullException(nameof(nd));

            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = @"
UPDATE NGUOIDUNG
SET HoTen = @HoTen,
    GioTinh = @GioiTinh,
    NgSinh = @NgSinh,
    DiaChi = @DiaChi,
    SDT = @SDT,
    Email = @Email,
    TK = @TK,
    isDeleted = @isDeleted
WHERE NguoiDungID = @Id";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@HoTen", nd.HoTen);
                    cmd.Parameters.AddWithValue("@GioiTinh", (object)nd.GioiTinh ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NgSinh", (object)nd.NgSinh ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DiaChi", (object)nd.DiaChi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SDT", (object)nd.SDT ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)nd.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TK", nd.TK);
                    cmd.Parameters.AddWithValue("@isDeleted", nd.IsDeleted ? 1 : 0);
                    cmd.Parameters.AddWithValue("@Id", nd.NguoiDungID);

                    connection.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Soft-delete theo object (set isDeleted = 1)
        public static int Delete(NguoiDung nd)
        {
            if (nd == null) throw new ArgumentNullException(nameof(nd));
            return SoftDelete(nd.NguoiDungID);
        }

        // Soft-delete nhiều người dùng
        public static int Delete(List<NguoiDung> arrNguoiDung)
        {
            if (arrNguoiDung == null) return 0;
            int count = 0;
            foreach (var nd in arrNguoiDung)
            {
                count += SoftDelete(nd.NguoiDungID);
            }
            return count;
        }

        // Soft-delete theo id (isDeleted = 1)
        public static int SoftDelete(int id)
        {
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = "UPDATE NGUOIDUNG SET isDeleted = 1 WHERE NguoiDungID = @Id";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    connection.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // (Tùy chọn) Xóa thật sự khỏi DB — dùng cẩn trọng
        public static int HardDelete(int id)
        {
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = "DELETE FROM NGUOIDUNG WHERE NguoiDungID = @Id";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    connection.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // --- Helper: ánh xạ SqlDataReader -> NguoiDung ---
        private static NguoiDung MapReaderToNguoiDung(SqlDataReader reader)
        {
            int id = reader.GetInt32(reader.GetOrdinal("NguoiDungID"));
            string hoTen = reader.IsDBNull(reader.GetOrdinal("HoTen")) ? string.Empty : reader.GetString(reader.GetOrdinal("HoTen"));

            char? gioiTinh = null;
            int ordGioiTinh = reader.GetOrdinal("GioTinh");
            if (!reader.IsDBNull(ordGioiTinh))
            {
                string gt = reader.GetString(ordGioiTinh);
                if (!string.IsNullOrEmpty(gt)) gioiTinh = gt[0];
            }

            DateTime ngSinh = DateTime.Now;
            int ordNgSinh = reader.GetOrdinal("NgSinh");
            if (!reader.IsDBNull(ordNgSinh))
            {
                ngSinh = reader.GetDateTime(ordNgSinh);
            }

            string diaChi = reader.IsDBNull(reader.GetOrdinal("DiaChi")) ? null : reader.GetString(reader.GetOrdinal("DiaChi"));
            string sdt = reader.IsDBNull(reader.GetOrdinal("SDT")) ? null : reader.GetString(reader.GetOrdinal("SDT"));
            string email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email"));
            string tk = reader.IsDBNull(reader.GetOrdinal("TK")) ? null : reader.GetString(reader.GetOrdinal("TK"));

            byte[] mk = Array.Empty<byte>();
            int ordMk = reader.GetOrdinal("MK");
            if (!reader.IsDBNull(ordMk))
            {
                mk = (byte[])reader["MK"];
            }

            bool isDeleted = false;
            int ordIsDeleted = reader.GetOrdinal("isDeleted");
            if (!reader.IsDBNull(ordIsDeleted))
            {
                // SQL Server BIT -> bool via Convert.ToBoolean
                isDeleted = Convert.ToBoolean(reader.GetValue(ordIsDeleted));
            }

            return new NguoiDung(
                id,
                hoTen,
                gioiTinh,
                ngSinh,
                diaChi,
                sdt,
                email,
                tk,
                mk,
                isDeleted
            );
        }
    }
}
