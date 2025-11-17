using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmQuanLyHoaDon : Form
    {
        private DataDataContext db = new DataDataContext();

        public frmQuanLyHoaDon()
        {
            InitializeComponent();
        }

        private void frmQuanLyHoaDon_Load(object sender, EventArgs e)
        {
            LoadHoaDon();
        }

        private void LoadHoaDon()
        {
            var ds = from hd in db.v_HoaDonChiTiets // Sử dụng View mới
                     select new
                     {
                         hd.MaThanhToan,
                         hd.MaPhong,
                         hd.MaKhachHang,
                         TenKhachhang = hd.HoTenKhachHang, // HoTenKhachHang
                         hd.NgayLap,
                         hd.NguoiLap, // Đưa NgayLap, NguoiLap lên trước NgayVao (theo thứ tự hiển thị)
                         hd.NgayVao,
                         hd.NgayRa,
                         hd.GiaPhong,
                         hd.DatCoc,
                         hd.PhiDichVu,
                         Thu = hd.TongTienTruocCoc, // *** CỘT THU MỚI (Thu = GiaPhong + PhiDichVu) ***
                         ThanhTien = hd.TongTienSauCoc // Thành tiền thực tế phải trả
                     };

            dgvQuanLyHoaDon.DataSource = ds.ToList();

            // Thiết lập định dạng và tiêu đề cột
            dgvQuanLyHoaDon.Columns["MaThanhToan"].HeaderText = "Mã Thanh Toán";
            dgvQuanLyHoaDon.Columns["MaPhong"].HeaderText = "Mã Phòng";
            dgvQuanLyHoaDon.Columns["MaKhachHang"].HeaderText = "Mã Khách Hàng"; // Vẫn giữ MaKhachHang cho quản lý nội bộ
            dgvQuanLyHoaDon.Columns["TenKhachHang"].HeaderText = "Họ Tên Khách Hàng";
            dgvQuanLyHoaDon.Columns["NgayLap"].HeaderText = "Ngày Lập";
            dgvQuanLyHoaDon.Columns["NguoiLap"].HeaderText = "Người Lập";
            dgvQuanLyHoaDon.Columns["NgayVao"].HeaderText = "Ngày Vào";
            dgvQuanLyHoaDon.Columns["NgayRa"].HeaderText = "Ngày Ra";
            dgvQuanLyHoaDon.Columns["GiaPhong"].HeaderText = "Giá Phòng";
            dgvQuanLyHoaDon.Columns["DatCoc"].HeaderText = "Đặt Cọc";
            dgvQuanLyHoaDon.Columns["PhiDichVu"].HeaderText = "Phí Dịch Vụ";
            dgvQuanLyHoaDon.Columns["Thu"].HeaderText = "Thu"; // Cột này bây giờ là TỔNG TIỀN PHẢI THU (trước khi trừ cọc)
            dgvQuanLyHoaDon.Columns["ThanhTien"].HeaderText = "Thành Tiền"; // Cột này là TỔNG TIỀN PHẢI TRẢ (sau khi trừ cọc)

            // Định dạng ngày
            dgvQuanLyHoaDon.Columns["NgayVao"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvQuanLyHoaDon.Columns["NgayRa"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvQuanLyHoaDon.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy";

            // Định dạng tiền tệ
            dgvQuanLyHoaDon.Columns["GiaPhong"].DefaultCellStyle.Format = "#,##0";
            dgvQuanLyHoaDon.Columns["DatCoc"].DefaultCellStyle.Format = "#,##0";
            dgvQuanLyHoaDon.Columns["PhiDichVu"].DefaultCellStyle.Format = "#,##0";
            dgvQuanLyHoaDon.Columns["Thu"].DefaultCellStyle.Format = "#,##0";
            dgvQuanLyHoaDon.Columns["ThanhTien"].DefaultCellStyle.Format = "#,##0";
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string tenKhachHang = txtTenKH.Text.Trim();

                if (!string.IsNullOrWhiteSpace(tenKhachHang))
                {
                    // 2. TÌM KIẾM THEO TÊN KHÁCH HÀNG (Sử dụng View và các cột mới)
                    var dsTenKH = from hd in db.v_HoaDonChiTiets
                                  where hd.HoTenKhachHang.Contains(tenKhachHang)
                                  select new
                                  {
                                      hd.MaThanhToan,
                                      hd.MaPhong,
                                      hd.MaKhachHang,
                                      TenKhachHang=hd.HoTenKhachHang,
                                      hd.NgayLap,
                                      hd.NguoiLap,
                                      hd.NgayVao,
                                      hd.NgayRa,
                                      hd.GiaPhong,
                                      hd.DatCoc,
                                      hd.PhiDichVu,
                                      Thu = hd.TongTienTruocCoc,
                                      ThanhTien = hd.TongTienSauCoc
                                  };

                    var ketQua = dsTenKH.ToList();

                    if (!ketQua.Any())
                    {
                        MessageBox.Show($"Không tìm thấy hóa đơn nào cho khách hàng: {tenKhachHang}", "Thông báo");
                    }

                    dgvQuanLyHoaDon.DataSource = ketQua;
                }
                else // Tìm theo khoảng thời gian NgayLap
                {
                    DateTime tuNgay = dtpTu.Value.Date;
                    DateTime denNgay = dtpDen.Value.Date;

                    if (tuNgay > denNgay)
                    {
                        throw new Exception("Ngày Bắt Đầu không thể lớn hơn Ngày Kết Thúc!");
                    }

                    var dsNgay = from hd in db.v_HoaDonChiTiets
                                 where hd.NgayLap >= tuNgay && hd.NgayLap <= denNgay
                                 select new
                                 {
                                     hd.MaThanhToan,
                                     hd.MaPhong,
                                     hd.MaKhachHang,
                                     TenKhachHang = hd.HoTenKhachHang,
                                     hd.NgayLap,
                                     hd.NguoiLap,
                                     hd.NgayVao,
                                     hd.NgayRa,
                                     hd.GiaPhong,
                                     hd.DatCoc,
                                     hd.PhiDichVu,
                                     Thu = hd.TongTienTruocCoc,
                                     ThanhTien = hd.TongTienSauCoc
                                 };

                    dgvQuanLyHoaDon.DataSource = dsNgay.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"C:\Users\VTP\Desktop\DanhSachHoaDon.txt";
                using (TextWriter writer = new StreamWriter(path))
                {
                    writer.WriteLine("|-------------------- DANH SÁCH HÓA ĐƠN --------------------|");
                    writer.WriteLine("|MaTT | MaPhong | MaKH | TenKhachHang | NgayVao | NgayRa | DatCoc | Thu | ThanhTien | NgayLap | NguoiLap |");
                    writer.WriteLine("|------------------------------------------------------------|");

                    foreach (DataGridViewRow row in dgvQuanLyHoaDon.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string ngayVao = Convert.ToDateTime(row.Cells["NgayVao"].Value).ToString("yyyy/MM/dd");
                            string ngayRa = Convert.ToDateTime(row.Cells["NgayRa"].Value).ToString("yyyy/MM/dd");
                            string ngayLap = Convert.ToDateTime(row.Cells["NgayLap"].Value).ToString("yyyy/MM/dd");

                            writer.WriteLine(
                                $"{row.Cells["MaThanhToan"].Value}\t{row.Cells["MaPhong"].Value}\t{row.Cells["MaKhachHang"].Value}\t" +
                                $"{row.Cells["TenKhachHang"].Value}\t{ngayVao}\t{ngayRa}\t{row.Cells["DatCoc"].Value}\t" +
                                $"{row.Cells["Thu"].Value}\t{row.Cells["ThanhTien"].Value}\t{ngayLap}\t{row.Cells["NguoiLap"].Value}"
                            );
                        }
                    }
                }

                MessageBox.Show("Xuất danh sách hóa đơn thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất danh sách: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnTatCa_Click(object sender, EventArgs e)
        {
            LoadHoaDon();
        }

        private void dgvQuanLyHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
