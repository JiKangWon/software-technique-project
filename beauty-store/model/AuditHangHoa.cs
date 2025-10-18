using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_store.model
{
    public class AuditHangHoa
    {
        public int AuditID { get; set; }
        public int HangID { get; set; }
        public string ActionType { get; set; }
        public DateTime ActionTime { get; set; }
        public string ActionBy { get; set; }
        public int? OldSoLuong { get; set; }
        public int? NewSoLuong { get; set; }
        public string LyDo { get; set; }
    }
}
