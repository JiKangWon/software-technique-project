using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using beauty_store.model;

namespace beauty_store.database
{
    internal class NhanVienJoinDAO
    {
        public static List<NhanVienJoin> SelectAll()
        {
            List<NhanVienJoin> ds = new List<NhanVienJoin>();
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = "SELECT * FROM fn_GetNhanVienInfo()";
                SqlCommand cmd = new SqlCommand(sql, connection);
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int ordIsActive = reader.GetOrdinal("IsActive");
                    NhanVienJoin nv = new NhanVienJoin(
                        reader.GetInt32(reader.GetOrdinal("NhanVienID")),
                        reader.GetString(reader.GetOrdinal("HoTen")),
                        reader.IsDBNull(reader.GetOrdinal("GioiTinh")) ? (char?)null : reader.GetString(reader.GetOrdinal("GioiTinh"))[0],
                        reader.IsDBNull(reader.GetOrdinal("NgSinh")) ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("NgSinh")),
                        reader.IsDBNull(reader.GetOrdinal("DiaChi")) ? null : reader.GetString(reader.GetOrdinal("DiaChi")),
                        reader.IsDBNull(reader.GetOrdinal("SDT")) ? null : reader.GetString(reader.GetOrdinal("SDT")),
                        reader.GetString(reader.GetOrdinal("TK")),
                        reader.IsDBNull(reader.GetOrdinal("NgThue")) ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("NgThue")),
                        reader.GetDecimal(reader.GetOrdinal("Luong")),
                        reader.IsDBNull(reader.GetOrdinal("QuanLiID")) ? 0 : reader.GetInt32(reader.GetOrdinal("QuanLiID")),
                        reader.IsDBNull(ordIsActive) ? 0 : (reader.GetBoolean(ordIsActive) ? 1 : 0)
                    );
                    ds.Add(nv);
                }
            }
            return ds;
        }

        public static NhanVienJoin SelectById(int id)
        {
            NhanVienJoin nv = null;
            using (SqlConnection connection = DAOConnection.GetConnection())
            {
                string sql = "SELECT * FROM fn_GetNhanVienInfo() WHERE NhanVienID = @id";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@id", id);
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int ordIsActive = reader.GetOrdinal("IsActive");
                    nv = new NhanVienJoin(
                        reader.GetInt32(reader.GetOrdinal("NhanVienID")),
                        reader.GetString(reader.GetOrdinal("HoTen")),
                        reader.IsDBNull(reader.GetOrdinal("GioiTinh")) ? (char?)null : reader.GetString(reader.GetOrdinal("GioiTinh"))[0],
                        reader.IsDBNull(reader.GetOrdinal("NgSinh")) ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("NgSinh")),
                        reader.IsDBNull(reader.GetOrdinal("DiaChi")) ? null : reader.GetString(reader.GetOrdinal("DiaChi")),
                        reader.IsDBNull(reader.GetOrdinal("SDT")) ? null : reader.GetString(reader.GetOrdinal("SDT")),
                        reader.GetString(reader.GetOrdinal("TK")),
                        reader.IsDBNull(reader.GetOrdinal("NgThue")) ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("NgThue")),
                        reader.GetDecimal(reader.GetOrdinal("Luong")),
                        reader.IsDBNull(reader.GetOrdinal("QuanLiID")) ? 0 : reader.GetInt32(reader.GetOrdinal("QuanLiID")),
                        reader.IsDBNull(ordIsActive) ? 0 : (reader.GetBoolean(ordIsActive) ? 1 : 0)
                    );
                }
            }
            return nv;
        }
    }
}
