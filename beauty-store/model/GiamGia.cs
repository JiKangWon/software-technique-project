using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class GiamGia
    {
        private int maGiam;
        private KhachHang khachHang;
        private int phanTram;
        private string moTa;

        public GiamGia()
        {
            this.maGiam = 0;
            this.khachHang = null;
            this.phanTram = 0;
            this.moTa = null;
        }

        public GiamGia(int maGiam, KhachHang khachHang, int phanTram, string moTa = null)
        {
            this.maGiam = maGiam;
            this.KhachHang = khachHang ?? throw new ArgumentNullException(nameof(khachHang));
            this.PhanTram = phanTram;
            this.moTa = moTa;
        }

        public int MaGiam
        {
            get => maGiam;
            set => maGiam = value;
        }

        public KhachHang KhachHang
        {
            get => khachHang;
            set => khachHang = value ?? throw new ArgumentNullException(nameof(KhachHang));
        }

        public int PhanTram
        {
            get => phanTram;
            set
            {
                if (value < 0 || value > 100) throw new ArgumentException("PhanTram phải trong khoảng 0..100.");
                phanTram = value;
            }
        }

        public string MoTa
        {
            get => moTa;
            set => moTa = value;
        }

        public override string ToString()
        {
            return $"MaGiam={MaGiam}, KhachHang={KhachHang?.NguoiDung?.TK ?? "null"}, PhanTram={PhanTram}%";
        }
    }
}
