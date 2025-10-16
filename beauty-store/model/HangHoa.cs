using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class HangHoa
    {
        private int hangId;
        private string tenHang;
        private LoaiHang loaiHang;
        private NhaCungCap nhaCungCap;
        private string dvt;
        private DateTime? hsd;
        private decimal giaNhap;
        private decimal giaBan;
        private int soLuongTon;
        private string ghiChu;

        public HangHoa()
        {
            this.hangId = 0;
            this.tenHang = string.Empty;
            this.loaiHang = null;
            this.nhaCungCap = null;
            this.dvt = null;
            this.hsd = null;
            this.giaNhap = 0m;
            this.giaBan = 0m;
            this.soLuongTon = 0;
            this.ghiChu = null;
        }

        public HangHoa(int hangId, string tenHang, NhaCungCap nhaCungCap,
                       decimal giaNhap, decimal giaBan, int soLuongTon = 0,
                       LoaiHang loaiHang = null, string dvt = null, DateTime? hsd = null, string ghiChu = null)
        {
            this.hangId = hangId;
            this.TenHang = tenHang ?? throw new ArgumentNullException(nameof(tenHang));
            this.NhaCungCap = nhaCungCap ?? throw new ArgumentNullException(nameof(nhaCungCap));
            this.GiaNhap = giaNhap;
            this.GiaBan = giaBan;
            this.SoLuongTon = soLuongTon;
            this.loaiHang = loaiHang;
            this.dvt = dvt;
            this.hsd = hsd;
            this.ghiChu = ghiChu;
        }

        public int HangID
        {
            get => hangId;
            set => hangId = value;
        }

        public string TenHang
        {
            get => tenHang;
            set => tenHang = value ?? throw new ArgumentNullException(nameof(TenHang));
        }

        public LoaiHang LoaiHang
        {
            get => loaiHang;
            set => loaiHang = value;
        }

        public NhaCungCap NhaCungCap
        {
            get => nhaCungCap;
            set => nhaCungCap = value ?? throw new ArgumentNullException(nameof(NhaCungCap));
        }

        public string DVT
        {
            get => dvt;
            set => dvt = value;
        }

        public DateTime? HSD
        {
            get => hsd;
            set => hsd = value;
        }

        public decimal GiaNhap
        {
            get => giaNhap;
            set
            {
                if (value < 0) throw new ArgumentException("GiaNhap phải >= 0.");
                giaNhap = value;
            }
        }

        public decimal GiaBan
        {
            get => giaBan;
            set
            {
                if (value < 0) throw new ArgumentException("GiaBan phải >= 0.");
                giaBan = value;
            }
        }

        public int SoLuongTon
        {
            get => soLuongTon;
            set
            {
                if (value < 0) throw new ArgumentException("SoLuongTon phải >= 0.");
                soLuongTon = value;
            }
        }

        public string GhiChu
        {
            get => ghiChu;
            set => ghiChu = value;
        }

        public override string ToString()
        {
            return $"HangID={HangID}, TenHang={TenHang}, NCC={NhaCungCap?.Ten ?? "null"}, Ton={SoLuongTon}";
        }
    }
}
