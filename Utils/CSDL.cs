using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyCuaHangMayTinh.Utils
{
    public class CSDL
    {
        private const string TenDatabase = "QuanLyCuaHangMayTinh";

        private static string? chuoiKetNoi;

        public static SqlConnection TaoKetNoi()
        {
            if (string.IsNullOrWhiteSpace(chuoiKetNoi))
            {
                throw new InvalidOperationException(
                    "Chưa tìm thấy SQL Server hoặc chưa kiểm tra kết nối."
                );
            }

            return new SqlConnection(chuoiKetNoi);
        }

        public static async Task<bool> KiemTraKetNoiAsync()
        {
            chuoiKetNoi = null;

            List<string> danhSachMayChu = LayDanhSachMayChu();

            foreach (string mayChu in danhSachMayChu.Distinct())
            {
                try
                {
                    SqlConnectionStringBuilder builder =
                        new SqlConnectionStringBuilder
                        {
                            DataSource = mayChu,
                            InitialCatalog = TenDatabase,
                            IntegratedSecurity = true,
                            TrustServerCertificate = true,
                            ConnectTimeout = 3
                        };

                    using SqlConnection ketNoi =
                        new SqlConnection(builder.ConnectionString);

                    await ketNoi.OpenAsync();

                    chuoiKetNoi = builder.ConnectionString;

                    return true;
                }
                catch
                {
                    // Thử SQL Server tiếp theo.
                }
            }

            return false;
        }

        private static List<string> LayDanhSachMayChu()
        {
            List<string> danhSach = new List<string>();

            string tenMay = Environment.MachineName;

            // Kiểm tra SQL Server mặc định.
            danhSach.Add(tenMay);
            danhSach.Add("localhost");
            danhSach.Add(".");

            // Kiểm tra các instance phổ biến.
            danhSach.Add($@"{tenMay}\SQLEXPRESS");
            danhSach.Add($@"{tenMay}\MSSQLSERVER01");
            danhSach.Add($@"{tenMay}\MSSQLSERVER");
            danhSach.Add(@".\SQLEXPRESS");
            danhSach.Add(@".\MSSQLSERVER01");

            // Đọc danh sách instance từ Windows Registry.
            try
            {
                using RegistryKey? key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL"
                );

                if (key != null)
                {
                    foreach (string instance in key.GetValueNames())
                    {
                        if (instance.Equals(
                            "MSSQLSERVER",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            danhSach.Add(tenMay);
                        }
                        else
                        {
                            danhSach.Add($@"{tenMay}\{instance}");
                        }
                    }
                }
            }
            catch
            {
                // Tiếp tục sử dụng danh sách máy chủ hiện có.
            }

            return danhSach;
        }
    }
}