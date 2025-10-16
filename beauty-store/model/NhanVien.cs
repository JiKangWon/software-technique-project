using System;

namespace beauty_store.model
{
    public class NhanVien
    {
        private NguoiDung nguoiDung;
        private DateTime ngThue;
        private decimal luong;
        private bool isActive;
        private DateTime? ngayNghiViec;
        private NhanVien quanLi;

        public NhanVien()
        {
            this.nguoiDung = null;
            this.ngThue = DateTime.Now.Date;
            this.luong = 0m;
            this.isActive = true;
            this.ngayNghiViec = null;
            this.quanLi = null;
        }

        // Constructor chính (có thể truyền quanLi)
        public NhanVien(NguoiDung nguoiDung, DateTime? ngThue = null,
                        decimal luong = 0m, bool isActive = true,
                        DateTime? ngayNghiViec = null, NhanVien quanLi = null)
        {
            this.NguoiDung = nguoiDung ?? throw new ArgumentNullException(nameof(nguoiDung));
            this.ngThue = ngThue ?? DateTime.Now.Date;
            this.Luong = luong;
            this.IsActive = isActive;
            this.NgayNghiViec = ngayNghiViec;
            this.quanLi = quanLi; // có thể null
        }
        public NhanVien(NguoiDung nguoiDung, 
                decimal luong = 0m, NhanVien quanLi = null)
        {
            this.NguoiDung = nguoiDung ?? throw new ArgumentNullException(nameof(nguoiDung));
            this.ngThue = DateTime.Now.Date;
            this.Luong = luong;
            this.IsActive = true;
            this.NgayNghiViec = null;
            this.quanLi = quanLi;
        }

        public NguoiDung NguoiDung
        {
            get => nguoiDung;
            set => nguoiDung = value ?? throw new ArgumentNullException(nameof(NguoiDung));
        }

        public DateTime NgThue
        {
            get => ngThue;
            set => ngThue = value;
        }

        public decimal Luong
        {
            get => luong;
            set
            {
                if (value < 0) throw new ArgumentException("Luong không thể âm.");
                luong = value;
            }
        }

        public bool IsActive
        {
            get => isActive;
            set => isActive = value;
        }

        public DateTime? NgayNghiViec
        {
            get => ngayNghiViec;
            set => ngayNghiViec = value;
        }

        // MỚI: property QuanLi (nullable)
        public NhanVien QuanLi
        {
            get => quanLi;
            set => quanLi = value; // cho phép null
        }

        public override string ToString()
        {
            // hiển thị tên user chính và tên quản lí nếu có
            string manager = QuanLi?.NguoiDung?.TK ?? "none";
            return $"NhanVien(User={NguoiDung?.TK ?? "null"}, Manager={manager}, NgThue={NgThue:d}, IsActive={IsActive})";
        }
    }
}
