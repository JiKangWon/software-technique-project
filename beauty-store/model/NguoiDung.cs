using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace beauty_store.model
{
    public class NguoiDung
    {
        private int nguoiDungId;
        private string hoTen;
        private char? gioiTinh;       
        private DateTime ngSinh;  
        private string diaChi;      
        private string sdt;        
        private string tk;         
        private byte[] mk;

        public NguoiDung()
        {
            this.nguoiDungId = 0;
            this.hoTen = string.Empty;
            this.gioiTinh = null;
            this.ngSinh = DateTime.Now;
            this.diaChi = null;
            this.sdt = null;
            this.tk = string.Empty;
            this.mk = Array.Empty<byte>();
        }

        public NguoiDung(string hoTen, string tk, byte[] mk)
        {
            this.nguoiDungId = 0;
            this.hoTen = hoTen ?? throw new ArgumentNullException(nameof(hoTen));
            this.gioiTinh = null;
            this.ngSinh = DateTime.Now;
            this.diaChi = null;
            this.sdt = null;
            this.tk = tk ?? throw new ArgumentNullException(nameof(tk));
            this.mk = mk ?? throw new ArgumentNullException(nameof(mk));
        }

        public NguoiDung(int nguoiDungId, string hoTen, char? gioiTinh, DateTime ngSinh,
                         string diaChi, string sdt, string tk, byte[] mk)
        {
            this.nguoiDungId = nguoiDungId;
            this.hoTen = hoTen ?? throw new ArgumentNullException(nameof(hoTen));
            this.gioiTinh = gioiTinh;
            this.ngSinh = ngSinh;
            this.diaChi = diaChi;
            this.sdt = sdt;
            this.tk = tk ?? throw new ArgumentNullException(nameof(tk));
            this.mk = mk ?? throw new ArgumentNullException(nameof(mk));
        }
        public NguoiDung( string hoTen, char? gioiTinh, DateTime ngSinh,
                         string diaChi, string sdt, string tk, byte[] mk)
        {
            this.nguoiDungId = 0;
            this.hoTen = hoTen ?? throw new ArgumentNullException(nameof(hoTen));
            this.gioiTinh = gioiTinh;
            this.ngSinh = ngSinh;
            this.diaChi = diaChi;
            this.sdt = sdt;
            this.tk = tk ?? throw new ArgumentNullException(nameof(tk));
            this.mk = mk ?? throw new ArgumentNullException(nameof(mk));
        }
        public NguoiDung(NhanVienJoin nhanVienJoin)
        {
            this.nguoiDungId = nhanVienJoin.NhanVienID;
            this.hoTen = nhanVienJoin.HoTen;
            this.gioiTinh = nhanVienJoin.GioiTinh;
            this.ngSinh = nhanVienJoin.NgSinh;
            this.diaChi = nhanVienJoin.DiaChi;
            this.sdt = nhanVienJoin.SDT;
            this.tk = nhanVienJoin.Username;
        }

        public static byte[] HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException(nameof(password));

            using (var sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }


        // Properties
        public int NguoiDungID
        {
            get => nguoiDungId;
            set => nguoiDungId = value;
        }

        public string HoTen
        {
            get => hoTen;
            set => hoTen = value ?? throw new ArgumentNullException(nameof(HoTen));
        }

        public char? GioiTinh
        {
            get => gioiTinh;
            set
            {
                if (value != null)
                {
                    char v = value.Value;
                    if (v != 'M' && v != 'F')
                        throw new ArgumentException("GioiTinh chỉ nhận 'M' hoặc 'F' hoặc null.");
                }
                gioiTinh = value;
            }
        }

        // NgSinh nullable
        public DateTime NgSinh
        {
            get => ngSinh;
            set => ngSinh = value;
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

        public string TK
        {
            get => tk;
            set => tk = value ?? throw new ArgumentNullException(nameof(TK));
        }

        // MK là byte[] (varbinary)
        public byte[] MK
        {
            get => mk;
            set => mk = value ?? throw new ArgumentNullException(nameof(MK));
        }

        // Tiện ích: hiển thị thông tin tóm tắt
        public override string ToString()
        {
            return $"NguoiDungID={NguoiDungID}, HoTen={HoTen}, TK={TK}";
        }
    }
}
