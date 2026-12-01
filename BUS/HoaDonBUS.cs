
using System.Collections.Generic;
using QuanLyCuaHangMayTinh.DAL;
using QuanLyCuaHangMayTinh.DTO;

namespace QuanLyCuaHangMayTinh.BUS
{
    public class HoaDonBUS
    {
        private HoaDonDAL dal = new HoaDonDAL();

        // Lấy danh sách hóa đơn
        public List<HoaDonHienThiDTO> LayDanhSachHoaDon()
        {
            return dal.LayDanhSachHoaDon();
        }

        // Lấy chi tiết hóa đơn
        public List<ChiTietHoaDonHienThiDTO>
            LayChiTietHoaDon(int maHD)
        {
            if (maHD <= 0)
            {
                return new List<ChiTietHoaDonHienThiDTO>();
            }

            return dal.LayChiTietHoaDon(maHD);
        }
    }
}
