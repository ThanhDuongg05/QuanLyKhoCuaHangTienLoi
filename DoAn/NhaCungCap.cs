using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn
{
    public class NhaCungCap
    {
       
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }

        public NhaCungCap()
        {
            MaNCC = "";
            TenNCC = "";
            DiaChi = "";
            SDT = "";
        }

        public NhaCungCap(string ma, string ten, string diaChi, string sdt)
        {
            MaNCC = ma;
            TenNCC = ten;
            DiaChi = diaChi;
            SDT = sdt;
        }

        // ----- Xử lý của chính nhà cung cấp -----
        public string KiemTra()
        {
            if (MaNCC == "" || TenNCC == "") return "Mã và tên nhà cung cấp không được để trống.";
            return "";
        }

        public void CapNhat(string ten, string diaChi, string sdt)
        {
            TenNCC = ten;
            DiaChi = diaChi;
            SDT = sdt;
        }

        public void Ghi(BinaryWriter bw)
        {
            bw.Write(MaNCC);
            bw.Write(TenNCC);
            bw.Write(DiaChi);
            bw.Write(SDT);
        }

        public void Doc(BinaryReader br)
        {
            MaNCC = br.ReadString();
            TenNCC = br.ReadString();
            DiaChi = br.ReadString();
            SDT = br.ReadString();
        }
    }
}
