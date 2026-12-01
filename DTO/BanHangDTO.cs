
namespace QuanLyCuaHangMayTinh.DTO
{
    public class BanHangDTO
    {
        // Thông tin khách hàng
        public int MaKH { get; set; }

        // Thông tin nhân viên
        public int MaNV { get; set; }

        // Thông tin sản phẩm
        public int MaSP { get; set; }
        public string TenSP { get; set; } = "";

        // Thông tin số lượng và giá
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        // Thành tiền của sản phẩm
        public decimal ThanhTien
        {
            get
            {
                return SoLuong * DonGia;
            }
        }
    }
}
