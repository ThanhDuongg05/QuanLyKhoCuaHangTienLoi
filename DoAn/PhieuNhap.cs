using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn
{
    public class PhieuNhap : PhieuKho
    {
        public string MaNCC { get; set; }
        public string NguoiGiao { get; set; }
        public string SoHoaDon { get; set; }

        public PhieuNhap()
        {
            Loai = "Nhập";
            MaNCC = "";
            NguoiGiao = "";
            SoHoaDon = "";
        }

        // "override" = viết lại hàm của lớp cha
        public override string KiemTra()
        {
            string loi = base.KiemTra();         // kiểm tra phần chung trước
            if (loi != "") return loi;
            if (MaNCC == "") return "Hãy chọn nhà cung cấp.";
            return "";
        }

        public override void GhiRieng(BinaryWriter bw)
        {
            bw.Write(MaNCC);
            bw.Write(NguoiGiao);
            bw.Write(SoHoaDon);
        }

        public override void DocRieng(BinaryReader br)
        {
            MaNCC = br.ReadString();
            NguoiGiao = br.ReadString();
            SoHoaDon = br.ReadString();
        }
    }
}
