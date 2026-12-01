
namespace QuanLyCuaHangMayTinh.DTO
{
    public class ChiTietPhieuNhapDTO
    {
        public int MaCTPN { get; set; }

        public int MaPN { get; set; }

        public int MaSP { get; set; }

        public string TenSP { get; set; } = "";

        public int SoLuong { get; set; }

        public decimal DonGia { get; set; }

        public decimal ThanhTien
        {
            get
            {
                return SoLuong * DonGia;
            }
        }
    }
}
