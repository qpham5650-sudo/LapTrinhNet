
using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyCuaHangMayTinh.DAL;
using QuanLyCuaHangMayTinh.DTO;

namespace QuanLyCuaHangMayTinh.BUS
{
    public class BanHangBUS
    {
        private BanHangDAL dal = new BanHangDAL();

        public List<BanHangDTO> LayDanhSachSanPham()
        {
            return dal.LayDanhSachSanPham();
        }

        public List<KhachHangDTO> LayDanhSachKhachHang()
        {
            return dal.LayDanhSachKhachHang();
        }

        public List<NhanVienDTO> LayDanhSachNhanVien()
        {
            return dal.LayDanhSachNhanVien();
        }

        public bool KiemTraSanPham(BanHangDTO sanPham)
        {
            if (sanPham.MaSP <= 0)
                return false;

            if (sanPham.SoLuong <= 0)
                return false;

            if (sanPham.DonGia <= 0)
                return false;

            return true;
        }

        public bool LapHoaDon(
            int maKH,
            int maNV,
            List<BanHangDTO> gioHang)
        {
            if (maKH <= 0 || maNV <= 0)
                return false;

            if (gioHang == null || gioHang.Count == 0)
                return false;

            foreach (BanHangDTO sanPham in gioHang)
            {
                if (!KiemTraSanPham(sanPham))
                    return false;
            }

            HoaDonDTO hoaDon = new HoaDonDTO();

            hoaDon.MaKH = maKH;
            hoaDon.MaNV = maNV;
            hoaDon.NgayLap = DateTime.Now;
            hoaDon.TongTien = gioHang.Sum(x => x.ThanhTien);

            return dal.LapHoaDon(hoaDon, gioHang);
        }
    }
}
