
using System;
using System.Windows.Forms;
using QuanLyCuaHangMayTinh.GUI;
using QuanLyCuaHangMayTinh.Utils;

namespace QuanLyCuaHangMayTinh
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            bool ketNoiThanhCong = false;

            try
            {
                ketNoiThanhCong =
                    CSDL.KiemTraKetNoiAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối SQL Server.\n\n" + ex.Message,
                    "Lỗi kết nối cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            if (!ketNoiThanhCong)
            {
                MessageBox.Show(
                    "Không tìm thấy SQL Server hoặc database QuanLyCuaHangMayTinh.\n\n" +
                    "Vui lòng kiểm tra SQL Server đã được cài đặt, đang chạy và database đã được tạo.",
                    "Không thể kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            Application.Run(new FormTrangChu());
        }
    }
}
