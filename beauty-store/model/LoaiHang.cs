using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    internal class LoaiHang
    {
        private int loaiHangId;       // identity PK
        private string tenLoaiHang;   // NOT NULL

        public LoaiHang()
        {
            loaiHangId = 0;
            tenLoaiHang = string.Empty;
        }

        public LoaiHang(string tenLoaiHang)
        {
            loaiHangId = 0;
            this.tenLoaiHang = tenLoaiHang ?? throw new ArgumentNullException(nameof(tenLoaiHang));
        }

        public LoaiHang(int loaiHangId, string tenLoaiHang)
        {
            this.loaiHangId = loaiHangId;
            this.tenLoaiHang = tenLoaiHang ?? throw new ArgumentNullException(nameof(tenLoaiHang));
        }

        public int LoaiHangID
        {
            get => loaiHangId;
            set => loaiHangId = value;
        }

        public string TenLoaiHang
        {
            get => tenLoaiHang;
            set => tenLoaiHang = value ?? throw new ArgumentNullException(nameof(TenLoaiHang));
        }

        public override string ToString() => $"LoaiHangID={LoaiHangID}, Ten='{TenLoaiHang}'";
    }

}
