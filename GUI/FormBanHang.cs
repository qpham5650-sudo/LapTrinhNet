
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QuanLyCuaHangMayTinh.BUS;
using QuanLyCuaHangMayTinh.DTO;

namespace QuanLyCuaHangMayTinh.GUI
{
    public class FormBanHang : Form
    {
        private BanHangBUS bus = new BanHangBUS();

        private ComboBox cboKhachHang = new ComboBox();
        private ComboBox cboNhanVien = new ComboBox();
        private ComboBox cboSanPham = new ComboBox();

        private NumericUpDown numSoLuong = new NumericUpDown();

        private DataGridView dgvGioHang = new DataGridView();

        private Button btnThem = new Button();
        private Button btnXoa = new Button();
        private Button btnLamMoi = new Button();
        private Button btnXacNhan = new Button();

        private Label lblTongTien = new Label();

        private List<BanHangDTO> gioHang = new List<BanHangDTO>();

        public FormBanHang()
        {
            TaoGiaoDien();
            TaiDanhSachKhachHang();
            TaiDanhSachNhanVien();
            TaiDanhSachSanPham();
            CapNhatGioHang();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Quản lý bán hàng";
            this.Size = new System.Drawing.Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblKhachHang = new Label();
            lblKhachHang.Text = "Khách hàng:";
            lblKhachHang.SetBounds(20, 20, 100, 25);

            cboKhachHang.SetBounds(130, 20, 300, 30);
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.DisplayMember = "TenKH";
            cboKhachHang.ValueMember = "MaKH";

            Label lblNhanVien = new Label();
            lblNhanVien.Text = "Nhân viên:";
            lblNhanVien.SetBounds(470, 20, 100, 25);

            cboNhanVien.SetBounds(570, 20, 300, 30);
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.DisplayMember = "TenNV";
            cboNhanVien.ValueMember = "MaNV";

            Label lblSanPham = new Label();
            lblSanPham.Text = "Sản phẩm:";
            lblSanPham.SetBounds(20, 70, 100, 25);

            cboSanPham.SetBounds(130, 70, 300, 30);
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";

            Label lblSoLuong = new Label();
            lblSoLuong.Text = "Số lượng:";
            lblSoLuong.SetBounds(470, 70, 80, 25);

            numSoLuong.SetBounds(550, 70, 100, 30);
            numSoLuong.Minimum = 1;
            numSoLuong.Maximum = 100000;

            btnThem.Text = "Thêm vào giỏ";
            btnThem.SetBounds(680, 65, 130, 35);
            btnThem.Click += BtnThem_Click;

            btnXoa.Text = "Xóa sản phẩm";
            btnXoa.SetBounds(820, 65, 120, 35);
            btnXoa.Click += BtnXoa_Click;

            btnLamMoi.Text = "Làm mới";
            btnLamMoi.SetBounds(950, 65, 100, 35);
            btnLamMoi.Click += BtnLamMoi_Click;

            Label lblGioHang = new Label();
            lblGioHang.Text = "DANH SÁCH SẢN PHẨM ĐANG BÁN";
            lblGioHang.SetBounds(20, 130, 400, 30);

            dgvGioHang.SetBounds(20, 170, 1030, 350);
            dgvGioHang.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvGioHang.MultiSelect = false;
            dgvGioHang.ReadOnly = true;
            dgvGioHang.AllowUserToAddRows = false;

            btnXacNhan.Text = "Xác nhận bán hàng";
            btnXacNhan.SetBounds(20, 540, 180, 40);
            btnXacNhan.Click += BtnXacNhan_Click;

            lblTongTien.Text = "Tổng tiền: 0 VNĐ";
            lblTongTien.SetBounds(700, 540, 350, 35);
            lblTongTien.Font =
                new System.Drawing.Font("Arial", 14,
                System.Drawing.FontStyle.Bold);

            this.Controls.Add(lblKhachHang);
            this.Controls.Add(cboKhachHang);

            this.Controls.Add(lblNhanVien);
            this.Controls.Add(cboNhanVien);

            this.Controls.Add(lblSanPham);
            this.Controls.Add(cboSanPham);

            this.Controls.Add(lblSoLuong);
            this.Controls.Add(numSoLuong);

            this.Controls.Add(btnThem);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnLamMoi);
            this.Controls.Add(btnXacNhan);

            this.Controls.Add(lblGioHang);
            this.Controls.Add(dgvGioHang);
            this.Controls.Add(lblTongTien);
        }

        private void TaiDanhSachKhachHang()
        {
            cboKhachHang.DataSource =
                bus.LayDanhSachKhachHang();
        }

        private void TaiDanhSachNhanVien()
        {
            cboNhanVien.DataSource =
                bus.LayDanhSachNhanVien();
        }

        private void TaiDanhSachSanPham()
        {
            cboSanPham.DataSource =
                bus.LayDanhSachSanPham();
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            BanHangDTO sanPham =
                (BanHangDTO)cboSanPham.SelectedItem;

            int soLuong = (int)numSoLuong.Value;

            if (soLuong > sanPham.SoLuong)
            {
                MessageBox.Show("Số lượng vượt quá tồn kho!");
                return;
            }

            BanHangDTO sanPhamTrongGio =
                gioHang.FirstOrDefault(x => x.MaSP == sanPham.MaSP);

            int soLuongDaChon = sanPhamTrongGio?.SoLuong ?? 0;

            if (soLuongDaChon + soLuong > sanPham.SoLuong)
            {
                MessageBox.Show("Tổng số lượng trong giỏ vượt quá tồn kho!");
                return;
            }

            if (sanPhamTrongGio != null)
            {
                sanPhamTrongGio.SoLuong += soLuong;
            }
            else
            {
                BanHangDTO moi = new BanHangDTO();

                moi.MaSP = sanPham.MaSP;
                moi.TenSP = sanPham.TenSP;
                moi.DonGia = sanPham.DonGia;
                moi.SoLuong = soLuong;

                gioHang.Add(moi);
            }

            CapNhatGioHang();
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            int maSP = Convert.ToInt32(
                dgvGioHang.CurrentRow.Cells["MaSP"].Value);

            gioHang.RemoveAll(x => x.MaSP == maSP);

            CapNhatGioHang();
        }

        private void BtnLamMoi_Click(object? sender, EventArgs e)
        {
            gioHang.Clear();

            TaiDanhSachKhachHang();
            TaiDanhSachNhanVien();
            TaiDanhSachSanPham();

            CapNhatGioHang();
        }

        private void BtnXacNhan_Click(object? sender, EventArgs e)
        {
            if (cboKhachHang.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!");
                return;
            }

            if (cboNhanVien.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!");
                return;
            }

            if (gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!");
                return;
            }

            KhachHangDTO khachHang =
                (KhachHangDTO)cboKhachHang.SelectedItem;

            NhanVienDTO nhanVien =
                (NhanVienDTO)cboNhanVien.SelectedItem;

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xác nhận bán hàng?\n" +
                "Tổng tiền: " +
                gioHang.Sum(x => x.ThanhTien).ToString("N0") +
                " VNĐ",
                "Xác nhận bán hàng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                bool ketQua = bus.LapHoaDon(
                    khachHang.MaKH,
                    nhanVien.MaNV,
                    gioHang);

                if (ketQua)
                {
                    MessageBox.Show(
                        "Lập hóa đơn thành công!\n" +
                        "Tồn kho đã được cập nhật.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    gioHang.Clear();

                    TaiDanhSachSanPham();

                    CapNhatGioHang();
                }
                else
                {
                    MessageBox.Show(
                        "Không thể lập hóa đơn! Vui lòng kiểm tra lại thông tin.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lập hóa đơn thất bại!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CapNhatGioHang()
        {
            dgvGioHang.DataSource = null;

            dgvGioHang.DataSource = gioHang.Select(x => new
            {
                x.MaSP,
                x.TenSP,
                x.SoLuong,
                x.DonGia,
                x.ThanhTien
            }).ToList();

            decimal tongTien = gioHang.Sum(x => x.ThanhTien);

            lblTongTien.Text =
                "Tổng tiền: " + tongTien.ToString("N0") + " VNĐ";
        }
    }
}
