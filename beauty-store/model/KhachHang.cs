using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    internal class KhachHang
    {
        private int khachHangId;        // PK (chung với NguoiDung)
        private string hangThanhVien;  // VARCHAR NULL
        private int diemTichLuy;        // NOT NULL

        public KhachHang()
        {
            khachHangId = 0;
            hangThanhVien = null;
            diemTichLuy = 0;
        }

        public KhachHang(string hangThanhVien, int diemTichLuy)
        {
            khachHangId = 0;
            this.hangThanhVien = hangThanhVien;
            this.diemTichLuy = diemTichLuy;
        }

        public KhachHang(int khachHangId, string hangThanhVien, int diemTichLuy)
        {
            this.khachHangId = khachHangId;
            this.hangThanhVien = hangThanhVien;
            this.diemTichLuy = diemTichLuy;
        }

        public int KhachHangID
        {
            get => khachHangId;
            set => khachHangId = value;
        }

        public string HangThanhVien
        {
            get => hangThanhVien;
            set => hangThanhVien = value;
        }

        public int DiemTichLuy
        {
            get => diemTichLuy;
            set => diemTichLuy = value;
        }

        public override string ToString() => $"KhachHangID={KhachHangID}, Hang={HangThanhVien}, Diem={DiemTichLuy}";
    }

}
