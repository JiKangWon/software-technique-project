using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class PhieuNhapHang
    {
        private int id;
        private NhanVien nhanVien;
        private DateTime ngayNhap;
        private string ghiChu;

        public PhieuNhapHang()
        {
            this.id = 0;
            this.nhanVien = null;
            this.ngayNhap = DateTime.Now;
            this.ghiChu = null;
        }

        public PhieuNhapHang(int id, NhanVien nhanVien, DateTime? ngayNhap = null, string ghiChu = null)
        {
            this.id = id;
            this.NhanVien = nhanVien ?? throw new ArgumentNullException(nameof(nhanVien));
            this.ngayNhap = ngayNhap ?? DateTime.Now;
            this.ghiChu = ghiChu;
        }

        public int ID
        {
            get => id;
            set => id = value;
        }

        public NhanVien NhanVien
        {
            get => nhanVien;
            set => nhanVien = value ?? throw new ArgumentNullException(nameof(NhanVien));
        }

        public DateTime NgayNhap
        {
            get => ngayNhap;
            set => ngayNhap = value;
        }

        public string GhiChu
        {
            get => ghiChu;
            set => ghiChu = value;
        }

        public override string ToString()
        {
            return $"PhieuNhap ID={ID}, NhanVien={NhanVien?.NguoiDung?.TK ?? "null"}, NgayNhap={NgayNhap:g}";
        }
    }
}
