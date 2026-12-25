using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace DoAn
{
    public partial class FormMain : Form
    {
        QuanLyKho kho = new QuanLyKho();
        string thuMuc = "DuLieu";                                // thư mục chứa file .dat
        List<ChiTietPhieu> dongNhap = new List<ChiTietPhieu>();  // các dòng đang soạn của phiếu nhập
        List<ChiTietPhieu> dongXuat = new List<ChiTietPhieu>();  // các dòng đang soạn của phiếu xuất
        public FormMain()
        {
            InitializeComponent();
            this.Load += FormMain_Load;
            this.FormClosing += FormMain_FormClosing;
            this.dgvDanhMuc.CellClick += dgvDanhMuc_CellClick;
            this.dgvNCC.CellClick += dgvNCC_CellClick;
            this.dgvSanPham.CellClick += dgvSanPham_CellClick;

            this.btnThemDM.Click += btnThemDM_Click;
            this.btnSuaDM.Click += btnSuaDM_Click;
            this.btnXoaDM.Click += btnXoaDM_Click;

            this.btnThemNCC.Click += btnThemNCC_Click;
            this.btnSuaNCC.Click += btnSuaNCC_Click;
            this.btnXoaNCC.Click += btnXoaNCC_Click;


            this.btnThemSP.Click += btnThemSP_Click;
            this.btnSuaSP.Click += btnSuaSP_Click;
            this.btnXoaSP.Click += btnXoaSP_Click;
            this.dgvSanPham.CellFormatting += dgvSanPham_CellFormatting;

            this.btnTim.Click += btnTim_Click;
            this.btnLocDanhMuc.Click += btnLocDanhMuc_Click;
            this.btnLocGia.Click += btnLocGia_Click;
            this.btnLocSapHet.Click += btnLocSapHet_Click;
            this.btnHienTatCa.Click += btnHienTatCa_Click;


            this.cboHangN.SelectedIndexChanged += cboHangN_SelectedIndexChanged;
            this.btnThemDongN.Click += btnThemDongN_Click;
            this.btnXoaDongN.Click += btnXoaDongN_Click;
            this.btnLuuPhieuN.Click += btnLuuPhieuN_Click;


            this.cboHangX.SelectedIndexChanged += cboHangX_SelectedIndexChanged;
            this.btnThemDongX.Click += btnThemDongX_Click;
            this.btnXoaDongX.Click += btnXoaDongX_Click;
            this.btnLuuPhieuX.Click += btnLuuPhieuX_Click;


            this.btnLocLS.Click += btnLocLS_Click;
            this.dgvPhieu.CellClick += dgvPhieu_CellClick;



            this.tabControl1.SelectedIndexChanged += (s, e) =>
            {
                if (tabControl1.SelectedTab == tabPage6)
                    CapNhatThongKe();
            };
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            kho.DocFile(thuMuc);
            kho.NapDuLieuMau();     // chỉ nạp khi kho còn trống
            LamMoi();
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            kho.LuuFile(thuMuc);
        }
        // ComboBox hiện dạng "MÃ - TÊN", ví dụ "DM01 - Đồ uống".
        // Hàm này lấy phần mã ở đầu.
        private string LayMa(string text)
        {
            int vitri = text.IndexOf(" - ");
            if (vitri < 0) return text;
            return text.Substring(0, vitri);
        }

        // Chọn trong ComboBox mục có mã cho trước
        private void ChonTheoMa(ComboBox cbo, string ma)
        {
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                if (LayMa(cbo.Items[i].ToString()) == ma)
                {
                    cbo.SelectedIndex = i;
                }
            }
        }

        private void NapComboBox()
        {
            cboDanhMuc.Items.Clear();
            cboLocDanhMuc.Items.Clear();
            foreach (DanhMuc dm in kho.DanhSachDM)
            {
                cboDanhMuc.Items.Add(dm.MaDM + " - " + dm.TenDM);
                cboLocDanhMuc.Items.Add(dm.MaDM + " - " + dm.TenDM);
            }

            cboNCC.Items.Clear();
            foreach (NhaCungCap ncc in kho.DanhSachNCC)
            {
                cboNCC.Items.Add(ncc.MaNCC + " - " + ncc.TenNCC);
            }

            cboHangN.DataSource = null;
            cboHangN.Items.Clear();
            foreach (SanPham sp in kho.DanhSachSP)
            {
                cboHangN.Items.Add(sp.MaSP + " - " + sp.TenSP);
            }
            if (cboHangN.Items.Count > 0)
                cboHangN.SelectedIndex = 0;
            cboHangX.DataSource = null;
            cboHangX.Items.Clear();
            foreach (SanPham sp in kho.DanhSachSP)
            {             
                cboHangX.Items.Add(sp.MaSP + " - " + sp.TenSP);
            }
            cboLoaiPhieu.Items.Clear();
            cboLoaiPhieu.Items.Add("Tất cả");
            cboLoaiPhieu.Items.Add("Nhập");
            cboLoaiPhieu.Items.Add("Xuất");
            cboLoaiPhieu.SelectedIndex = 0;

        }

        private void HienThiSP(List<SanPham> ds)
        {
            dgvSanPham.AutoGenerateColumns = false;
            string[] props = { "MaSP", "TenSP", "DonViTinh", "MaDM", "DonGia", "SoLuong", "GiaTri" };

            for (int i = 0; i < props.Length && i < dgvSanPham.Columns.Count; i++)
            {
                dgvSanPham.Columns[i].DataPropertyName = props[i];
            }

            dgvSanPham.DataSource = null;
            dgvSanPham.DataSource = ds.ToList();
        }

        

        private void HienThiDongNhap()
        {
            dgvDongN.AutoGenerateColumns = false;
            string[] props = { "MaSP", "TenSP", "DonViTinh", "SoLuong", "DonGia", "ThanhTien" };

            for (int i = 0; i < props.Length && i < dgvDongN.Columns.Count; i++)
            {
                dgvDongN.Columns[i].DataPropertyName = props[i];
            }

            dgvDongN.DataSource = null;
            dgvDongN.DataSource = dongNhap.ToList();

            decimal tong = 0;
            foreach (ChiTietPhieu ct in dongNhap)
            {
                tong += ct.ThanhTien;
            }
            lblTongTienN.Text = "Tổng tiền: " + tong.ToString("N0");
            
        }

        private void HienThiDongXuat()
        {
            dgvDongX.AllowUserToAddRows = false;
            dgvDongX.AutoGenerateColumns = false;

            string[] props = { "MaSP", "TenSP", "DonViTinh", "SoLuong", "DonGia", "ThanhTien" };
            for (int i = 0; i < props.Length && i < dgvDongX.Columns.Count; i++)
            {
                dgvDongX.Columns[i].DataPropertyName = props[i];
            }

            dgvDongX.DataSource = null;
            dgvDongX.DataSource = dongXuat.ToList();

            decimal tong = 0;
            foreach (ChiTietPhieu ct in dongXuat)
            {
                tong += ct.ThanhTien;
            }
            lblTongTienX.Text = "Tổng tiền: " + tong.ToString("N0");
        }
        private void HienThiPhieu(List<PhieuKho> ds)
        {
            dgvPhieu.AllowUserToAddRows = false;
            dgvPhieu.AutoGenerateColumns = false;

            string[] props = { "MaPhieu", "Loai", "NgayLap", "NguoiLap", "LyDo", "TongSoLuong", "TongTien" };
            for (int i = 0; i < props.Length && i < dgvPhieu.Columns.Count; i++)
            {
                dgvPhieu.Columns[i].DataPropertyName = props[i];
            }

            dgvPhieu.DataSource = null;
            dgvPhieu.DataSource = ds.ToList();
        }

        private void CapNhatThongKe()
        {
            lblLoaiHang.Text = "Số loại hàng: " + kho.TongLoaiHang();
            lblTonKho.Text = "Tổng tồn kho: " + kho.TongTonKho();
            lblGiaTri.Text = "Tổng giá trị: " + kho.TongGiaTri().ToString("N0") + " đ";
            lblPhieuNhap.Text = "Số phiếu nhập: " + kho.TongPhieuNhap();
            lblPhieuXuat.Text = "Số phiếu xuất: " + kho.TongPhieuXuat();

            int hetHang = kho.TongHetHang();
            int sapHet = kho.TongSapHet();

            lblHetHang.Text = "Hết hàng: " + hetHang;
            lblCanNhapThem.Text = "Cần nhập thêm : " + sapHet;
            lblCanhBaoKho.Text = kho.DanhSachCanhBaoTonKho();

            lblHetHang.ForeColor = hetHang > 0 ? Color.Crimson : Color.Yellow;
            lblCanNhapThem.ForeColor = sapHet > 0 ? Color.DarkOrange : Color.Yellow;
        }

        private void LamMoi()
        {
            dgvDanhMuc.AllowUserToAddRows = false;
            dgvDanhMuc.AutoGenerateColumns = false;
            dgvDanhMuc.DataSource = null;
            dgvDanhMuc.DataSource = kho.DanhSachDM.ToList();
            dgvDanhMuc.Refresh();

            dgvNCC.AllowUserToAddRows = false;
            dgvNCC.AutoGenerateColumns = false;
            dataGridViewTextBoxColumn1.DataPropertyName = "MaNCC";
            dataGridViewTextBoxColumn2.DataPropertyName = "TenNCC";
            dataGridViewTextBoxColumn3.DataPropertyName = "DiaChi";
            Column4.DataPropertyName = "SDT";
            Column4.Visible = true;

            dgvNCC.DataSource = null;
            dgvNCC.DataSource = kho.DanhSachNCC.ToList();
            dgvNCC.Refresh();

            HienThiSP(kho.DanhSachSP);
            HienThiPhieu(kho.DanhSachPhieu);
            NapComboBox();
            HienThiDongNhap();
            HienThiDongXuat();
            CapNhatThongKe();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            HienThiSP(kho.TimKiem(txtTimKiem.Text.Trim()));
        }

        private void btnLocDanhMuc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboLocDanhMuc.Text)) return;
            HienThiSP(kho.LocTheoDanhMuc(LayMa(cboLocDanhMuc.Text)));
        }

        private void btnLocGia_Click(object sender, EventArgs e)
        {
            decimal giaTu = 0;
            decimal giaDen = decimal.MaxValue;

            if (!string.IsNullOrWhiteSpace(txtGiaTu.Text) && !decimal.TryParse(txtGiaTu.Text.Trim(), out giaTu))
            {
                MessageBox.Show("Giá từ không hợp lệ.");
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtGiaDen.Text) && !decimal.TryParse(txtGiaDen.Text.Trim(), out giaDen))
            {
                MessageBox.Show("Giá đến không hợp lệ.");
                return;
            }
            if (giaTu > giaDen)
            {
                MessageBox.Show("Giá từ không được lớn hơn giá đến.");
                return;
            }

            HienThiSP(kho.LocTheoGia(giaTu, giaDen));
        }

        private void btnLocSapHet_Click(object sender, EventArgs e)
        {
            HienThiSP(kho.LocSapHet());
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            txtGiaTu.Clear();
            txtGiaDen.Clear();
            HienThiSP(kho.DanhSachSP);
        }
        private void btnThemDM_Click(object sender, EventArgs e)
        {
            string maDM = txtMaDM.Text.Trim();
            string tenDM = txtTenDM.Text.Trim();
            string moTa = txtMoTaDM.Text.Trim();

            if (string.IsNullOrWhiteSpace(maDM) || string.IsNullOrWhiteSpace(tenDM))
            {
                MessageBox.Show("Mã và tên danh mục không được để trống");
                return;
            }

            DanhMuc dm = new DanhMuc(maDM, tenDM, moTa);
            string loi = kho.ThemDM(dm);
            if (!string.IsNullOrEmpty(loi))
            {
                MessageBox.Show(loi);
                return;
            }

            LamMoi();
        }

        private void btnSuaDM_Click(object sender, EventArgs e)
        {
            string loi = kho.SuaDM(txtMaDM.Text, txtTenDM.Text, txtMoTaDM.Text);
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }
            LamMoi();
        }

        private void btnXoaDM_Click(object sender, EventArgs e)
        {
            string loi = kho.XoaDM(txtMaDM.Text);
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }
            LamMoi();
        }

        // Bấm vào 1 dòng của bảng thì đưa dữ liệu lên các ô nhập
        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvDanhMuc.Rows[e.RowIndex];
            txtMaDM.Text = row.Cells[0].Value?.ToString() ?? "";
            txtTenDM.Text = row.Cells[1].Value?.ToString() ?? "";
            txtMoTaDM.Text = row.Cells[2].Value?.ToString() ?? "";
        }


        private void btnThemNCC_Click(object sender, EventArgs e)
        {
            NhaCungCap ncc = new NhaCungCap(txtMaNCC.Text, txtTenNCC.Text, txtDiaChi.Text, txtSDT.Text);
            string loi = kho.ThemNCC(ncc);
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }
            LamMoi();
        }

        private void btnSuaNCC_Click(object sender, EventArgs e)
        {
            string loi = kho.SuaNCC(txtMaNCC.Text, txtTenNCC.Text, txtDiaChi.Text, txtSDT.Text);
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }
            LamMoi();
        }

        private void btnXoaNCC_Click(object sender, EventArgs e)
        {
            string loi = kho.XoaNCC(txtMaNCC.Text);
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }
            LamMoi();
        }

        private void dgvNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvNCC.Rows[e.RowIndex];
            txtMaNCC.Text = row.Cells[0].Value?.ToString() ?? "";
            txtTenNCC.Text = row.Cells[1].Value?.ToString() ?? "";
            txtDiaChi.Text = row.Cells[2].Value?.ToString() ?? "";
            txtSDT.Text = row.Cells[3].Value?.ToString() ?? "";
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            string maSP = txtMaSP.Text.Trim();
            string tenSP = txtTenSP.Text.Trim();
            string dvt = txtDonViTinh.Text.Trim();
            string maDM = LayMa(cboDanhMuc.Text);

            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal gia) ||
                !int.TryParse(txtSoLuong.Text.Trim(), out int soLuong))
            {
                MessageBox.Show("Đơn giá và số lượng phải là số.");
                return;
            }

            SanPham sp = new SanPham(maSP, tenSP, dvt, maDM, gia, soLuong);
            string loi = kho.Them(sp);
            if (!string.IsNullOrEmpty(loi))
            {
                MessageBox.Show(loi);
                return;
            }

            LamMoi();
        }

        private void btnSuaSP_Click(object sender, EventArgs e)
        {
            decimal gia;
            if (decimal.TryParse(txtDonGia.Text, out gia) == false)
            {
                MessageBox.Show("Đơn giá phải là số.");
                return;
            }
            string loi = kho.Sua(txtMaSP.Text, txtTenSP.Text, txtDonViTinh.Text,
                                 LayMa(cboDanhMuc.Text), gia);
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }
            LamMoi();
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            string loi = kho.Xoa(txtMaSP.Text);
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }
            LamMoi();
        }
        private void dgvSanPham_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 3 || e.Value == null) return;

            string maDM = e.Value.ToString();
            DanhMuc dm = kho.DanhSachDM.FirstOrDefault(x => x.MaDM == maDM);
            if (dm != null)
            {
                e.Value = dm.TenDM;
                e.FormattingApplied = true;
            }
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];
            txtMaSP.Text = row.Cells[0].Value?.ToString() ?? "";
            txtTenSP.Text = row.Cells[1].Value?.ToString() ?? "";
            txtDonViTinh.Text = row.Cells[2].Value?.ToString() ?? "";
            ChonTheoMa(cboDanhMuc, row.Cells[3].Value?.ToString() ?? "");
            txtDonGia.Text = row.Cells[4].Value?.ToString() ?? "";
            txtSoLuong.Text = row.Cells[5].Value?.ToString() ?? "";
        }

        private void cboHangN_SelectedIndexChanged(object sender, EventArgs e)
        {
            SanPham sp = kho.TimSP(LayMa(cboHangN.Text));
            if (sp != null) txtDonGiaN.Text = sp.DonGia.ToString();
        }

        private void btnThemDongN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboHangN.Text))
            {
                MessageBox.Show("Vui lòng chọn mặt hàng.");
                return;
            }

            if (!decimal.TryParse(txtDonGiaN.Text.Trim(), out decimal gia) ||
                !int.TryParse(txtSoLuongN.Text.Trim(), out int soLuong))
            {
                MessageBox.Show("Đơn giá và số lượng phải là số.");
                return;
            }

            ChiTietPhieu ct = kho.TaoChiTiet(LayMa(cboHangN.Text), soLuong, gia);
            if (ct == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm.");
                return;
            }

            dongNhap.Add(ct);
            txtSoLuongN.Clear();
            HienThiDongNhap();
        }
        private void btnXoaDongN_Click(object sender, EventArgs e)
        {
            if (dgvDongN.CurrentRow == null || dgvDongN.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.");
                return;
            }

            int idx = dgvDongN.CurrentRow.Index;
            if (idx >= 0 && idx < dongNhap.Count)
            {
                dongNhap.RemoveAt(idx);
                HienThiDongNhap();
            }
        }


        private void btnLuuPhieuN_Click(object sender, EventArgs e)
        {
            PhieuNhap pn = new PhieuNhap();
            pn.NguoiLap = txtNguoiLapN.Text;
            pn.MaNCC = LayMa(cboNCC.Text);
            pn.NguoiGiao = txtNguoiGiao.Text;
            pn.SoHoaDon = txtSoHoaDon.Text;
            pn.LyDo = txtLyDoN.Text;
            pn.DanhSachChiTiet = dongNhap;
            
            string loi = kho.LapPhieuNhap(pn);
            if(loi!="")
            {
                MessageBox.Show(loi);
                return;
            }
            MessageBox.Show("Đã lưu phiếu " + pn.MaPhieu);
            dongNhap = new List<ChiTietPhieu>();   // làm trống để soạn phiếu mới
            HienThiDongNhap();
            LamMoi();
        }


        private void cboHangX_SelectedIndexChanged(object sender, EventArgs e)
        {
            SanPham sp = kho.TimSP(LayMa(cboHangX.Text));
            if (sp != null) txtDonGiaX.Text = sp.DonGia.ToString();
        }

        
        private void btnThemDongX_Click(object sender, EventArgs e)
        {
            int soLuong;
            decimal donGia;
            if(int.TryParse(txtSoLuongX.Text.Trim(), out soLuong) == false || decimal.TryParse(txtDonGiaX.Text.Trim(), out donGia) == false)
            {
                MessageBox.Show("Số lượng và đơn giá phải là số.");
                return;
            }   
            ChiTietPhieu ct= kho.TaoChiTiet(LayMa(cboHangX.Text), soLuong, donGia);
            if(ct == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm.");
                return;
            }
            dongXuat.Add(ct);
            HienThiDongXuat();
        }
        private void btnXoaDongX_Click(object sender, EventArgs e)
        {
            if (dgvDongX.CurrentRow == null || dgvDongX.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.");
                return;
            }

            int idx = dgvDongX.CurrentRow.Index;
            if (idx >= 0 && idx < dongXuat.Count)
            {
                dongXuat.RemoveAt(idx);
                HienThiDongXuat();
            }
        }

        private void btnLuuPhieuX_Click(object sender, EventArgs e)
        {
            PhieuXuat px = new PhieuXuat();
            px.NguoiLap = txtNguoiLapX.Text;
            px.NguoiNhan = txtNguoiNhan.Text;
            px.BoPhan = txtBoPhan.Text;
            px.LyDo = txtLyDoX.Text;
            px.DanhSachChiTiet = dongXuat;

            string loi = kho.LapPhieuXuat(px);
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }

            MessageBox.Show("Đã lưu phiếu " + px.MaPhieu);
            dongXuat = new List<ChiTietPhieu>();
            HienThiDongXuat();
            LamMoi();
        }

        private void btnLocLS_Click(object sender, EventArgs e)
        {
            string loaiPhieu = cboLoaiPhieu.Text.Trim();
            if (string.IsNullOrEmpty(loaiPhieu) || loaiPhieu == "Tất cả")
                loaiPhieu = "";
            else if (loaiPhieu.Contains("nhập") || loaiPhieu.Contains("Nhập"))
                loaiPhieu = "Nhập";
            else if (loaiPhieu.Contains("xuất") || loaiPhieu.Contains("Xuất"))
                loaiPhieu = "Xuất";

            string maSP = txtMaHangLS.Text.Trim();

            var kq = kho.LocLichSu(loaiPhieu, maSP, dtpTuNgay.Value, dtpDenNgay.Value);
            HienThiPhieu(kq);
        }

        private void dgvPhieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPhieu.Rows[e.RowIndex];
            PhieuKho p = row.DataBoundItem as PhieuKho;

            if (p == null)
            {
                string maPhieu = row.Cells[0].Value?.ToString();
                if (string.IsNullOrWhiteSpace(maPhieu)) return;
                p = kho.TimPhieu(maPhieu);
            }

            if (p == null) return;

            dgvChiTietPhieu.AllowUserToAddRows = false;
            dgvChiTietPhieu.AutoGenerateColumns = false;

            string[] props = { "MaSP", "TenSP", "DonViTinh", "SoLuong", "DonGia", "ThanhTien" };
            for (int i = 0; i < props.Length && i < dgvChiTietPhieu.Columns.Count; i++)
            {
                dgvChiTietPhieu.Columns[i].DataPropertyName = props[i];
            }

            dgvChiTietPhieu.DataSource = null;
            dgvChiTietPhieu.DataSource = p.DanhSachChiTiet?.ToList() ?? new List<ChiTietPhieu>();
        }
    }
}
