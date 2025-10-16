using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class NhanVienJoin
    {
        private int nhanVienID;
        private string hoTen;
        private char? gioiTinh;
        private DateTime ngSinh;
        private string diaChi;
        private string sdt;
        private string username;
        private DateTime ngayThue;
        private decimal luong;
        private int quanLiID;
        private int isActive;

        // Constructors
        public NhanVienJoin()
        {
            nhanVienID = 0;
            hoTen = string.Empty;
            gioiTinh = null;
            ngSinh = DateTime.Now;
            diaChi = null;
            sdt = null;
            username = string.Empty;
            ngayThue = DateTime.Now;
            luong = 0;
            quanLiID = 0;
            isActive = 1;
        }
        public NhanVienJoin(NguoiDung nd, NhanVien nv)
        {
            nhanVienID = nd.NguoiDungID;
            hoTen = nd.HoTen;
            gioiTinh = nd.GioiTinh;
            ngSinh = nd.NgSinh;
            diaChi = nd.DiaChi;
            sdt = nd.SDT;
            username = nd.TK;
            ngayThue = nv.NgThue;
            luong = nv.Luong;
            quanLiID = nv.QuanLiID;
            isActive = nv.IsActive;
        }

        public NhanVienJoin(int nhanVienID, string hoTen, char? gioiTinh, DateTime ngSinh,
                            string diaChi, string sdt, string username,
                            DateTime ngayThue, decimal luong, int quanLiID, int isActive)
        {
            this.nhanVienID = nhanVienID;
            this.hoTen = hoTen ?? throw new ArgumentNullException(nameof(hoTen));
            this.gioiTinh = gioiTinh;
            this.ngSinh = ngSinh;
            this.diaChi = diaChi;
            this.sdt = sdt;
            this.username = username ?? throw new ArgumentNullException(nameof(username));
            this.ngayThue = ngayThue;
            this.luong = luong;
            this.quanLiID = quanLiID;
            this.isActive = isActive;
        }

        // Properties
        public int NhanVienID
        {
            get => nhanVienID;
            set => nhanVienID = value;
        }

        public string HoTen
        {
            get => hoTen;
            set => hoTen = value ?? throw new ArgumentNullException(nameof(HoTen));
        }

        public char? GioiTinh
        {
            get => gioiTinh;
            set
            {
                if (value != null && value != 'M' && value != 'F')
                    throw new ArgumentException("GioiTinh chỉ nhận 'M', 'F' hoặc null.");
                gioiTinh = value;
            }
        }

        public DateTime NgSinh
        {
            get => ngSinh;
            set => ngSinh = value;
        }

        public string DiaChi
        {
            get => diaChi;
            set => diaChi = value;
        }

        public string SDT
        {
            get => sdt;
            set => sdt = value;
        }

        public string Username
        {
            get => username;
            set => username = value ?? throw new ArgumentNullException(nameof(Username));
        }

        public DateTime NgayThue
        {
            get => ngayThue;
            set => ngayThue = value;
        }

        public decimal Luong
        {
            get => luong;
            set => luong = value;
        }

        public int QuanLiID
        {
            get => quanLiID;
            set => quanLiID = value;
        }
        public int IsActive
        {
            get => isActive;
            set => isActive = value;
        }
        public override string ToString()
        {
            return $"NhanVienID={NhanVienID}, HoTen={HoTen}, Username={Username}, Luong={Luong}, QuanLyID={quanLiID}";
        }
    }
}
