using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn
{
    public class SanPham
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string DonViTinh { get; set; }
        public string MaDM { get; set; }
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }

        // Giá trị tồn = đơn giá * số lượng 
        public decimal GiaTri
        {
            get { return DonGia * SoLuong; }
        }

        public SanPham()
        {
            MaSP = "";
            TenSP = "";
            DonViTinh = "";
            MaDM = "";
        }

        public SanPham(string ma, string ten, string dvt, string maDM, decimal donGia, int soLuong)
        {
            MaSP = ma;
            TenSP = ten;
            DonViTinh = dvt;
            MaDM = maDM;
            DonGia = donGia;
            SoLuong = soLuong;
        }

        public string KiemTra()
        {
            if(MaSP =="" || TenSP=="") return "Mã và tên sản phẩm không được để trống.";
            if(DonGia<0||SoLuong<0) return "Đơn giá và số lượng phải >= 0.";
            return "";
        }

        public void CapNhat(string ten, string dvt, string maDM, decimal donGia)
        {
            TenSP = ten;
            DonViTinh = dvt;
            MaDM = maDM;
            DonGia = donGia;
        }

        public bool SapHet(int mucSapHet)
        {
            return SoLuong <= mucSapHet;
        }
        public void TangTon(int soLuong)
        {
            SoLuong = SoLuong + soLuong;
        }
        public void GiamTon(int soLuong)
        {
            SoLuong = SoLuong - soLuong;
        }
        public ChiTietPhieu TaoChiTiet(int soLuong, decimal donGia)
        {
            ChiTietPhieu ct = new ChiTietPhieu();
            ct.MaSP = MaSP;
            ct.TenSP = TenSP;
            ct.DonViTinh = DonViTinh;
            ct.SoLuong = soLuong;
            ct.DonGia = donGia;
            return ct;
        }

        public void Ghi(BinaryWriter bw)
        {
            bw.Write(MaSP);
            bw.Write(TenSP);
            bw.Write(DonViTinh);
            bw.Write(MaDM);
            bw.Write(DonGia);
            bw.Write(SoLuong);
        }

        public void Doc(BinaryReader br)
        {
            MaSP = br.ReadString();
            TenSP = br.ReadString();
            DonViTinh = br.ReadString();
            MaDM = br.ReadString();
            DonGia = br.ReadDecimal();
            SoLuong = br.ReadInt32();
        }
    }
}
