using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class CTHD
    {
        private int cthdId;
        private HoaDon hoaDon;
        private HangHoa hangHoa;
        private decimal soLuong;
        private decimal donGia;

        public CTHD()
        {
            this.cthdId = 0;
            this.hoaDon = null;
            this.hangHoa = null;
            this.soLuong = 0m;
            this.donGia = 0m;
        }

        public CTHD(int cthdId, HoaDon hoaDon, HangHoa hangHoa, decimal soLuong, decimal donGia)
        {
            this.cthdId = cthdId;
            this.HoaDon = hoaDon ?? throw new ArgumentNullException(nameof(hoaDon));
            this.HangHoa = hangHoa ?? throw new ArgumentNullException(nameof(hangHoa));
            this.SoLuong = soLuong;
            this.DonGia = donGia;
        }

        public int CTHDID
        {
            get => cthdId;
            set => cthdId = value;
        }

        public HoaDon HoaDon
        {
            get => hoaDon;
            set => hoaDon = value ?? throw new ArgumentNullException(nameof(HoaDon));
        }

        public HangHoa HangHoa
        {
            get => hangHoa;
            set => hangHoa = value ?? throw new ArgumentNullException(nameof(HangHoa));
        }

        public decimal SoLuong
        {
            get => soLuong;
            set
            {
                if (value <= 0) throw new ArgumentException("SoLuong phải > 0.");
                soLuong = value;
            }
        }

        public decimal DonGia
        {
            get => donGia;
            set
            {
                if (value < 0) throw new ArgumentException("DonGia phải >= 0.");
                donGia = value;
            }
        }

        public override string ToString()
        {
            return $"CTHDID={CTHDID}, HoaDonID={HoaDon?.HoaDonID.ToString() ?? "null"}, Hang={HangHoa?.TenHang ?? "null"}, SoLuong={SoLuong}";
        }
    }
}
