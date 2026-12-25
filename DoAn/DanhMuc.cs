using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn
{
    public class DanhMuc
    {
        
        public string MaDM { get; set; }
        public string TenDM { get; set; }
        public string MoTa { get; set; }

        public DanhMuc()
        {
            MaDM = "";
            TenDM = "";
            MoTa = "";
        }

        public DanhMuc(string ma, string ten, string moTa)
        {
            MaDM = ma;
            TenDM = ten;
            MoTa = moTa;
        }

        // ----- Xử lý của chính danh mục -----
        // Kiểm tra dữ liệu: "" là hợp lệ, ngược lại trả về câu báo lỗi
        public string KiemTra()
        {
            if (MaDM == "" || TenDM == "") return "Mã và tên danh mục không được để trống.";
            return "";
        }

        public void CapNhat(string ten, string moTa)
        {
            TenDM = ten;
            MoTa = moTa;
        }

        // Ghi / đọc chính nó ra file nhị phân
        public void Ghi(BinaryWriter bw)
        {
            bw.Write(MaDM);
            bw.Write(TenDM);
            bw.Write(MoTa);
        }

        public void Doc(BinaryReader br)
        {
            MaDM = br.ReadString();
            TenDM = br.ReadString();
            MoTa = br.ReadString();
        }
    }
}
