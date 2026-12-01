
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using QuanLyCuaHangMayTinh.DTO;
using QuanLyCuaHangMayTinh.Utils;

namespace QuanLyCuaHangMayTinh.DAL
{
    public class HoaDonDAL
    {
        // Lấy danh sách hóa đơn
        public List<HoaDonHienThiDTO> LayDanhSachHoaDon()
        {
            List<HoaDonHienThiDTO> danhSach =
                new List<HoaDonHienThiDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"
                    SELECT
                        hd.MaHD,
                        kh.TenKH,
                        nv.TenNV,
                        hd.NgayLap,
                        hd.TongTien
                    FROM HoaDon hd
                    INNER JOIN KhachHang kh
                        ON hd.MaKH = kh.MaKH
                    INNER JOIN NhanVien nv
                        ON hd.MaNV = nv.MaNV
                    ORDER BY hd.MaHD DESC";

                using (SqlCommand lenh =
                    new SqlCommand(sql, ketNoi))
                using (SqlDataReader doc =
                    lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        HoaDonHienThiDTO hoaDon =
                            new HoaDonHienThiDTO();

                        hoaDon.MaHD =
                            Convert.ToInt32(doc["MaHD"]);

                        hoaDon.TenKH =
                            doc["TenKH"].ToString() ?? "";

                        hoaDon.TenNV =
                            doc["TenNV"].ToString() ?? "";

                        hoaDon.NgayLap =
                            Convert.ToDateTime(doc["NgayLap"]);

                        hoaDon.TongTien =
                            Convert.ToDecimal(doc["TongTien"]);

                        danhSach.Add(hoaDon);
                    }
                }
            }

            return danhSach;
        }

        // Lấy chi tiết sản phẩm của một hóa đơn
        public List<ChiTietHoaDonHienThiDTO>
            LayChiTietHoaDon(int maHD)
        {
            List<ChiTietHoaDonHienThiDTO> danhSach =
                new List<ChiTietHoaDonHienThiDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"
                    SELECT
                        ct.MaCTHD,
                        ct.MaHD,
                        ct.MaSP,
                        sp.TenSP,
                        ct.SoLuong,
                        ct.DonGia
                    FROM ChiTietHoaDon ct
                    INNER JOIN SanPham sp
                        ON ct.MaSP = sp.MaSP
                    WHERE ct.MaHD = @MaHD
                    ORDER BY ct.MaCTHD";

                using (SqlCommand lenh =
                    new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue(
                        "@MaHD", maHD);

                    using (SqlDataReader doc =
                        lenh.ExecuteReader())
                    {
                        while (doc.Read())
                        {
                            ChiTietHoaDonHienThiDTO chiTiet =
                                new ChiTietHoaDonHienThiDTO();

                            chiTiet.MaCTHD =
                                Convert.ToInt32(doc["MaCTHD"]);

                            chiTiet.MaHD =
                                Convert.ToInt32(doc["MaHD"]);

                            chiTiet.MaSP =
                                Convert.ToInt32(doc["MaSP"]);

                            chiTiet.TenSP =
                                doc["TenSP"].ToString() ?? "";

                            chiTiet.SoLuong =
                                Convert.ToInt32(doc["SoLuong"]);

                            chiTiet.DonGia =
                                Convert.ToDecimal(doc["DonGia"]);

                            danhSach.Add(chiTiet);
                        }
                    }
                }
            }

            return danhSach;
        }
    }
}
