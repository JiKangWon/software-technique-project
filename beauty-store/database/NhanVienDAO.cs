using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using beauty_store.model;

namespace beauty_store.database
{
    internal class NhanVienDAO
    {
        public static List<NhanVien> SelectAll()
        {
            var list = new List<NhanVien>();
            string sql = "SELECT NhanVienID, NgThue, Luong, QUANLIID FROM NhanVien";

            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    int ordId = r.GetOrdinal("NhanVienID");
                    int ordNgThue = r.GetOrdinal("NgThue");
                    int ordLuong = r.GetOrdinal("Luong");
                    int ordQL = r.GetOrdinal("QUANLIID");

                    while (r.Read())
                    {
                        var nv = new NhanVien(
                            r.GetInt32(ordId),
                            r.IsDBNull(ordNgThue) ? DateTime.Now.Date : r.GetDateTime(ordNgThue),
                            r.IsDBNull(ordLuong) ? 0m : r.GetDecimal(ordLuong),
                            r.GetInt32(ordQL)
                        );
                        list.Add(nv);
                    }
                }
            }
            return list;
        }
        public static List<NhanVien> SelectAllActive()
        {
            var list = new List<NhanVien>();
            string sql = "SELECT NhanVienID, NgThue, Luong, QUANLIID FROM NhanVien WHERE NhanVien.IsActive=1";

            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    int ordId = r.GetOrdinal("NhanVienID");
                    int ordNgThue = r.GetOrdinal("NgThue");
                    int ordLuong = r.GetOrdinal("Luong");
                    int ordQL = r.GetOrdinal("QUANLIID");

                    while (r.Read())
                    {
                        var nv = new NhanVien(
                            r.GetInt32(ordId),
                            r.IsDBNull(ordNgThue) ? DateTime.Now.Date : r.GetDateTime(ordNgThue),
                            r.IsDBNull(ordLuong) ? 0m : r.GetDecimal(ordLuong),
                            r.GetInt32(ordQL)
                        );
                        list.Add(nv);
                    }
                }
            }
            return list;
        }

        public static NhanVien SelectById(int id)
        {
            NhanVien nv = null;
            string sql = "SELECT NhanVienID, NgThue, Luong, QUANLIID, IsActive FROM NhanVien WHERE NhanVienID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        int ordIsActive = r.GetOrdinal("IsActive");
                        int ordQuanLi = r.GetOrdinal("QUANLIID");
                        nv = new NhanVien(
                            r.GetInt32(r.GetOrdinal("NhanVienID")),
                            r.IsDBNull(r.GetOrdinal("NgThue")) ? DateTime.Now.Date : r.GetDateTime(r.GetOrdinal("NgThue")),
                            r.IsDBNull(r.GetOrdinal("Luong")) ? 0m : r.GetDecimal(r.GetOrdinal("Luong")),
                            r.IsDBNull(ordQuanLi) ? 0 : r.GetInt32(ordQuanLi),
                            r.IsDBNull(ordIsActive) ? 0 : (r.GetBoolean(ordIsActive) ? 1 : 0)
                        );
                    }
                }
            }
            return nv;
        }

        public static int Insert(NhanVien item)
        {
            string sql = @"INSERT INTO NhanVien (NhanVienID, NgThue, Luong, QUANLIID) VALUES (@id, @ngThue, @luong, @QUANLIID)";
            // Note: NhanVienID is PK that references NguoiDungID — caller should ensure NguoiDung exists and provide id.
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", item.NhanVienID);
                cmd.Parameters.AddWithValue("@ngThue", item.NgThue);
                cmd.Parameters.AddWithValue("@luong", item.Luong);
                cmd.Parameters.AddWithValue("@QUANLIID", item.QuanLiID);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Insert(List<NhanVien> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Insert(it);
            return cnt;
        }

        public static int Update(NhanVien item)
        {
            string sql = @"UPDATE NhanVien SET NgThue=@ngThue, Luong=@luong, IsActive=@isActive WHERE NhanVienID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ngThue", item.NgThue);
                cmd.Parameters.AddWithValue("@luong", item.Luong);
                cmd.Parameters.AddWithValue("@id", item.NhanVienID);
                cmd.Parameters.AddWithValue("@isActive", item.IsActive);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Delete(NhanVien item) => Delete(item.NhanVienID);

        public static int Delete(List<NhanVien> items)
        {
            int cnt = 0;
            foreach (var it in items) cnt += Delete(it.NhanVienID);
            return cnt;
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM NhanVien WHERE NhanVienID=@id";
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
        public static int Offboard(int nhanVienID, string lyDo)
        {
            using (var conn = DAOConnection.GetConnection())
            using (var cmd = new SqlCommand("sp_OffboardNhanVien", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NhanVienID", nhanVienID);
                cmd.Parameters.AddWithValue("@LyDo", lyDo);

                if (conn.State == ConnectionState.Closed) conn.Open();
                return cmd.ExecuteNonQuery(); // trả về số dòng bị ảnh hưởng
            }
        }


    }
}
