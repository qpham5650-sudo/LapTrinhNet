
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using QuanLyCuaHangMayTinh.DTO;
using QuanLyCuaHangMayTinh.Utils;

namespace QuanLyCuaHangMayTinh.DAL
{
    public class BanHangDAL
    {
        public List<BanHangDTO> LayDanhSachSanPham()
        {
            List<BanHangDTO> danhSach = new List<BanHangDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"SELECT MaSP, TenSP, DonGia, SoLuong
                               FROM SanPham";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        BanHangDTO sanPham = new BanHangDTO();

                        sanPham.MaSP = Convert.ToInt32(doc["MaSP"]);
                        sanPham.TenSP = doc["TenSP"].ToString() ?? "";
                        sanPham.DonGia = Convert.ToDecimal(doc["DonGia"]);
                        sanPham.SoLuong = Convert.ToInt32(doc["SoLuong"]);

                        danhSach.Add(sanPham);
                    }
                }
            }

            return danhSach;
        }

        public List<KhachHangDTO> LayDanhSachKhachHang()
        {
            List<KhachHangDTO> danhSach = new List<KhachHangDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"SELECT MaKH, TenKH, SDT, DiaChi
                               FROM KhachHang";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        KhachHangDTO khachHang = new KhachHangDTO();

                        khachHang.MaKH = Convert.ToInt32(doc["MaKH"]);
                        khachHang.TenKH = doc["TenKH"].ToString() ?? "";
                        khachHang.SDT = doc["SDT"] == DBNull.Value
                            ? ""
                            : doc["SDT"].ToString() ?? "";
                        khachHang.DiaChi = doc["DiaChi"] == DBNull.Value
                            ? ""
                            : doc["DiaChi"].ToString() ?? "";

                        danhSach.Add(khachHang);
                    }
                }
            }

            return danhSach;
        }

        public List<NhanVienDTO> LayDanhSachNhanVien()
        {
            List<NhanVienDTO> danhSach = new List<NhanVienDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"SELECT MaNV, TenNV, SDT, DiaChi
                               FROM NhanVien";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        NhanVienDTO nhanVien = new NhanVienDTO();

                        nhanVien.MaNV = Convert.ToInt32(doc["MaNV"]);
                        nhanVien.TenNV = doc["TenNV"].ToString() ?? "";
                        nhanVien.SDT = doc["SDT"] == DBNull.Value
                            ? ""
                            : doc["SDT"].ToString() ?? "";
                        nhanVien.DiaChi = doc["DiaChi"] == DBNull.Value
                            ? ""
                            : doc["DiaChi"].ToString() ?? "";

                        danhSach.Add(nhanVien);
                    }
                }
            }

            return danhSach;
        }

        public bool LapHoaDon(
            HoaDonDTO hoaDon,
            List<BanHangDTO> gioHang)
        {
            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                {
                    try
                    {
                        decimal tongTien = 0;

                        List<BanHangDTO> danhSachTinCay =
                            new List<BanHangDTO>();

                        // Kiểm tra giá và tồn kho trực tiếp trong SQL
                        foreach (BanHangDTO sanPham in gioHang)
                        {
                            string sqlKiemTra = @"
                                SELECT DonGia, SoLuong
                                FROM SanPham WITH (UPDLOCK, HOLDLOCK)
                                WHERE MaSP = @MaSP";

                            using (SqlCommand lenh = new SqlCommand(
                                sqlKiemTra, ketNoi, giaoDich))
                            {
                                lenh.Parameters.AddWithValue(
                                    "@MaSP", sanPham.MaSP);

                                using (SqlDataReader doc =
                                    lenh.ExecuteReader())
                                {
                                    if (!doc.Read())
                                    {
                                        throw new Exception(
                                            "Sản phẩm không còn tồn tại!");
                                    }

                                    decimal donGia =
                                        Convert.ToDecimal(doc["DonGia"]);

                                    int tonKho =
                                        Convert.ToInt32(doc["SoLuong"]);

                                    if (sanPham.SoLuong <= 0)
                                    {
                                        throw new Exception(
                                            "Số lượng sản phẩm không hợp lệ!");
                                    }

                                    if (sanPham.SoLuong > tonKho)
                                    {
                                        throw new Exception(
                                            "Sản phẩm " + sanPham.TenSP +
                                            " không đủ số lượng trong kho!");
                                    }

                                    if (donGia < 0)
                                    {
                                        throw new Exception(
                                            "Đơn giá sản phẩm không hợp lệ!");
                                    }

                                    BanHangDTO moi = new BanHangDTO();

                                    moi.MaSP = sanPham.MaSP;
                                    moi.TenSP = sanPham.TenSP;
                                    moi.SoLuong = sanPham.SoLuong;
                                    moi.DonGia = donGia;

                                    danhSachTinCay.Add(moi);

                                    tongTien +=
                                        moi.SoLuong * moi.DonGia;
                                }
                            }
                        }

                        // Tạo hóa đơn
                        string sqlHoaDon = @"
                            INSERT INTO HoaDon
                            (MaKH, MaNV, TongTien)
                            OUTPUT INSERTED.MaHD
                            VALUES
                            (@MaKH, @MaNV, @TongTien)";

                        int maHD;

                        using (SqlCommand lenh = new SqlCommand(
                            sqlHoaDon, ketNoi, giaoDich))
                        {
                            lenh.Parameters.AddWithValue(
                                "@MaKH", hoaDon.MaKH);

                            lenh.Parameters.AddWithValue(
                                "@MaNV", hoaDon.MaNV);

                            lenh.Parameters.AddWithValue(
                                "@TongTien", tongTien);

                            maHD = Convert.ToInt32(
                                lenh.ExecuteScalar());
                        }

                        // Thêm chi tiết và trừ tồn kho
                        foreach (BanHangDTO sanPham in danhSachTinCay)
                        {
                            string sqlChiTiet = @"
                                INSERT INTO ChiTietHoaDon
                                (MaHD, MaSP, SoLuong, DonGia)
                                VALUES
                                (@MaHD, @MaSP, @SoLuong, @DonGia)";

                            using (SqlCommand lenh = new SqlCommand(
                                sqlChiTiet, ketNoi, giaoDich))
                            {
                                lenh.Parameters.AddWithValue(
                                    "@MaHD", maHD);

                                lenh.Parameters.AddWithValue(
                                    "@MaSP", sanPham.MaSP);

                                lenh.Parameters.AddWithValue(
                                    "@SoLuong", sanPham.SoLuong);

                                lenh.Parameters.AddWithValue(
                                    "@DonGia", sanPham.DonGia);

                                lenh.ExecuteNonQuery();
                            }

                            string sqlCapNhatKho = @"
                                UPDATE SanPham
                                SET SoLuong = SoLuong - @SoLuong
                                WHERE MaSP = @MaSP
                                  AND SoLuong >= @SoLuong";

                            using (SqlCommand lenh = new SqlCommand(
                                sqlCapNhatKho, ketNoi, giaoDich))
                            {
                                lenh.Parameters.AddWithValue(
                                    "@SoLuong", sanPham.SoLuong);

                                lenh.Parameters.AddWithValue(
                                    "@MaSP", sanPham.MaSP);

                                int soDong = lenh.ExecuteNonQuery();

                                if (soDong == 0)
                                {
                                    throw new Exception(
                                        "Không thể cập nhật tồn kho!");
                                }
                            }
                        }

                        giaoDich.Commit();

                        return true;
                    }
                    catch
                    {
                        giaoDich.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
