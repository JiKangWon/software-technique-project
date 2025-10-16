using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    internal class HangHoa
    {
        private int hangId;           // identity PK
        private string tenHang;       // NOT NULL
        private int? loaiHangId;      // INT (nullable in schema)
        private int nccId;            // NOT NULL
        private string dvt;          // NVARCHAR(20) NULL
        private DateTime? hsd;        // DATE NULL
        private string ghiChu;       // NVARCHAR(300) NULL

        public HangHoa()
        {
            hangId = 0;
            tenHang = string.Empty;
            loaiHangId = null;
            nccId = 0;
            dvt = null;
            hsd = null;
            ghiChu = null;
        }

        public HangHoa(string tenHang, int nccId, int? loaiHangId = null, string dvt = null, DateTime? hsd = null, string ghiChu = null)
        {
            hangId = 0;
            this.tenHang = tenHang ?? throw new ArgumentNullException(nameof(tenHang));
            this.loaiHangId = loaiHangId;
            this.nccId = nccId;
            this.dvt = dvt;
            this.hsd = hsd;
            this.ghiChu = ghiChu;
        }

        public HangHoa(int hangId, string tenHang, int? loaiHangId, int nccId, string dvt, DateTime? hsd, string ghiChu)
        {
            this.hangId = hangId;
            this.tenHang = tenHang ?? throw new ArgumentNullException(nameof(tenHang));
            this.loaiHangId = loaiHangId;
            this.nccId = nccId;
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

        public int? LoaiHangID
        {
            get => loaiHangId;
            set => loaiHangId = value;
        }

        public int NCCID
        {
            get => nccId;
            set => nccId = value;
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

        public string GhiChu
        {
            get => ghiChu;
            set => ghiChu = value;
        }

        public override string ToString() => $"HangID={HangID}, Ten='{TenHang}'";
    }

}
