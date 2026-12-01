
using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHangMayTinh.GUI;

namespace QuanLyCuaHangMayTinh.GUI
{
    public class FormTrangChu : Form
    {
        public FormTrangChu()
        {
            TaoGiaoDien();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Quản lý cửa hàng máy tính";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            Label lblTieuDe = new Label();
            lblTieuDe.Text = "PHẦN MỀM QUẢN LÝ CỬA HÀNG MÁY TÍNH";
            lblTieuDe.Font = new Font("Arial", 20, FontStyle.Bold);
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            lblTieuDe.SetBounds(50, 35, 880, 60);

            Label lblHuongDan = new Label();
            lblHuongDan.Text = "VUI LÒNG CHỌN CHỨC NĂNG";
            lblHuongDan.Font = new Font("Arial", 12, FontStyle.Bold);
            lblHuongDan.TextAlign = ContentAlignment.MiddleCenter;
            lblHuongDan.SetBounds(50, 110, 880, 35);

            Button btnKhachHang = TaoNut("QUẢN LÝ KHÁCH HÀNG");
            btnKhachHang.SetBounds(100, 190, 350, 90);
            btnKhachHang.Click += (s, e) => MoForm(new FormKhachHang());

            Button btnBanHang = TaoNut("QUẢN LÝ BÁN HÀNG");
            btnBanHang.SetBounds(550, 190, 350, 90);
            btnBanHang.Click += (s, e) => MoForm(new FormBanHang());

            Button btnHoaDon = TaoNut("QUẢN LÝ HÓA ĐƠN");
            btnHoaDon.SetBounds(100, 320, 350, 90);
            btnHoaDon.Click += (s, e) => MoForm(new FormHoaDon());

            Button btnSanPham = TaoNut("QUẢN LÝ SẢN PHẨM");
            btnSanPham.SetBounds(550, 320, 350, 90);
            btnSanPham.Click += (s, e) => MoForm(new FormSanPham());

            Button btnDanhMuc = TaoNut("QUẢN LÝ DANH MỤC");
            btnDanhMuc.SetBounds(100, 450, 350, 90);
            btnDanhMuc.Click += (s, e) => MoForm(new FormDanhMuc());

            Button btnNhapHang = TaoNut("QUẢN LÝ NHẬP HÀNG");
            btnNhapHang.SetBounds(550, 450, 350, 90);
            btnNhapHang.Click += (s, e) => MoForm(new FormNhapHang());

            this.Controls.Add(lblTieuDe);
            this.Controls.Add(lblHuongDan);
            this.Controls.Add(btnKhachHang);
            this.Controls.Add(btnBanHang);
            this.Controls.Add(btnHoaDon);
            this.Controls.Add(btnSanPham);
            this.Controls.Add(btnDanhMuc);
            this.Controls.Add(btnNhapHang);
        }

        private Button TaoNut(string noiDung)
        {
            Button nut = new Button();

            nut.Text = noiDung;
            nut.Font = new Font("Arial", 12, FontStyle.Bold);
            nut.BackColor = Color.LightSteelBlue;
            nut.ForeColor = Color.Black;
            nut.FlatStyle = FlatStyle.Flat;
            nut.Cursor = Cursors.Hand;

            return nut;
        }

        private void MoForm(Form form)
        {
            form.StartPosition = FormStartPosition.CenterScreen;
            form.ShowDialog();
            form.Dispose();
        }
    }
}
