
using System.Collections.Generic;
using QuanLyCuaHangMayTinh.DAL;
using QuanLyCuaHangMayTinh.DTO;

namespace QuanLyCuaHangMayTinh.BUS
{
    public class NhapHangBUS
    {
        private NhapHangDAL dal = new NhapHangDAL();

        private NhapHangGhiDAL ghiDAL = new NhapHangGhiDAL();

        // Lấy danh sách nhà cung cấp
        public List<NhaCungCapDTO> LayDanhSachNhaCungCap()
        {
            return dal.LayDanhSachNhaCungCap();
        }

        // Lấy danh sách nhân viên
        public List<NhanVienDTO> LayDanhSachNhanVien()
        {
            return dal.LayDanhSachNhanVien();
        }

        // Lấy danh sách sản phẩm
        public List<SanPhamDTO> LayDanhSachSanPham()
        {
            return dal.LayDanhSachSanPham();
        }

        // Lấy danh sách phiếu nhập
        public List<PhieuNhapDTO> LayDanhSachPhieuNhap()
        {
            return dal.LayDanhSachPhieuNhap();
        }

        // Lấy chi tiết phiếu nhập
        public List<ChiTietPhieuNhapDTO> LayChiTietPhieuNhap(int maPN)
        {
            if (maPN <= 0)
            {
                return new List<ChiTietPhieuNhapDTO>();
            }

            return dal.LayChiTietPhieuNhap(maPN);
        }

        // Lập phiếu nhập
        public bool LapPhieuNhap(
            int maNCC,
            int maNV,
            List<ChiTietPhieuNhapDTO> danhSach,
            out string thongBao)
        {
            if (maNCC <= 0 || maNV <= 0)
            {
                thongBao = "Vui lòng chọn nhà cung cấp và nhân viên!";
                return false;
            }

            if (danhSach == null || danhSach.Count == 0)
            {
                thongBao = "Vui lòng thêm sản phẩm vào phiếu nhập!";
                return false;
            }

            return ghiDAL.LapPhieuNhap(
                maNCC,
                maNV,
                danhSach,
                out thongBao);
        }
    }
}
