using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn
{
    public class PhieuXuat : PhieuKho
    {
        public string NguoiNhan { get; set; }
        public string BoPhan { get; set; }

        public PhieuXuat()
        {
            Loai = "Xuất";
            NguoiNhan = "";
            BoPhan = "";
        }

        public override string KiemTra()
        {
            string loi = base.KiemTra();
            if (loi != "") return loi;
            if (NguoiNhan == "" || BoPhan == "") return "Người nhận và bộ phận nhận không được để trống.";
            return "";
        }

        public override void GhiRieng(BinaryWriter bw)
        {
            bw.Write(NguoiNhan);
            bw.Write(BoPhan);
        }

        public override void DocRieng(BinaryReader br)
        {
            NguoiNhan = br.ReadString();
            BoPhan = br.ReadString();
        }
    }
}
