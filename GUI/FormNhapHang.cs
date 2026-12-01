
using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHangMayTinh.BUS;
using QuanLyCuaHangMayTinh.DTO;

namespace QuanLyCuaHangMayTinh.GUI
{
    public class FormNhapHang : Form
    {
        private NhapHangBUS bus = new NhapHangBUS();

        private ComboBox cboNhaCungCap = new ComboBox();
        private ComboBox cboNhanVien = new ComboBox();
        private ComboBox cboSanPham = new ComboBox();

        private NumericUpDown numSoLuong = new NumericUpDown();
        private NumericUpDown numDonGia = new NumericUpDown();

        private Button btnThem = new Button();
        private Button btnXoa = new Button();
        private Button btnLapPhieu = new Button();
        private Button btnLamMoi = new Button();

        private DataGridView dgvNhapHang = new DataGridView();
        private DataGridView dgvPhieuNhap = new DataGridView();
        private DataGridView dgvChiTiet = new DataGridView();

        private Label lblTongTien = new Label();

        private List<ChiTietPhieuNhapDTO> gioNhap =
            new List<ChiTietPhieuNhapDTO>();

        public FormNhapHang()
        {
            TaoGiaoDien();

            dgvPhieuNhap.SelectionChanged +=
                DgvPhieuNhap_SelectionChanged;

            TaiDuLieuBanDau();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Quản lý nhập hàng";
            this.Size = new Size(1250, 850);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTieuDe = new Label();
            lblTieuDe.Text = "QUẢN LÝ NHẬP HÀNG";
            lblTieuDe.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTieuDe.SetBounds(20, 15, 400, 35);

            Label lblNCC = new Label();
            lblNCC.Text = "Nhà cung cấp:";
            lblNCC.SetBounds(20, 65, 110, 25);

            cboNhaCungCap.SetBounds(135, 62, 250, 30);
            cboNhaCungCap.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblNV = new Label();
            lblNV.Text = "Nhân viên:";
            lblNV.SetBounds(420, 65, 80, 25);

            cboNhanVien.SetBounds(505, 62, 250, 30);
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblSP = new Label();
            lblSP.Text = "Sản phẩm:";
            lblSP.SetBounds(20, 110, 110, 25);

            cboSanPham.SetBounds(135, 107, 250, 30);
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblSoLuong = new Label();
            lblSoLuong.Text = "Số lượng:";
            lblSoLuong.SetBounds(420, 110, 80, 25);

            numSoLuong.SetBounds(505, 107, 100, 30);
            numSoLuong.Minimum = 1;
            numSoLuong.Maximum = 100000;

            Label lblDonGia = new Label();
            lblDonGia.Text = "Đơn giá nhập:";
            lblDonGia.SetBounds(650, 110, 100, 25);

            numDonGia.SetBounds(755, 107, 150, 30);
            numDonGia.Minimum = 0;
            numDonGia.Maximum = 1000000000;
            numDonGia.ThousandsSeparator = true;

            btnThem.Text = "Thêm sản phẩm";
            btnThem.SetBounds(930, 105, 130, 35);
            btnThem.Click += BtnThem_Click;

            btnXoa.Text = "Xóa sản phẩm";
            btnXoa.SetBounds(1070, 105, 130, 35);
            btnXoa.Click += BtnXoa_Click;

            Label lblDanhSachNhap = new Label();
            lblDanhSachNhap.Text = "DANH SÁCH SẢN PHẨM NHẬP";
            lblDanhSachNhap.Font = new Font("Arial", 11, FontStyle.Bold);
            lblDanhSachNhap.SetBounds(20, 155, 350, 25);

            dgvNhapHang.SetBounds(20, 185, 1180, 180);
            CaiDatBang(dgvNhapHang);

            lblTongTien.Font = new Font("Arial", 11, FontStyle.Bold);
            lblTongTien.SetBounds(20, 375, 350, 25);

            btnLapPhieu.Text = "Lập phiếu nhập";
            btnLapPhieu.SetBounds(930, 370, 130, 35);
            btnLapPhieu.Click += BtnLapPhieu_Click;

            btnLamMoi.Text = "Làm mới";
            btnLamMoi.SetBounds(1070, 370, 130, 35);
            btnLamMoi.Click += BtnLamMoi_Click;

            Label lblDanhSachPhieu = new Label();
            lblDanhSachPhieu.Text = "DANH SÁCH PHIẾU NHẬP";
            lblDanhSachPhieu.Font = new Font("Arial", 11, FontStyle.Bold);
            lblDanhSachPhieu.SetBounds(20, 425, 350, 25);

            dgvPhieuNhap.SetBounds(20, 455, 1180, 150);
            CaiDatBang(dgvPhieuNhap);

            Label lblChiTiet = new Label();
            lblChiTiet.Text = "CHI TIẾT PHIẾU NHẬP";
            lblChiTiet.Font = new Font("Arial", 11, FontStyle.Bold);
            lblChiTiet.SetBounds(20, 620, 350, 25);

            dgvChiTiet.SetBounds(20, 650, 1180, 140);
            CaiDatBang(dgvChiTiet);

            this.Controls.Add(lblTieuDe);
            this.Controls.Add(lblNCC);
            this.Controls.Add(cboNhaCungCap);
            this.Controls.Add(lblNV);
            this.Controls.Add(cboNhanVien);
            this.Controls.Add(lblSP);
            this.Controls.Add(cboSanPham);
            this.Controls.Add(lblSoLuong);
            this.Controls.Add(numSoLuong);
            this.Controls.Add(lblDonGia);
            this.Controls.Add(numDonGia);
            this.Controls.Add(btnThem);
            this.Controls.Add(btnXoa);
            this.Controls.Add(lblDanhSachNhap);
            this.Controls.Add(dgvNhapHang);
            this.Controls.Add(lblTongTien);
            this.Controls.Add(btnLapPhieu);
            this.Controls.Add(btnLamMoi);
            this.Controls.Add(lblDanhSachPhieu);
            this.Controls.Add(dgvPhieuNhap);
            this.Controls.Add(lblChiTiet);
            this.Controls.Add(dgvChiTiet);
        }

        private void CaiDatBang(DataGridView bang)
        {
            bang.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            bang.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            bang.MultiSelect = false;
            bang.ReadOnly = true;
            bang.AllowUserToAddRows = false;
            bang.RowHeadersVisible = false;
        }

        private void TaiDuLieuBanDau()
        {
            cboNhaCungCap.DataSource =
                bus.LayDanhSachNhaCungCap();

            cboNhaCungCap.DisplayMember = "TenNCC";
            cboNhaCungCap.ValueMember = "MaNCC";

            cboNhanVien.DataSource =
                bus.LayDanhSachNhanVien();

            cboNhanVien.DisplayMember = "TenNV";
            cboNhanVien.ValueMember = "MaNV";

            cboSanPham.DataSource =
                bus.LayDanhSachSanPham();

            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";

            HienThiGioNhap();
            TaiDanhSachPhieuNhap();
        }

        private void HienThiGioNhap()
        {
            dgvNhapHang.DataSource = null;

            dgvNhapHang.DataSource = gioNhap.Select(x => new
            {
                x.MaSP,
                x.TenSP,
                x.SoLuong,
                x.DonGia,
                x.ThanhTien
            }).ToList();

            if (dgvNhapHang.Columns.Count > 0)
            {
                dgvNhapHang.Columns["MaSP"].HeaderText = "Mã sản phẩm";
                dgvNhapHang.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                dgvNhapHang.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvNhapHang.Columns["DonGia"].HeaderText = "Đơn giá nhập";
                dgvNhapHang.Columns["ThanhTien"].HeaderText = "Thành tiền";

                dgvNhapHang.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvNhapHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }

            decimal tongTien = gioNhap.Sum(x => x.ThanhTien);

            lblTongTien.Text =
                "Tổng tiền nhập: " + tongTien.ToString("N0") + " VNĐ";
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is not SanPhamDTO sanPham)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            int soLuong = Convert.ToInt32(numSoLuong.Value);
            decimal donGia = numDonGia.Value;

            ChiTietPhieuNhapDTO daCo =
                gioNhap.FirstOrDefault(x => x.MaSP == sanPham.MaSP);

            if (daCo != null)
            {
                daCo.SoLuong += soLuong;
                daCo.DonGia = donGia;
            }
            else
            {
                gioNhap.Add(new ChiTietPhieuNhapDTO
                {
                    MaSP = sanPham.MaSP,
                    TenSP = sanPham.TenSP,
                    SoLuong = soLuong,
                    DonGia = donGia
                });
            }

            HienThiGioNhap();
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvNhapHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            int maSP = Convert.ToInt32(
                dgvNhapHang.CurrentRow.Cells["MaSP"].Value);

            gioNhap.RemoveAll(x => x.MaSP == maSP);

            HienThiGioNhap();
        }

        private void BtnLapPhieu_Click(object? sender, EventArgs e)
        {
            if (cboNhaCungCap.SelectedValue == null ||
                cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show(
                    "Vui lòng kiểm tra nhà cung cấp và nhân viên!");
                return;
            }

            int maNCC = Convert.ToInt32(cboNhaCungCap.SelectedValue);
            int maNV = Convert.ToInt32(cboNhanVien.SelectedValue);

            bool thanhCong = bus.LapPhieuNhap(
                maNCC,
                maNV,
                gioNhap,
                out string thongBao);

            MessageBox.Show(thongBao);

            if (thanhCong)
            {
                gioNhap.Clear();
                HienThiGioNhap();

                TaiDanhSachPhieuNhap();
            }
        }

        private void TaiDanhSachPhieuNhap()
        {
            dgvPhieuNhap.DataSource = null;

            dgvPhieuNhap.DataSource =
                bus.LayDanhSachPhieuNhap();

            if (dgvPhieuNhap.Columns.Count > 0)
            {
                dgvPhieuNhap.Columns["MaPN"].HeaderText = "Mã phiếu nhập";
                dgvPhieuNhap.Columns["MaNCC"].Visible = false;
                dgvPhieuNhap.Columns["MaNV"].Visible = false;
                dgvPhieuNhap.Columns["TenNCC"].HeaderText = "Nhà cung cấp";
                dgvPhieuNhap.Columns["TenNV"].HeaderText = "Nhân viên";
                dgvPhieuNhap.Columns["NgayNhap"].HeaderText = "Ngày nhập";
                dgvPhieuNhap.Columns["TongTien"].HeaderText = "Tổng tiền";

                dgvPhieuNhap.Columns["NgayNhap"].DefaultCellStyle.Format =
                    "dd/MM/yyyy HH:mm";

                dgvPhieuNhap.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            }

            HienThiChiTietPhieuDangChon();
        }

        private void DgvPhieuNhap_SelectionChanged(
            object? sender, EventArgs e)
        {
            HienThiChiTietPhieuDangChon();
        }

        private void HienThiChiTietPhieuDangChon()
        {
            if (dgvPhieuNhap.CurrentRow == null)
            {
                dgvChiTiet.DataSource = null;
                return;
            }

            object? giaTriMaPN =
                dgvPhieuNhap.CurrentRow.Cells["MaPN"].Value;

            if (giaTriMaPN == null || giaTriMaPN == DBNull.Value)
            {
                dgvChiTiet.DataSource = null;
                return;
            }

            int maPN = Convert.ToInt32(giaTriMaPN);

            List<ChiTietPhieuNhapDTO> danhSach =
                bus.LayChiTietPhieuNhap(maPN);

            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = danhSach;

            if (dgvChiTiet.Columns.Count > 0)
            {
                dgvChiTiet.Columns["MaCTPN"].HeaderText = "Mã chi tiết";
                dgvChiTiet.Columns["MaPN"].Visible = false;
                dgvChiTiet.Columns["MaSP"].HeaderText = "Mã sản phẩm";
                dgvChiTiet.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                dgvChiTiet.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvChiTiet.Columns["DonGia"].HeaderText = "Đơn giá nhập";
                dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền";

                dgvChiTiet.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
        }

        private void BtnLamMoi_Click(object? sender, EventArgs e)
        {
            gioNhap.Clear();
            HienThiGioNhap();
            TaiDuLieuBanDau();
        }
    }
}
