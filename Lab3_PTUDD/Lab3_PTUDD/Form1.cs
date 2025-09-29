using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3_PTUDD
{
    public partial class frmSinhVien : Form
    {
        ThongTinSinhVien ttsv = new ThongTinSinhVien();

        public frmSinhVien()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ttsv = new ThongTinSinhVien();
            // Tự động load từ TXT khi khởi động
            try
            {
                ttsv.DocFileTXT("DanhSachSV.txt");
                LoadListView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int count = this.lvSinhVien.SelectedItems.Count;
            if (count > 0)
            {
                ListViewItem lvitem = this.lvSinhVien.SelectedItems[0];
                SinhVien sv = GetSinhVienLV(lvitem);
                ThietLapThongTin(sv);
            }
        }

        private void LoadListView()
        {
            this.lvSinhVien.Items.Clear();

            foreach (SinhVien sv in ttsv.ttSinhVien)
            {
                Them(sv);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            SinhVien sv = GetSinhVien();
            if (sv == null) return;

            // Kiểm tra trùng MSSV
            if (ttsv.KiemTraTrungMSSV(sv.MSSV))
            {
                MessageBox.Show("MSSV đã tồn tại!", "Lỗi",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ttsv.Them(sv);
            LoadListView();
            ClearForm();
        }

        private void Them(SinhVien sv)
        {
            ListViewItem lvitem = new ListViewItem(sv.MSSV);
            lvitem.SubItems.Add(sv.HoVaTenLot);
            lvitem.SubItems.Add(sv.Ten);
            lvitem.SubItems.Add(sv.NgaySinh.ToShortDateString());
            lvitem.SubItems.Add(sv.Lop);
            lvitem.SubItems.Add(sv.SoCMND.ToString());
            lvitem.SubItems.Add(sv.SoDT.ToString());
            lvitem.SubItems.Add(sv.DiaChi);
            string gt = "Nữ";
            if (sv.GioiTinh)
                gt = "Nam";
            lvitem.SubItems.Add(gt);
            string cn = string.Join(",", sv.MonDanhKy);
            lvitem.SubItems.Add(cn);
            this.lvSinhVien.Items.Add(lvitem);
        }

        private SinhVien GetSinhVien()
        {
            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtMSSV.Text))
            {
                MessageBox.Show("Vui lòng nhập MSSV!", "Lỗi",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            SinhVien sv = new SinhVien();
            bool gt = rdNam.Checked;
            List<string> cn = new List<string>();
            sv.MSSV = this.txtMSSV.Text;
            sv.HoVaTenLot = this.txtHoTenLot.Text;
            sv.Ten = this.txtTen.Text;
            sv.NgaySinh = this.dtpNgaySinh.Value;
            sv.Lop = this.cbLop.Text;

            int cmnd;
            if (!int.TryParse(this.txtSoCMND.Text, out cmnd))
                cmnd = 0;
            sv.SoCMND = cmnd;

            int dt;
            if (!int.TryParse(this.txtSoDT.Text, out dt))
                dt = 0;
            sv.SoDT = dt;

            sv.DiaChi = this.txtDiaChi.Text;
            sv.GioiTinh = gt;
            for (int i = 0; i < clbMonDangKy.Items.Count; i++)
            {
                if (clbMonDangKy.GetItemChecked(i))
                    cn.Add(clbMonDangKy.Items[i].ToString());
            }
            sv.MonDanhKy = cn;
            return sv;
        }

        private SinhVien GetSinhVienLV(ListViewItem lvitem)
        {
            SinhVien sv = new SinhVien();
            sv.MSSV = lvitem.SubItems[0].Text;
            sv.HoVaTenLot = lvitem.SubItems[1].Text;
            sv.Ten = lvitem.SubItems[2].Text;
            sv.NgaySinh = DateTime.Parse(lvitem.SubItems[3].Text);
            sv.Lop = lvitem.SubItems[4].Text;

            int socmnd, sodt;
            int.TryParse(lvitem.SubItems[5].Text, out socmnd);
            int.TryParse(lvitem.SubItems[6].Text, out sodt);
            sv.SoCMND = socmnd;
            sv.SoDT = sodt;

            sv.DiaChi = lvitem.SubItems[7].Text;
            sv.GioiTinh = (lvitem.SubItems[8].Text == "Nam");

            List<string> cn = new List<string>();
            string[] s = lvitem.SubItems[9].Text.Split(',');
            foreach (string inMon in s)
            {
                if (!string.IsNullOrWhiteSpace(inMon))
                    cn.Add(inMon.Trim());
            }
            sv.MonDanhKy = cn;
            return sv;
        }

        private void ThietLapThongTin(SinhVien sv)
        {
            this.txtMSSV.Text = sv.MSSV;
            this.txtHoTenLot.Text = sv.HoVaTenLot;
            this.txtTen.Text = sv.Ten;
            this.dtpNgaySinh.Value = sv.NgaySinh;
            this.cbLop.Text = sv.Lop;
            this.txtSoCMND.Text = sv.SoCMND.ToString();
            this.txtSoDT.Text = sv.SoDT.ToString();
            this.txtDiaChi.Text = sv.DiaChi;
            if (sv.GioiTinh)
                this.rdNam.Checked = true;
            else
                this.rdNu.Checked = true;
            for (int i = 0; i < this.clbMonDangKy.Items.Count; i++)
                this.clbMonDangKy.SetItemChecked(i, false);

            foreach (string s in sv.MonDanhKy)
            {
                for (int i = 0; i < this.clbMonDangKy.Items.Count; i++)
                    if (s.CompareTo(this.clbMonDangKy.Items[i]) == 0)
                        this.clbMonDangKy.SetItemChecked(i, true);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?",
                "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Lưu dữ liệu trước khi thoát
                try
                {
                    ttsv.GhiFileTXT("DanhSachSV.txt");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                Application.Exit();
            }
        }

        private int SoSanhTheoMa(object sv1, object sv2)
        {
            SinhVien sv = sv2 as SinhVien;
            return sv.MSSV.CompareTo(sv1);
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMSSV.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên để sửa!", "Thông báo",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SinhVien sv = GetSinhVien();
            if (sv == null) return;

            bool kq = ttsv.Sua(sv, sv.MSSV, SoSanhTheoMa);
            if (kq)
            {
                this.LoadListView();
                MessageBox.Show("Cập nhật thành công!", "Thông báo",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tukhoa = txtTimKiem.Text.Trim().ToLower(); // Sửa: txtTimKiem thay vì btnTimKiem
            lvSinhVien.Items.Clear();

            var ketqua = ttsv.TimKiem(tukhoa);

            foreach (SinhVien sv in ketqua)
            {
                Them(sv);
            }

            if (ketqua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy kết quả nào!", "Thông báo",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ==================== CÁC PHƯƠNG THỨC MỚI CHO CHỦ ĐỀ 3 ====================

        // Nút Lưu (có thể dùng nút có sẵn hoặc thêm mới)
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiển thị hộp thoại chọn định dạng
                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "TXT files (*.txt)|*.txt|JSON files (*.json)|*.json|XML files (*.xml)|*.xml";
                    dialog.Title = "Chọn định dạng để lưu";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        string extension = Path.GetExtension(dialog.FileName).ToLower();
                        string filePath = dialog.FileName;

                        switch (extension)
                        {
                            case ".txt":
                                ttsv.GhiFileTXT(filePath);
                                break;
                            case ".json":
                                ttsv.GhiFileJSON(filePath);
                                break;
                            case ".xml":
                                ttsv.GhiFileXML(filePath);
                                break;
                        }

                        MessageBox.Show($"Đã lưu {ttsv.ttSinhVien.Count} sinh viên thành công!",
                                      "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu file: {ex.Message}", "Lỗi",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Mở (có thể dùng nút có sẵn hoặc thêm mới)
        private void btnMo_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Filter = "TXT files (*.txt)|*.txt|JSON files (*.json)|*.json|XML files (*.xml)|*.xml";
                    dialog.Title = "Chọn file để mở";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        string extension = Path.GetExtension(dialog.FileName).ToLower();
                        string filePath = dialog.FileName;

                        switch (extension)
                        {
                            case ".txt":
                                ttsv.DocFileTXT(filePath);
                                break;
                            case ".json":
                                ttsv.DocFileJSON(filePath);
                                break;
                            case ".xml":
                                ttsv.DocFileXML(filePath);
                                break;
                        }

                        LoadListView();
                        MessageBox.Show($"Đã tải {ttsv.ttSinhVien.Count} sinh viên từ file!",
                                      "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đọc file: {ex.Message}", "Lỗi",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Xóa (bổ sung)
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMSSV.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên để xóa!", "Thông báo",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {txtMSSV.Text}?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ttsv.Xoa(txtMSSV.Text);
                LoadListView();
                ClearForm();
                MessageBox.Show("Đã xóa sinh viên thành công!", "Thông báo",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Nút Làm mới form
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtMSSV.Clear();
            txtHoTenLot.Clear();
            txtTen.Clear();
            dtpNgaySinh.Value = DateTime.Now;
            if (cbLop.Items.Count > 0) cbLop.SelectedIndex = 0;
            txtSoCMND.Clear();
            txtSoDT.Clear();
            txtDiaChi.Clear();
            rdNam.Checked = true;
            txtTimKiem.Clear();

            for (int i = 0; i < clbMonDangKy.Items.Count; i++)
                clbMonDangKy.SetItemChecked(i, false);
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Giữ nguyên
        }
    }
}