using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class HoaDon
    {
        private int hoaDonId;
        private KhachHang khachHang; // nullable
        private NhanVien nhanVien;
        private DateTime ngayLapHD;
        private decimal tongTien;
        private decimal giamGia;
        private decimal thanhTien;
        private string ghiChu;
        private bool xacNhan;
        private List<CTHD> chiTiet;

        public HoaDon()
        {
            this.hoaDonId = 0;
            this.khachHang = null;
            this.nhanVien = null;
            this.ngayLapHD = DateTime.Now;
            this.tongTien = 0m;
            this.giamGia = 0m;
            this.thanhTien = 0m;
            this.ghiChu = null;
            this.xacNhan = false;
            this.chiTiet = new List<CTHD>();
        }

        public HoaDon(int hoaDonId, NhanVien nhanVien, KhachHang khachHang = null,
                      DateTime? ngayLapHD = null, decimal tongTien = 0m,
                      decimal giamGia = 0m, decimal thanhTien = 0m,
                      string ghiChu = null, bool xacNhan = false, List<CTHD> chiTiet = null)
        {
            this.hoaDonId = hoaDonId;
            this.NhanVien = nhanVien ?? throw new ArgumentNullException(nameof(nhanVien));
            this.KhachHang = khachHang;
            this.ngayLapHD = ngayLapHD ?? DateTime.Now;
            this.TongTien = tongTien;
            this.GiamGia = giamGia;
            this.ThanhTien = thanhTien;
            this.ghiChu = ghiChu;
            this.xacNhan = xacNhan;
            this.chiTiet = chiTiet ?? new List<CTHD>();
        }

        public int HoaDonID
        {
            get => hoaDonId;
            set => hoaDonId = value;
        }

        public KhachHang KhachHang
        {
            get => khachHang;
            set => khachHang = value; // có thể null
        }

        public NhanVien NhanVien
        {
            get => nhanVien;
            set => nhanVien = value ?? throw new ArgumentNullException(nameof(NhanVien));
        }

        public DateTime NgayLapHD
        {
            get => ngayLapHD;
            set => ngayLapHD = value;
        }

        public decimal TongTien
        {
            get => tongTien;
            set
            {
                if (value < 0) throw new ArgumentException("TongTien phải >= 0.");
                tongTien = value;
            }
        }

        public decimal GiamGia
        {
            get => giamGia;
            set
            {
                if (value < 0) throw new ArgumentException("GiamGia phải >= 0.");
                giamGia = value;
            }
        }

        public decimal ThanhTien
        {
            get => thanhTien;
            set
            {
                if (value < 0) throw new ArgumentException("ThanhTien phải >= 0.");
                thanhTien = value;
            }
        }

        public string GhiChu
        {
            get => ghiChu;
            set => ghiChu = value;
        }

        public bool XacNhan
        {
            get => xacNhan;
            set => xacNhan = value;
        }

        public List<CTHD> ChiTiet
        {
            get => chiTiet;
            set => chiTiet = value ?? new List<CTHD>();
        }

        public override string ToString()
        {
            return $"HoaDonID={HoaDonID}, NhanVien={NhanVien?.NguoiDung?.TK ?? "null"}, ThanhTien={ThanhTien}, XacNhan={XacNhan}";
        }
    }
}
