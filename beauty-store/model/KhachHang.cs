using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class KhachHang
    {
        private NguoiDung nguoiDung;
        private string hangThanhVien;
        private int diemTichLuy;

        public KhachHang()
        {
            this.nguoiDung = null;
            this.hangThanhVien = null;
            this.diemTichLuy = 0;
        }

        public KhachHang(NguoiDung nguoiDung, string hangThanhVien = null, int diemTichLuy = 0)
        {
            this.NguoiDung = nguoiDung ?? throw new ArgumentNullException(nameof(nguoiDung));
            this.hangThanhVien = hangThanhVien;
            this.DiemTichLuy = diemTichLuy;
        }

        public NguoiDung NguoiDung
        {
            get => nguoiDung;
            set => nguoiDung = value ?? throw new ArgumentNullException(nameof(NguoiDung));
        }

        public string HangThanhVien
        {
            get => hangThanhVien;
            set => hangThanhVien = value;
        }

        public int DiemTichLuy
        {
            get => diemTichLuy;
            set
            {
                if (value < 0) throw new ArgumentException("DiemTichLuy không thể âm.");
                diemTichLuy = value;
            }
        }

        public override string ToString()
        {
            return $"KhachHang(User={NguoiDung?.TK ?? "null"}, DiemTichLuy={DiemTichLuy})";
        }
    }
}
