using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_PTUDD
{
    public class SinhVien
    {
        public string MSSV { get; set; }
        public string HoVaTenLot { get; set; }
        public string Ten { get; set; }
        public DateTime NgaySinh { get; set; }
        public string Lop { get; set; }
        public string SoCMND { get; set; }  
        public string SoDT { get; set; }    
        public string DiaChi { get; set; }
        public bool GioiTinh { get; set; }
        public List<string> MonDanhKy { get; set; }

        // Constructor mặc định
        public SinhVien()
        {
            MonDanhKy = new List<string>();
            NgaySinh = DateTime.Now; // Khởi tạo ngày mặc định
        }

        // Constructor đầy đủ tham số
        public SinhVien(string mssv, string hotenlot, string ten, DateTime ngaysinh,
                       string lop, string socmnd, string sodt, string diachi,
                       bool gioitinh, List<string> mondk)
        {
            this.MSSV = mssv;
            this.HoVaTenLot = hotenlot;
            this.Ten = ten;
            this.NgaySinh = ngaysinh;
            this.Lop = lop;
            this.SoCMND = socmnd;
            this.SoDT = sodt;
            this.DiaChi = diachi;
            this.GioiTinh = gioitinh;
            this.MonDanhKy = mondk ?? new List<string>(); // Tránh null
        }

        // Property tính toán Họ và Tên đầy đủ
        public string HoTenDayDu
        {
            get { return $"{HoVaTenLot} {Ten}"; }
        }

        // Property tính toán Tuổi
        public int Tuoi
        {
            get
            {
                int age = DateTime.Now.Year - NgaySinh.Year;
                if (DateTime.Now < NgaySinh.AddYears(age)) age--;
                return age;
            }
        }

        // Phương thức ToString để hiển thị thông tin
        public override string ToString()
        {
            return $"{MSSV} - {HoTenDayDu} - {Lop}";
        }

        // Phương thức thêm môn học
        public void ThemMonHoc(string monHoc)
        {
            if (!string.IsNullOrWhiteSpace(monHoc) && !MonDanhKy.Contains(monHoc))
            {
                MonDanhKy.Add(monHoc);
            }
        }

        // Phương thức xóa môn học
        public void XoaMonHoc(string monHoc)
        {
            MonDanhKy.Remove(monHoc);
        }
    }
}