using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class HoaDon
    {
        private int hoaDonId;          // identity PK
        private int? khachHangId;      // NULL allowed
        private int nhanVienId;        // NOT NULL
        private DateTime ngayLapHD;    // DATETIME2 NOT NULL
        private decimal tongTien;      // DECIMAL(18,2) NOT NULL

        public HoaDon()
        {
            hoaDonId = 0;
            khachHangId = null;
            nhanVienId = 0;
            ngayLapHD = DateTime.Now;
            tongTien = 0m;
        }

        public HoaDon(int? khachHangId, int nhanVienId, DateTime ngayLapHD, decimal tongTien)
        {
            hoaDonId = 0;
            this.khachHangId = khachHangId;
            this.nhanVienId = nhanVienId;
            this.ngayLapHD = ngayLapHD;
            this.tongTien = tongTien;
        }

        public HoaDon(int hoaDonId, int? khachHangId, int nhanVienId, DateTime ngayLapHD, decimal tongTien)
        {
            this.hoaDonId = hoaDonId;
            this.khachHangId = khachHangId;
            this.nhanVienId = nhanVienId;
            this.ngayLapHD = ngayLapHD;
            this.tongTien = tongTien;
        }

        public int HoaDonID
        {
            get => hoaDonId;
            set => hoaDonId = value;
        }

        public int? KhachHangID
        {
            get => khachHangId;
            set => khachHangId = value;
        }

        public int NhanVienID
        {
            get => nhanVienId;
            set => nhanVienId = value;
        }

        public DateTime NgayLapHD
        {
            get => ngayLapHD;
            set => ngayLapHD = value;
        }

        public decimal TongTien
        {
            get => tongTien;
            set => tongTien = value;
        }

        public override string ToString() => $"HoaDonID={HoaDonID}, NV={NhanVienID}, Kh={KhachHangID}, Total={TongTien}";
    }

}
