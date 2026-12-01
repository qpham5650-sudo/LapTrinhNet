
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using QuanLyCuaHangMayTinh.DTO;
using QuanLyCuaHangMayTinh.Utils;

namespace QuanLyCuaHangMayTinh.DAL
{
    public class NhapHangGhiDAL
    {
        public bool LapPhieuNhap(
            int maNCC,
            int maNV,
            List<ChiTietPhieuNhapDTO> danhSach,
            out string thongBao)
        {
            thongBao = "";

            if (maNCC <= 0 || maNV <= 0)
            {
                thongBao = "Vui lòng chọn nhà cung cấp và nhân viên!";
                return false;
            }

            if (danhSach == null || danhSach.Count == 0)
            {
                thongBao = "Phiếu nhập chưa có sản phẩm!";
                return false;
            }

            decimal tongTien = 0;

            foreach (ChiTietPhieuNhapDTO ct in danhSach)
            {
                if (ct.MaSP <= 0 || ct.SoLuong <= 0 || ct.DonGia < 0)
                {
                    thongBao = "Thông tin sản phẩm không hợp lệ!";
                    return false;
                }

                tongTien += ct.SoLuong * ct.DonGia;
            }

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                {
                    try
                    {
                        string sqlPhieuNhap = @"
                            INSERT INTO PhieuNhap
                                (MaNCC, MaNV, NgayNhap, TongTien)
                            OUTPUT INSERTED.MaPN
                            VALUES
                                (@MaNCC, @MaNV, GETDATE(), @TongTien)";

                        int maPN;

                        using (SqlCommand lenh = new SqlCommand(
                            sqlPhieuNhap, ketNoi, giaoDich))
                        {
                            lenh.Parameters.AddWithValue("@MaNCC", maNCC);
                            lenh.Parameters.AddWithValue("@MaNV", maNV);
                            lenh.Parameters.AddWithValue("@TongTien", tongTien);

                            maPN = Convert.ToInt32(
                                lenh.ExecuteScalar());
                        }

                        foreach (ChiTietPhieuNhapDTO ct in danhSach)
                        {
                            string sqlCapNhatKho = @"
                                UPDATE SanPham
                                SET SoLuong = SoLuong + @SoLuong
                                WHERE MaSP = @MaSP";

                            using (SqlCommand lenh = new SqlCommand(
                                sqlCapNhatKho, ketNoi, giaoDich))
                            {
                                lenh.Parameters.AddWithValue(
                                    "@SoLuong", ct.SoLuong);

                                lenh.Parameters.AddWithValue(
                                    "@MaSP", ct.MaSP);

                                int soDong = lenh.ExecuteNonQuery();

                                if (soDong == 0)
                                {
                                    throw new Exception(
                                        "Không tìm thấy sản phẩm mã " + ct.MaSP);
                                }
                            }

                            string sqlChiTiet = @"
                                INSERT INTO ChiTietPhieuNhap
                                    (MaPN, MaSP, SoLuong, DonGia)
                                VALUES
                                    (@MaPN, @MaSP, @SoLuong, @DonGia)";

                            using (SqlCommand lenh = new SqlCommand(
                                sqlChiTiet, ketNoi, giaoDich))
                            {
                                lenh.Parameters.AddWithValue("@MaPN", maPN);
                                lenh.Parameters.AddWithValue("@MaSP", ct.MaSP);
                                lenh.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                                lenh.Parameters.AddWithValue("@DonGia", ct.DonGia);

                                lenh.ExecuteNonQuery();
                            }
                        }

                        giaoDich.Commit();

                        thongBao =
                            "Lập phiếu nhập thành công! Mã phiếu: " + maPN;

                        return true;
                    }
                    catch (Exception ex)
                    {
                        giaoDich.Rollback();

                        thongBao = "Lập phiếu nhập thất bại: " + ex.Message;

                        return false;
                    }
                }
            }
        }
    }
}
