using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using beauty_store.model;

namespace beauty_store.database
{
    internal class NguoiDungDAO
    {
        public static List<NguoiDung> selectAll()
        {
            List<NguoiDung> arrNguoiDung = new List<NguoiDung>();
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = "SELECT * FROM NGUOIDUNG WHERE ISDELETED=0";
                SqlCommand cmd = new SqlCommand(sql, connection);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    NguoiDung nd = new NguoiDung(
                        reader.GetInt32(reader.GetOrdinal("NguoiDungID")),
                        reader.GetString(reader.GetOrdinal("HoTen")),
                        reader.IsDBNull(reader.GetOrdinal("GioiTinh")) ? (char?)null : reader.GetString(reader.GetOrdinal("GioiTinh"))[0],
                        reader.IsDBNull(reader.GetOrdinal("NgSinh")) ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("NgSinh")),
                        reader.IsDBNull(reader.GetOrdinal("DiaChi")) ? null : reader.GetString(reader.GetOrdinal("DiaChi")),
                        reader.IsDBNull(reader.GetOrdinal("SDT")) ? null : reader.GetString(reader.GetOrdinal("SDT")),
                        reader.GetString(reader.GetOrdinal("TK")),
                        (byte[])reader["MK"]
                    );
                    arrNguoiDung.Add(nd);
                }
                reader.Close();
            }
            return arrNguoiDung;
        }

        // Lấy theo ID
        public static NguoiDung selectById(int id)
        {
            NguoiDung nd = null;
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = "SELECT * FROM NGUOIDUNG WHERE NguoiDungID=@id";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@id", id);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    nd = new NguoiDung(
                        reader.GetInt32(reader.GetOrdinal("NguoiDungID")),
                        reader.GetString(reader.GetOrdinal("HoTen")),
                        reader.IsDBNull(reader.GetOrdinal("GioiTinh")) ? (char?)null : reader.GetString(reader.GetOrdinal("GioiTinh"))[0],
                        reader.IsDBNull(reader.GetOrdinal("NgSinh")) ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("NgSinh")),
                        reader.IsDBNull(reader.GetOrdinal("DiaChi")) ? null : reader.GetString(reader.GetOrdinal("DiaChi")),
                        reader.IsDBNull(reader.GetOrdinal("SDT")) ? null : reader.GetString(reader.GetOrdinal("SDT")),
                        reader.GetString(reader.GetOrdinal("TK")),
                        (byte[])reader["MK"]
                    );
                }
                reader.Close();
            }
            return nd;
        }
        public static NguoiDung selectByUsername(string username)
        {
            NguoiDung nd = null;
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = "SELECT * FROM NGUOIDUNG WHERE tk=@tk";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@tk", username);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    nd = new NguoiDung(
                        reader.GetInt32(reader.GetOrdinal("NguoiDungID")),
                        reader.GetString(reader.GetOrdinal("HoTen")),
                        reader.IsDBNull(reader.GetOrdinal("GioiTinh")) ? (char?)null : reader.GetString(reader.GetOrdinal("GioiTinh"))[0],
                        reader.IsDBNull(reader.GetOrdinal("NgSinh")) ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("NgSinh")),
                        reader.IsDBNull(reader.GetOrdinal("DiaChi")) ? null : reader.GetString(reader.GetOrdinal("DiaChi")),
                        reader.IsDBNull(reader.GetOrdinal("SDT")) ? null : reader.GetString(reader.GetOrdinal("SDT")),
                        reader.GetString(reader.GetOrdinal("TK")),
                        (byte[])reader["MK"]
                    );
                }
                reader.Close();
            }
            return nd;
        }
        // Thêm 1 người dùng
        public static int insert(NguoiDung nd)
        {
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = @"
                INSERT INTO NGUOIDUNG(HoTen, GioiTinh, NgSinh, DiaChi, SDT, TK, MK) 
                VALUES (@HoTen, @GioiTinh, @NgSinh, @DiaChi, @SDT, @TK, @MK)
                SELECT CAST(SCOPE_IDENTITY() AS int);";
                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@HoTen", nd.HoTen);
                cmd.Parameters.AddWithValue("@GioiTinh", (object)nd.GioiTinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NgSinh", (object)nd.NgSinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiaChi", (object)nd.DiaChi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SDT", (object)nd.SDT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TK", nd.TK);
                cmd.Parameters.AddWithValue("@MK", nd.MK);
                
                connection.Open();
                int newId = (int) cmd.ExecuteScalar();
                nd.NguoiDungID = newId;

                return 1;
            }
        }

        // Thêm nhiều người dùng
        public static int insert(List<NguoiDung> arrNguoiDung)
        {
            int count = 0;
            foreach (var nd in arrNguoiDung)
            {
                count += insert(nd);
            }
            return count;
        }

        // Cập nhật
        public static int update(NguoiDung nd)
        {
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = @"
                UPDATE NGUOIDUNG 
                SET HoTen=@HoTen, GioiTinh=@GioiTinh, NgSinh=@NgSinh, DiaChi=@DiaChi, SDT=@SDT, TK=@TK, MK=@MK
                WHERE NguoiDungID=@Id";
                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@HoTen", nd.HoTen);
                cmd.Parameters.AddWithValue("@GioiTinh", (object)nd.GioiTinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NgSinh", (object)nd.NgSinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiaChi", (object)nd.DiaChi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SDT", (object)nd.SDT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TK", nd.TK);
                cmd.Parameters.AddWithValue("@MK", nd.MK);
                cmd.Parameters.AddWithValue("@Id", nd.NguoiDungID);

                connection.Open();
                return cmd.ExecuteNonQuery();
            }
        }
        public static int updateWithoutPassword(NguoiDung nd)
        {
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = @"
                UPDATE NGUOIDUNG 
                SET HoTen=@HoTen, GioiTinh=@GioiTinh, NgSinh=@NgSinh, DiaChi=@DiaChi, SDT=@SDT, TK=@TK
                WHERE NguoiDungID=@Id";
                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@HoTen", nd.HoTen);
                cmd.Parameters.AddWithValue("@GioiTinh", (object)nd.GioiTinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NgSinh", (object)nd.NgSinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiaChi", (object)nd.DiaChi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SDT", (object)nd.SDT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TK", nd.TK);
                cmd.Parameters.AddWithValue("@Id", nd.NguoiDungID);

                connection.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Xóa theo object
        public static int delete(NguoiDung nd)
        {
            return delete(nd.NguoiDungID);
        }

        // Xóa nhiều người
        public static int delete(List<NguoiDung> arrNguoiDung)
        {
            int count = 0;
            foreach (var nd in arrNguoiDung)
            {
                count += delete(nd.NguoiDungID);
            }
            return count;
        }

        // Xóa theo id
        public static int delete(int id)
        {
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = "DELETE FROM NGUOIDUNG WHERE NguoiDungID=@Id";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@Id", id);

                connection.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }

}
