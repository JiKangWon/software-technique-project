using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    internal class HangNhap
    {
        private int id;               // identity PK
        private int phieuNhapId;      // NOT NULL
        private int hangId;           // FK -> HangHoa

        public HangNhap()
        {
            id = 0;
            phieuNhapId = 0;
            hangId = 0;
        }

        public HangNhap(int phieuNhapId, int hangId)
        {
            id = 0;
            this.phieuNhapId = phieuNhapId;
            this.hangId = hangId;
        }

        public HangNhap(int id, int phieuNhapId, int hangId)
        {
            this.id = id;
            this.phieuNhapId = phieuNhapId;
            this.hangId = hangId;
        }

        public int ID
        {
            get => id;
            set => id = value;
        }

        public int PhieuNhap_ID
        {
            get => phieuNhapId;
            set => phieuNhapId = value;
        }

        public int HangID
        {
            get => hangId;
            set => hangId = value;
        }

        public override string ToString() => $"HangNhap ID={ID}, PhieuNhap={PhieuNhap_ID}, HangID={HangID}";
    }

}
