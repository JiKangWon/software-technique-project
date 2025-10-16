using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    internal class NhaCungCap
    {
        private int nccId;             // identity PK
        private string ten;            // NOT NULL
        private string diaChi;        // NULL
        private string sdt;           // NULL
        private string email;         // NULL

        public NhaCungCap()
        {
            nccId = 0;
            ten = string.Empty;
            diaChi = null;
            sdt = null;
            email = null;
        }

        public NhaCungCap(string ten, string diaChi = null, string sdt = null, string email = null)
        {
            nccId = 0;
            this.ten = ten ?? throw new ArgumentNullException(nameof(ten));
            this.diaChi = diaChi;
            this.sdt = sdt;
            this.email = email;
        }

        public NhaCungCap(int nccId, string ten, string diaChi, string sdt, string email)
        {
            this.nccId = nccId;
            this.ten = ten ?? throw new ArgumentNullException(nameof(ten));
            this.diaChi = diaChi;
            this.sdt = sdt;
            this.email = email;
        }

        public int NCCID
        {
            get => nccId;
            set => nccId = value;
        }

        public string Ten
        {
            get => ten;
            set => ten = value ?? throw new ArgumentNullException(nameof(Ten));
        }

        public string DiaChi
        {
            get => diaChi;
            set => diaChi = value;
        }

        public string SDT
        {
            get => sdt;
            set => sdt = value;
        }

        public string Email
        {
            get => email;
            set => email = value;
        }

        public override string ToString() => $"NCCID={NCCID}, Ten='{Ten}'";
    }

}
