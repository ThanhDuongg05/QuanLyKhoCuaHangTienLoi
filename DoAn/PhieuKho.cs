using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DoAn
{
    public class PhieuKho
    {
        // ----- Dữ liệu -----
        public string MaPhieu { get; set; }
        public string Loai { get; set; }          // "Nhập" hoặc "Xuất"
        public DateTime NgayLap { get; set; }
        public string NguoiLap { get; set; }
        public string LyDo { get; set; }
        public List<ChiTietPhieu> DanhSachChiTiet;

        public int TongSoLuong
        {
            get
            {
                int tong = 0;
                foreach (ChiTietPhieu ct in DanhSachChiTiet)
                {
                    tong = tong + ct.SoLuong;
                }
                return tong;
            }
        }

        public decimal TongTien
        {
            get
            {
                decimal tong = 0;
                foreach (ChiTietPhieu ct in DanhSachChiTiet)
                {
                    tong = tong + ct.ThanhTien;
                }
                return tong;
            }
        }

        public PhieuKho()
        {
            MaPhieu = "";
            Loai = "";
            NguoiLap = "";
            LyDo = "";
            DanhSachChiTiet = new List<ChiTietPhieu>();
        }

        public virtual string KiemTra()
        {
            if(NguoiLap =="" )
            {
                return "Người lập không được để trống.";
            }
            if (DanhSachChiTiet.Count == 0)
            {
                return "Phiếu phải có ít nhất một dòng hàng.";
            }
            
            foreach (ChiTietPhieu ct in DanhSachChiTiet)
            {
                if (ct.SoLuong <= 0) return "Số lượng phải lớn hơn 0.";
            }
            return "";
        }

        public bool CoMaSP(string ma)
        {
            foreach(ChiTietPhieu ct in DanhSachChiTiet)
            {
                if (ct.MaSP == ma) return true;
            }
            return false;
        }

        public int SoLuongTheoMaSP(string ma)
        {
            int tong = 0;
            foreach (ChiTietPhieu ct in DanhSachChiTiet)
            {
                if (ct.MaSP == ma)  tong= tong + ct.SoLuong;
            }
            return tong;
        }

        public virtual void GhiRieng(BinaryWriter bw) { }
        public virtual void DocRieng(BinaryReader br) { }
        public void Ghi(BinaryWriter bw)
        { 
            bw.Write(Loai); // ghi loai trc de biet nhap hay xuat
            bw.Write(MaPhieu);
            bw.Write(NgayLap.ToBinary());
            bw.Write(NguoiLap);
            bw.Write(LyDo);
            GhiRieng(bw);

            bw.Write(DanhSachChiTiet.Count);
            foreach(ChiTietPhieu ct in DanhSachChiTiet)
            {
                ct.Ghi(bw);
            }
        }

        public void Doc(BinaryReader br)
        {
            MaPhieu = br.ReadString();
            NgayLap = DateTime.FromBinary(br.ReadInt64());
            NguoiLap = br.ReadString();
            LyDo = br.ReadString();
            DocRieng(br);
            
            int soDong = br.ReadInt32();
            for(int i=0;i<soDong; i++)
            {
                ChiTietPhieu ct = new ChiTietPhieu();
                ct.Doc(br);
                DanhSachChiTiet.Add(ct);
            }
        }
    }
}
