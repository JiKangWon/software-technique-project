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
        private string email;
        private string tk;
        private byte[] mk;
        private bool isDeleted;

        // Default constructor
        public NguoiDung()
        {
            this.nguoiDungId = 0;
            this.hoTen = string.Empty;
            this.gioiTinh = null;
            this.ngSinh = DateTime.Now;
            this.diaChi = null;
            this.sdt = null;
            this.email = null;
            this.tk = string.Empty;
            this.mk = Array.Empty<byte>();
            this.isDeleted = false;
        }

        // Constructor tối giản (tên, username, mật khẩu)
        public NguoiDung(string hoTen, string tk, byte[] mk)
        {
            this.nguoiDungId = 0;
            this.hoTen = hoTen ?? throw new ArgumentNullException(nameof(hoTen));
            this.gioiTinh = null;
            this.ngSinh = DateTime.Now;
            this.diaChi = null;
            this.sdt = null;
            this.email = null;
            this.tk = tk ?? throw new ArgumentNullException(nameof(tk));
            this.mk = mk ?? throw new ArgumentNullException(nameof(mk));
            this.isDeleted = false;
        }

        // Full constructor có ID
        public NguoiDung(int nguoiDungId, string hoTen, char? gioiTinh, DateTime ngSinh,
                         string diaChi, string sdt, string email, string tk, byte[] mk, bool isDeleted = false)
        {
            this.nguoiDungId = nguoiDungId;
            this.hoTen = hoTen ?? throw new ArgumentNullException(nameof(hoTen));
            this.GioiTinh = gioiTinh; // dùng property để tận dụng validation
            this.ngSinh = ngSinh;
            this.diaChi = diaChi;
            this.sdt = sdt;
            this.email = email;
            this.tk = tk ?? throw new ArgumentNullException(nameof(tk));
            this.mk = mk ?? throw new ArgumentNullException(nameof(mk));
            this.isDeleted = isDeleted;
        }

        // Full constructor không ID (dùng khi tạo mới)
        public NguoiDung(string hoTen, char? gioiTinh, DateTime ngSinh,
                         string diaChi, string sdt, string email, string tk, byte[] mk)
            : this(0, hoTen, gioiTinh, ngSinh, diaChi, sdt, email, tk, mk, false)
        {
        }

        // Hash mật khẩu bằng SHA256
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

        public string Email
        {
            get => email;
            set => email = value;
        }

        public string TK
        {
            get => tk;
            set => tk = value ?? throw new ArgumentNullException(nameof(TK));
        }

        public byte[] MK
        {
            get => mk;
            set => mk = value ?? throw new ArgumentNullException(nameof(MK));
        }

        public bool IsDeleted
        {
            get => isDeleted;
            set => isDeleted = value;
        }

        // Tiện ích: hiển thị thông tin tóm tắt
        public override string ToString()
        {
            return $"NguoiDungID={NguoiDungID}, HoTen={HoTen}, TK={TK}, Email={Email}, IsDeleted={IsDeleted}";
        }
    }
}