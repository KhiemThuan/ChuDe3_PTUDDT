using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Lab3_PTUDD
{
    public delegate int SoSanh(object sv1, object sv2);

    public class ThongTinSinhVien
    {
        public List<SinhVien> ttSinhVien { get; set; }

        public ThongTinSinhVien()
        {
            ttSinhVien = new List<SinhVien>();
        }

        public SinhVien this[int index]
        {
            get { return this.ttSinhVien[index]; }
            set { this.ttSinhVien[index] = value; }
        }

        public void Them(SinhVien sv)
        {
            this.ttSinhVien.Add(sv);
        }

        public void Xoa(string mssv)
        {
            var sv = ttSinhVien.FirstOrDefault(s => s.MSSV == mssv);
            if (sv != null)
                ttSinhVien.Remove(sv);
        }

        public SinhVien TimSV(object obj, SoSanh ss)
        {
            SinhVien svresult = null;
            foreach (SinhVien sv in ttSinhVien)
                if (ss(obj, sv) == 0)
                {
                    svresult = sv;
                    break;
                }
            return svresult;
        }

        // ==================== ĐỌC FILE ====================
        public void DocFileTXT(string filename)
        {
            ttSinhVien.Clear();
            if (!File.Exists(filename)) return;

            using (StreamReader sr = new StreamReader(new FileStream(filename, FileMode.Open)))
            {
                string t;
                // Bỏ qua dòng tiêu đề nếu có
                string firstLine = sr.ReadLine();
                bool hasHeader = firstLine?.StartsWith("MSSV") == true;

                if (!hasHeader)
                    sr.BaseStream.Position = 0; // Quay lại đầu file nếu không có header

                while ((t = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(t)) continue;

                    string[] s = t.Split('\t');
                    if (s.Length >= 9) // SỬA: Cần 9 phần tử
                    {
                        SinhVien sv = new SinhVien();
                        sv.MSSV = s[0];
                        sv.HoVaTenLot = s[1];
                        sv.Ten = s[2];
                        sv.NgaySinh = DateTime.Parse(s[3]);
                        sv.Lop = s[4];
                        sv.SoCMND = int.Parse(s[5]);
                        sv.SoDT = int.Parse(s[6]);
                        sv.DiaChi = s[7];
                        sv.GioiTinh = (s[8] == "1" || s[8].ToLower() == "true");

                        // SỬA: Môn đăng ký ở vị trí thứ 9 (index 8)
                        if (s.Length > 9)
                        {
                            string[] cn = s[9].Split(',');
                            foreach (string cn2 in cn)
                                if (!string.IsNullOrWhiteSpace(cn2))
                                    sv.MonDanhKy.Add(cn2.Trim());
                        }
                        this.Them(sv);
                    }
                }
            }
        }

        public void DocFileJSON(string filename)
        {
            ttSinhVien.Clear();
            if (!File.Exists(filename)) return;

            string json = File.ReadAllText(filename);
            JObject jsonObject = JObject.Parse(json);
            ttSinhVien = jsonObject["sinhvien"].ToObject<List<SinhVien>>() ?? new List<SinhVien>();
        }

        public void DocFileXML(string filename)
        {
            ttSinhVien.Clear();
            if (!File.Exists(filename)) return;

            XDocument doc = XDocument.Load(filename);
            ttSinhVien = (from student in doc.Descendants("SinhVien")
                          select new SinhVien
                          {
                              MSSV = student.Element("MSSV")?.Value ?? "",
                              HoVaTenLot = student.Element("HoVaTenLot")?.Value ?? "",
                              Ten = student.Element("Ten")?.Value ?? "",
                              NgaySinh = DateTime.Parse(student.Element("NgaySinh")?.Value ?? DateTime.Now.ToString()),
                              Lop = student.Element("Lop")?.Value ?? "",
                              SoCMND = int.Parse(student.Element("SoCMND")?.Value ?? "0"),
                              SoDT = int.Parse(student.Element("SoDT")?.Value ?? "0"),
                              DiaChi = student.Element("DiaChi")?.Value ?? "",
                              GioiTinh = bool.Parse(student.Element("GioiTinh")?.Value ?? "false"),
                              MonDanhKy = student.Element("MonDanhKy")?.Value.Split(',').ToList() ?? new List<string>()
                          }).ToList();
        }

        // ==================== GHI FILE ====================
        public void GhiFileTXT(string filename)
        {
            using (StreamWriter sw = new StreamWriter(filename, false, System.Text.Encoding.UTF8))
            {
                // Ghi tiêu đề
                sw.WriteLine("MSSV\tHoVaTenLot\tTen\tNgaySinh\tLop\tSoCMND\tSoDT\tDiaChi\tGioiTinh\tMonDanhKy");

                foreach (var sv in ttSinhVien)
                {
                    string monHoc = string.Join(",", sv.MonDanhKy);
                    string gioiTinh = sv.GioiTinh ? "1" : "0";
                    string line = $"{sv.MSSV}\t{sv.HoVaTenLot}\t{sv.Ten}\t{sv.NgaySinh:dd/MM/yyyy}\t{sv.Lop}\t{sv.SoCMND}\t{sv.SoDT}\t{sv.DiaChi}\t{gioiTinh}\t{monHoc}";
                    sw.WriteLine(line);
                }
            }
        }

        public void GhiFileJSON(string filename)
        {
            var jsonObject = new { sinhvien = ttSinhVien };
            string json = JsonConvert.SerializeObject(jsonObject, Formatting.Indented);
            File.WriteAllText(filename, json, System.Text.Encoding.UTF8);
        }

        public void GhiFileXML(string filename)
        {
            XDocument doc = new XDocument(
                new XElement("DanhSachSinhVien",
                    from sv in ttSinhVien
                    select new XElement("SinhVien",
                        new XElement("MSSV", sv.MSSV),
                        new XElement("HoVaTenLot", sv.HoVaTenLot),
                        new XElement("Ten", sv.Ten),
                        new XElement("NgaySinh", sv.NgaySinh.ToString("dd/MM/yyyy")),
                        new XElement("Lop", sv.Lop),
                        new XElement("SoCMND", sv.SoCMND),
                        new XElement("SoDT", sv.SoDT),
                        new XElement("DiaChi", sv.DiaChi),
                        new XElement("GioiTinh", sv.GioiTinh),
                        new XElement("MonDanhKy", string.Join(",", sv.MonDanhKy))
                    )
                )
            );
            doc.Save(filename);
        }

        // ==================== CÁC PHƯƠNG THỨC KHÁC ====================
        public void CapNhat(SinhVien sv)
        {
            for (int i = 0; i < ttSinhVien.Count; i++)
            {
                if (ttSinhVien[i].MSSV == sv.MSSV)
                {
                    ttSinhVien[i] = sv;
                    return;
                }
            }
        }

        public bool Sua(SinhVien svsua, object obj, SoSanh ss)
        {
            int i, count;
            bool kq = false;
            count = this.ttSinhVien.Count - 1;
            for (i = 0; i <= count; i++) 
                if (ss(obj, this[i]) == 0)
                {
                    this[i] = svsua;
                    kq = true;
                    break;
                }
            return kq;
        }

        // Phương thức tìm kiếm
        public List<SinhVien> TimKiem(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return ttSinhVien;

            keyword = keyword.ToLower();
            return ttSinhVien.Where(sv =>
                sv.MSSV.ToLower().Contains(keyword) ||
                sv.HoVaTenLot.ToLower().Contains(keyword) ||
                sv.Ten.ToLower().Contains(keyword) ||
                sv.Lop.ToLower().Contains(keyword) ||
                sv.DiaChi.ToLower().Contains(keyword)
            ).ToList();
        }

        // Kiểm tra trùng MSSV
        public bool KiemTraTrungMSSV(string mssv)
        {
            return ttSinhVien.Any(sv => sv.MSSV == mssv);
        }
    }
}