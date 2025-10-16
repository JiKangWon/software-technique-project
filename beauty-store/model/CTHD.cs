using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    internal class CTHD
    {
        private int cthdId;           // identity PK
        private int hoaDonId;         // FK -> HoaDon
        private int hangId;           // FK -> HangHoa
        private decimal soLuong;      // DECIMAL(18,3)
        private decimal donGia;       // DECIMAL(18,2)
        private decimal giamGia;      // DECIMAL(18,2) default 0
        

        public CTHD()
        {
            cthdId = 0;
            hoaDonId = 0;
            hangId = 0;
            soLuong = 0m;
            donGia = 0m;
            giamGia = 0m;
        }

        public CTHD(int hoaDonId, int hangId, decimal soLuong, decimal donGia, decimal giamGia = 0m)
        {
            cthdId = 0;
            this.hoaDonId = hoaDonId;
            this.hangId = hangId;
            this.soLuong = soLuong;
            this.donGia = donGia;
            this.giamGia = giamGia;
        }

        public CTHD(int cthdId, int hoaDonId, int hangId, decimal soLuong, decimal donGia, decimal giamGia)
        {
            this.cthdId = cthdId;
            this.hoaDonId = hoaDonId;
            this.hangId = hangId;
            this.soLuong = soLuong;
            this.donGia = donGia;
            this.giamGia = giamGia;
        }

        public int CTHDID
        {
            get => cthdId;
            set => cthdId = value;
        }

        public int HoaDonID
        {
            get => hoaDonId;
            set => hoaDonId = value;
        }

        public int HangID
        {
            get => hangId;
            set => hangId = value;
        }

        public decimal SoLuong
        {
            get => soLuong;
            set => soLuong = value;
        }

        public decimal DonGia
        {
            get => donGia;
            set => donGia = value;
        }

        public decimal GiamGia
        {
            get => giamGia;
            set => giamGia = value;
        }

        public override string ToString() => $"CTHDID={CTHDID}, HoaDonID={HoaDonID}, HangID={HangID}, Qty={SoLuong}";
    }

}
