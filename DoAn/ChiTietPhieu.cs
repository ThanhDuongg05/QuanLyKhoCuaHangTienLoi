using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn
{
    public class ChiTietPhieu
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string DonViTinh { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        public decimal ThanhTien
        {
            get { return DonGia * SoLuong; }
        }

        public ChiTietPhieu()
        {
            MaSP = "";
            TenSP = "";
            DonViTinh = "";
        }

        // Chỉ ghi mã, số lượng, đơn giá. Tên hàng và đơn vị tính
        // sẽ được lấy lại từ sản phẩm khi đọc.
        public void Ghi(BinaryWriter bw)
        {
            bw.Write(MaSP);
            bw.Write(SoLuong);
            bw.Write(DonGia);
        }

        public void Doc(BinaryReader br)
        {
            MaSP = br.ReadString();
            SoLuong = br.ReadInt32();
            DonGia = br.ReadDecimal();
        }
    }
}
