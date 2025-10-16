using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class HangNhap
    {
        private int id;
        private PhieuNhapHang phieuNhap;
        private HangHoa hangHoa;
        private int soLuong;
        private decimal donGiaNhap;

        public HangNhap()
        {
            this.id = 0;
            this.phieuNhap = null;
            this.hangHoa = null;
            this.soLuong = 0;
            this.donGiaNhap = 0m;
        }

        public HangNhap(int id, PhieuNhapHang phieuNhap, HangHoa hangHoa, int soLuong, decimal donGiaNhap)
        {
            this.id = id;
            this.PhieuNhap = phieuNhap ?? throw new ArgumentNullException(nameof(phieuNhap));
            this.HangHoa = hangHoa ?? throw new ArgumentNullException(nameof(hangHoa));
            this.SoLuong = soLuong;
            this.DonGiaNhap = donGiaNhap;
        }

        public int ID
        {
            get => id;
            set => id = value;
        }

        public PhieuNhapHang PhieuNhap
        {
            get => phieuNhap;
            set => phieuNhap = value ?? throw new ArgumentNullException(nameof(PhieuNhap));
        }

        public HangHoa HangHoa
        {
            get => hangHoa;
            set => hangHoa = value ?? throw new ArgumentNullException(nameof(HangHoa));
        }

        public int SoLuong
        {
            get => soLuong;
            set
            {
                if (value <= 0) throw new ArgumentException("SoLuong phải > 0.");
                soLuong = value;
            }
        }

        public decimal DonGiaNhap
        {
            get => donGiaNhap;
            set
            {
                if (value < 0) throw new ArgumentException("DonGiaNhap phải >= 0.");
                donGiaNhap = value;
            }
        }

        public override string ToString()
        {
            return $"HangNhap ID={ID}, Hang={HangHoa?.TenHang ?? "null"}, SoLuong={SoLuong}";
        }
    }
}
