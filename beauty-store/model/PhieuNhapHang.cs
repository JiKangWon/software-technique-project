using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    internal class PhieuNhapHang
    {
        private int id;               // identity PK
        private int idHangNhap;       // FK -> HangNhap.ID
        private int nhanVienId;       // FK -> NhanVien
        private DateTime ngayNhap;    // DATETIME2 NOT NULL
        private int soLuong;          // INT NOT NULL
        private decimal donGiaNhap;   // DECIMAL(18,2) NOT NULL
        private string ghiChu;       // NVARCHAR(300) NULL

        public PhieuNhapHang()
        {
            id = 0;
            idHangNhap = 0;
            nhanVienId = 0;
            ngayNhap = DateTime.Now;
            soLuong = 0;
            donGiaNhap = 0m;
            ghiChu = null;
        }

        public PhieuNhapHang(int idHangNhap, int nhanVienId, DateTime ngayNhap, int soLuong, decimal donGiaNhap, string ghiChu = null)
        {
            id = 0;
            this.idHangNhap = idHangNhap;
            this.nhanVienId = nhanVienId;
            this.ngayNhap = ngayNhap;
            this.soLuong = soLuong;
            this.donGiaNhap = donGiaNhap;
            this.ghiChu = ghiChu;
        }

        public PhieuNhapHang(int id, int idHangNhap, int nhanVienId, DateTime ngayNhap, int soLuong, decimal donGiaNhap, string ghiChu)
        {
            this.id = id;
            this.idHangNhap = idHangNhap;
            this.nhanVienId = nhanVienId;
            this.ngayNhap = ngayNhap;
            this.soLuong = soLuong;
            this.donGiaNhap = donGiaNhap;
            this.ghiChu = ghiChu;
        }

        public int ID
        {
            get => id;
            set => id = value;
        }

        public int IDHangNhap
        {
            get => idHangNhap;
            set => idHangNhap = value;
        }

        public int NhanVienID
        {
            get => nhanVienId;
            set => nhanVienId = value;
        }

        public DateTime NgayNhap
        {
            get => ngayNhap;
            set => ngayNhap = value;
        }

        public int SoLuong
        {
            get => soLuong;
            set => soLuong = value;
        }

        public decimal DonGiaNhap
        {
            get => donGiaNhap;
            set => donGiaNhap = value;
        }

        public string GhiChu
        {
            get => ghiChu;
            set => ghiChu = value;
        }

        public override string ToString() => $"PNH ID={ID}, HangNhap={IDHangNhap}, NV={NhanVienID}, Qty={SoLuong}";
    }

}
