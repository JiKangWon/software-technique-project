using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class NhanVien
    {
        private int nhanVienId;         // PK, chung với NguoiDung
        private DateTime ngThue;        // NOT NULL
        private decimal luong;          // NOT NULL
        private int quanLiId;
        private int isActive;

        public NhanVien()
        {
            this.nhanVienId = 0;
            this.ngThue = DateTime.Now.Date;
            this.luong = 0m;
            this.quanLiId = 0;
            this.isActive = 1;
        }

        // Constructor tạo mới (chưa có ID)
        public NhanVien(DateTime ngThue, decimal luong, int quanLiId)
        {
            this.nhanVienId = 0;
            this.ngThue = ngThue;
            this.luong = luong;
            this.quanLiId = quanLiId;
            this.isActive = 1;
        }

        // Full constructor (có ID)
        public NhanVien(int nhanVienId, DateTime ngThue, decimal luong, int quanLiId)
        {
            this.nhanVienId = nhanVienId;
            this.ngThue = ngThue;
            this.luong = luong;
            this.quanLiId =quanLiId;
            this.isActive = 1;
        }
        public NhanVien(int nhanVienId, DateTime ngThue, decimal luong, int quanLiId, int isActive)
        {
            this.nhanVienId = nhanVienId;
            this.ngThue = ngThue;
            this.luong = luong;
            this.quanLiId = quanLiId;
            this.isActive = isActive;
        }
        public NhanVien(int nhanVienId,  decimal luong, int quanLiId)
        {
            this.nhanVienId = nhanVienId;
            this.ngThue = DateTime.Now;
            this.luong = luong;
            this.quanLiId = quanLiId;
            this.isActive = 1;
        }
        public NhanVien(NhanVienJoin nhanVienJoin)
        {
            this.nhanVienId = nhanVienJoin.NhanVienID;
            this.ngThue = nhanVienJoin.NgayThue;
            this.luong = nhanVienJoin.Luong;
            this.isActive = nhanVienJoin.IsActive;
        }

        public int NhanVienID
        {
            get => nhanVienId;
            set => nhanVienId = value;
        }

        public int QuanLiID
        {
            get => quanLiId;
            set => quanLiId = value;
        }

        public DateTime NgThue
        {
            get => ngThue;
            set => ngThue = value;
        }

        public decimal Luong
        {
            get => luong;
            set => luong = value;
        }
        public int IsActive
        {
            get => isActive;
            set => isActive = value;
        }

        public override string ToString() => $"NhanVienID={NhanVienID}, NgThue={NgThue:d}, Luong={Luong}, IsActive={IsActive}";
    }

}
