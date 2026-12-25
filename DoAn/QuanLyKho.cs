using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn
{
    public class QuanLyKho
    {
        public List<DanhMuc> DanhSachDM = new List<DanhMuc>();
        public List<NhaCungCap> DanhSachNCC = new List<NhaCungCap>();
        public List<SanPham> DanhSachSP = new List<SanPham>();
        public List<PhieuKho> DanhSachPhieu = new List<PhieuKho>();

        public int MucSapHet = 10;

        public DanhMuc TimDM(string maDM)
        {
            foreach (DanhMuc dm in DanhSachDM)
            {
                if (dm.MaDM == maDM)
                    return dm;
            }
            return null;
        }

        public string ThemDM(DanhMuc dm)
        {
            if (TimDM(dm.MaDM) != null)
                return "Danh mục đã tồn tại";
            DanhSachDM.Add(dm);
            return "";
        }

        public string SuaDM(string maDM, string tenDM, string moTa)
        {
            DanhMuc danhMuc = TimDM(maDM);
            if (danhMuc == null)
                return "ko tìm thấy danh mục";
            danhMuc.CapNhat(tenDM, moTa);
            return "";
        }

        public string XoaDM(string maDM)
        {
            DanhMuc danhMuc = TimDM(maDM);
            if (danhMuc == null)
                return "ko tìm thấy danh mục";
            foreach (SanPham sp in DanhSachSP)
            {
                if (sp.MaDM == maDM)
                    return "ko thể xóa danh mục vì có sản phẩm thuộc danh mục này";
            }
            DanhSachDM.Remove(danhMuc);
            return "";
        }

        public NhaCungCap TimNCC(string ma)
        {
            foreach (NhaCungCap ncc in DanhSachNCC)
            {
                if (ncc.MaNCC == ma) return ncc;
            }
            return null;
        }

        public string ThemNCC(NhaCungCap ncc)
        {
            if (DanhSachNCC.Any(x => x.MaNCC == ncc.MaNCC))
                return "Mã nhà cung cấp đã tồn tại!";

            if (DanhSachNCC.Any(x =>
                x.TenNCC.Trim().Equals(
                    ncc.TenNCC.Trim(),
                    StringComparison.OrdinalIgnoreCase)))
                return "Tên nhà cung cấp đã tồn tại!";

            DanhSachNCC.Add(ncc);
            return "";
        }

        public string SuaNCC(string ma, string ten, string diaChi, string sdt)
        {
            NhaCungCap ncc = TimNCC(ma);
            if (ncc == null) return "Không tìm thấy nhà cung cấp.";

            ncc.CapNhat(ten, diaChi, sdt);
            return "";
        }

        public string XoaNCC(string ma)
        {
            NhaCungCap ncc = TimNCC(ma);
            if (ncc == null) return "Không tìm thấy nhà cung cấp.";

            foreach (PhieuKho p in DanhSachPhieu)
            {
                if (p.Loai == "Nhập")
                {
                    PhieuNhap pn = (PhieuNhap)p;
                    if (pn.MaNCC == ma) return "Không xoá được: nhà cung cấp đã có phiếu nhập.";
                }
            }
            DanhSachNCC.Remove(ncc);
            return "";
        }
        public SanPham TimSP(string ma)
        {
            foreach (SanPham sp in DanhSachSP)
            {
                if (sp.MaSP == ma) return sp;
            }
            return null;
        }

        public string Them(SanPham sp)
        {
            string loi = sp.KiemTra();
            if (loi != "") return loi;
            if (TimSP(sp.MaSP) != null) return "Mã sản phẩm đã tồn tại.";
            if (TimDM(sp.MaDM) == null) return "Danh mục không có trong danh sách.";

            DanhSachSP.Add(sp);
            return "";
        }

        public string Sua(string ma, string ten, string dvt, string maDM, decimal gia)
        {
            SanPham sp = TimSP(ma);
            if (sp == null) return "Không tìm thấy sản phẩm.";
            if (TimDM(maDM) == null) return "Danh mục không có trong danh sách.";
            if (gia < 0) return "Đơn giá không được âm.";

            sp.CapNhat(ten, dvt, maDM, gia);
            return "";
        }

        public string Xoa(string ma)
        {
            SanPham sp = TimSP(ma);
            if (sp == null) return "Không tìm thấy sản phẩm.";

            DanhSachSP.Remove(sp);
            return "";
        }

        public List<SanPham> TimKiem(string tuKhoa)
        {
            List<SanPham> kq = new List<SanPham>();
            tuKhoa = tuKhoa.ToLower();
            foreach (SanPham sp in DanhSachSP)
            {
                if (sp.MaSP.ToLower().Contains(tuKhoa) || sp.TenSP.ToLower().Contains(tuKhoa))
                {
                    kq.Add(sp);
                }
            }
            return kq;
        }
        public List<SanPham> LocTheoDanhMuc(string maDM)
        {
            List<SanPham> kq = new List<SanPham>();
            foreach (SanPham sp in DanhSachSP)
            {
                if (sp.MaDM == maDM)
                {
                    kq.Add(sp);
                }
            }
            return kq;
        }


        public List<SanPham> LocTheoGia(decimal tu, decimal den)
        {
            List<SanPham> kq = new List<SanPham>();
            foreach (SanPham sp in DanhSachSP)
            {
                if (sp.DonGia >= tu && sp.DonGia <= den)
                {
                    kq.Add(sp);
                }
            }
            return kq;
        }

        public List<SanPham> LocSapHet()
        {
            List<SanPham> kq = new List<SanPham>();
            foreach (SanPham sp in DanhSachSP)
            {
                if (sp.SoLuong <= MucSapHet)
                {
                    kq.Add(sp);
                }
            }
            return kq;
        }

        public ChiTietPhieu TaoChiTiet(string maSP, int soLuong, decimal donGia)
        {
            SanPham sp = TimSP(maSP);
            if (sp == null) return null;
            return sp.TaoChiTiet(soLuong, donGia);
        }

        private string KiemTraMaHang(PhieuKho p)
        {
            foreach (ChiTietPhieu ct in p.DanhSachChiTiet)
            {
                if (TimSP(ct.MaSP) == null) return "Mã sản phẩm không tồn tại.";
            }
            return "";
        }
        private string SinhMaPhieu(string loai, string tienTo)
        {
            int maxSo = 0;
            foreach (PhieuKho p in DanhSachPhieu)
            {
                if (p.Loai == loai && !string.IsNullOrEmpty(p.MaPhieu) && p.MaPhieu.StartsWith(tienTo))
                {
                    string phanSo = p.MaPhieu.Substring(tienTo.Length);
                    if (int.TryParse(phanSo, out int so) && so > maxSo)
                    {
                        maxSo = so;
                    }
                }
            }
            return tienTo + (maxSo + 1).ToString("0000");
        }

        public string LapPhieuNhap(PhieuNhap pn)
        {
            string loi = pn.KiemTra();
            if (loi != "") return loi;
            loi = KiemTraMaHang(pn);
            if (loi != "") return loi;
            if (TimNCC(pn.MaNCC) == null) return "Mã nhà cung cấp không tồn tại.";
            foreach (ChiTietPhieu ct in pn.DanhSachChiTiet)
            {
                TimSP(ct.MaSP).TangTon(ct.SoLuong);
            }
            pn.MaPhieu = SinhMaPhieu("Nhập", "PN");
            pn.NgayLap = DateTime.Now;
            DanhSachPhieu.Add(pn);
            return "";
        }

        public string LapPhieuXuat(PhieuXuat px)
        {
            string loi = px.KiemTra();
            if (loi != "") return loi;
            loi = KiemTraMaHang(px);
            if (loi != "") return loi;
            foreach (ChiTietPhieu ct in px.DanhSachChiTiet)
            {
                SanPham sp = TimSP(ct.MaSP);
                int canXuat = px.SoLuongTheoMaSP(ct.MaSP);
                if (canXuat > sp.SoLuong)
                {
                    return "Mặt hàng " + sp.TenSP + " chỉ còn " + sp.SoLuong + ", không đủ để xuất " + canXuat + ".";
                }
            }
            foreach (ChiTietPhieu ct in px.DanhSachChiTiet)
            {
                TimSP(ct.MaSP).GiamTon(ct.SoLuong);
            }

            px.MaPhieu = SinhMaPhieu("Xuất", "PX");
            px.NgayLap = DateTime.Now;
            DanhSachPhieu.Add(px);
            return "";
        }


        public PhieuKho TimPhieu(string maPhieu)
        {
            foreach (PhieuKho p in DanhSachPhieu)
            {
                if (p.MaPhieu == maPhieu) return p;
            }
            return null;
        }
        public List<PhieuKho> LocLichSu(string loai, string maSP, DateTime tuNgay, DateTime denNgay)
        {
            List<PhieuKho> kq = new List<PhieuKho>();
            foreach (PhieuKho p in DanhSachPhieu)
            {
                bool dungloai = (loai == "" || p.Loai == loai);
                bool dungmaSP = (maSP == "" || p.CoMaSP(maSP));
                bool dungNgay=(p.NgayLap.Date >= tuNgay.Date && p.NgayLap.Date <= denNgay.Date);
                if(dungloai && dungmaSP && dungNgay)
                {
                    kq.Add(p);
                }
            }
            return kq;
        }


        public int TongLoaiHang()
        {
            return DanhSachSP.Count;
        }
        public int TongTonKho()
        {
            int tong = 0;
            foreach (SanPham sp in DanhSachSP)
            {
                tong = tong + sp.SoLuong;
            }
            return tong;
        }
        public int TongGiaTri()
        {
            decimal tong = 0;
            foreach (SanPham sp in DanhSachSP)
            {
                tong = tong + sp.GiaTri;
            }
            return (int)tong;
        }
        public int TongPhieuNhap()
        {
            int dem = 0;
            foreach (PhieuKho p in DanhSachPhieu)
            {
                if (p.Loai == "Nhập") dem++;
            }
            return dem;
        }
        public int TongPhieuXuat()
        {
            int dem = 0;
            foreach (PhieuKho p in DanhSachPhieu)
            {
                if (p.Loai == "Xuất") dem++;
            }
            return dem;
        }

        public int TongHetHang()
        {
            return DanhSachSP.Count(sp => sp.SoLuong == 0);
        }

        public int TongSapHet()
        {
            return DanhSachSP.Count(sp => sp.SoLuong > 0 && sp.SoLuong < MucSapHet);
        }

        public string DanhSachCanhBaoTonKho()
        {
            var hetHang = DanhSachSP.Where(sp => sp.SoLuong == 0)
                                    .Select(sp => $"{sp.MaSP} - {sp.TenSP} (Hết)")
                                    .ToList();

            var sapHet = DanhSachSP.Where(sp => sp.SoLuong > 0 && sp.SoLuong < MucSapHet)
                                   .Select(sp => $"{sp.MaSP} - {sp.TenSP} (Còn {sp.SoLuong})")
                                   .ToList();

            List<string> dong = new List<string>();
            if (hetHang.Count > 0) dong.Add("Hết hàng: " + string.Join(", ", hetHang));
            if (sapHet.Count > 0) dong.Add("Cần nhập thêm: " + string.Join(", ", sapHet));

            return dong.Count == 0 ? "Tồn kho ổn định." : string.Join(" | ", dong);
        }


        public void LuuFile(string thuMuc)
        {
            Directory.CreateDirectory(thuMuc);   // chưa có thì tạo, có rồi thì thôi

            BinaryWriter bw = new BinaryWriter(File.Open(thuMuc + "\\danhmuc.dat", FileMode.Create));
            bw.Write(DanhSachDM.Count);
            foreach (DanhMuc dm in DanhSachDM) dm.Ghi(bw);
            bw.Close();

            bw = new BinaryWriter(File.Open(thuMuc + "\\nhacungcap.dat", FileMode.Create));
            bw.Write(DanhSachNCC.Count);
            foreach (NhaCungCap ncc in DanhSachNCC) ncc.Ghi(bw);
            bw.Close();

            bw = new BinaryWriter(File.Open(thuMuc + "\\sanpham.dat", FileMode.Create));
            bw.Write(DanhSachSP.Count);
            foreach (SanPham sp in DanhSachSP) sp.Ghi(bw);
            bw.Close();

            bw = new BinaryWriter(File.Open(thuMuc + "\\lichsu.dat", FileMode.Create));
            bw.Write(DanhSachPhieu.Count);
            foreach (PhieuKho p in DanhSachPhieu) p.Ghi(bw);
            bw.Close();
        }

        public void DocFile(string thuMuc)
        {
            BinaryReader br;
            int n;

            if (File.Exists(thuMuc + "\\danhmuc.dat"))
            {
                br = new BinaryReader(File.Open(thuMuc + "\\danhmuc.dat", FileMode.Open));
                n = br.ReadInt32();
                for (int i = 0; i < n; i++)
                {
                    DanhMuc dm = new DanhMuc();
                    dm.Doc(br);
                    DanhSachDM.Add(dm);
                }
                br.Close();
            }

            if (File.Exists(thuMuc + "\\nhacungcap.dat"))
            {
                br = new BinaryReader(File.Open(thuMuc + "\\nhacungcap.dat", FileMode.Open));
                n = br.ReadInt32();
                for (int i = 0; i < n; i++)
                {
                    NhaCungCap ncc = new NhaCungCap();
                    ncc.Doc(br);
                    DanhSachNCC.Add(ncc);
                }
                br.Close();
            }

            if (File.Exists(thuMuc + "\\sanpham.dat"))
            {
                br = new BinaryReader(File.Open(thuMuc + "\\sanpham.dat", FileMode.Open));
                n = br.ReadInt32();
                for (int i = 0; i < n; i++)
                {
                    SanPham sp = new SanPham();
                    sp.Doc(br);
                    DanhSachSP.Add(sp);
                }
                br.Close();
            }

            // Lịch sử đọc sau cùng vì cần tên hàng từ danh sách sản phẩm
            if (File.Exists(thuMuc + "\\lichsu.dat"))
            {
                br = new BinaryReader(File.Open(thuMuc + "\\lichsu.dat", FileMode.Open));
                n = br.ReadInt32();
                for (int i = 0; i < n; i++)
                {
                    string loai = br.ReadString();      // đọc loại trước để biết tạo phiếu gì

                    PhieuKho p;
                    if (loai == "Nhập") p = new PhieuNhap();
                    else p = new PhieuXuat();

                    p.Doc(br);                          // phiếu tự đọc phần còn lại

                    // Điền tên hàng và đơn vị tính cho từng dòng
                    foreach (ChiTietPhieu ct in p.DanhSachChiTiet)
                    {
                        SanPham sp = TimSP(ct.MaSP);
                        if (sp != null)
                        {
                            ct.TenSP = sp.TenSP;
                            ct.DonViTinh = sp.DonViTinh;
                        }
                        else
                        {
                            ct.TenSP = ct.MaSP;         // sản phẩm đã bị xoá khỏi kho
                        }
                    }
                    DanhSachPhieu.Add(p);
                }
                br.Close();
            }
        }

        public void NapDuLieuMau()
        {
            if (DanhSachDM.Count > 0 || DanhSachSP.Count > 0) return;

            ThemDM(new DanhMuc("DM01", "Đồ uống", "Nước suối, nước ngọt"));
            ThemDM(new DanhMuc("DM02", "Bánh kẹo", "Bánh, kẹo, snack"));
            ThemDM(new DanhMuc("DM03", "Mì gói", "Mì, phở ăn liền"));

            ThemNCC(new NhaCungCap("NCC01", "Công ty Minh Phát", "Quận 7, TP.HCM", "0901000001"));
            ThemNCC(new NhaCungCap("NCC02", "Công ty An Khang", "Quận Tân Bình, TP.HCM", "0901000002"));

            Them(new SanPham("SP001", "Nước suối 500ml", "chai", "DM01", 5000, 120));
            Them(new SanPham("SP002", "Nước ngọt lon", "lon", "DM01", 10000, 60));
            Them(new SanPham("SP003", "Bánh quy bơ", "gói", "DM02", 15000, 8));
            Them(new SanPham("SP004", "Mì gói vị tôm", "gói", "DM03", 4500, 200));
        }

        
    }
}
