using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class NhaCungCap
    {
        private int nccId;
        private string ten;
        private string diaChi;
        private string sdt;
        private string email;

        public NhaCungCap()
        {
            this.nccId = 0;
            this.ten = string.Empty;
            this.diaChi = null;
            this.sdt = null;
            this.email = null;
        }

        public NhaCungCap(int nccId, string ten, string diaChi = null, string sdt = null, string email = null)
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

        public override string ToString()
        {
            return $"NCCID={NCCID}, Ten={Ten}";
        }
    }
}
