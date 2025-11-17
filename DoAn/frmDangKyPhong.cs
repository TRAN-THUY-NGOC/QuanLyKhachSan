using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Windows.Forms;
namespace DoAn
{
    public partial class frmDangKyPhong : Form
    {
        DataDataContext db = new DataDataContext();
        public frmDangKyPhong()
        {
            InitializeComponent();
        }
        private void frmDangKyPhong_Load(object sender, EventArgs e)
        {
            LoadDanhSachPhongTrong();
            LoadDanhSachPhongDangThue();

        }
        private void LoadDanhSachPhongTrong()
        {
            DateTime ngayVao = dtpNgayVao.Value.Date;
            DateTime ngayRa = dtpNgayRa.Value.Date;

            // Lấy tất cả phòng và loại phòng
            var queryPhong = from p in db.Phongs
                             join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                             select new
                             {
                                 p.MaPhong,
                                 p.TenPhong,
                                 lp.TenLoai,
                                 p.TinhTrang, // Giữ lại TinhTrang từ DB để tham chiếu
                                 lp.DonGia,
                                 lp.GhiChu
                             };

            // Lọc ra các phòng KHÔNG CÓ lịch trùng trong cả ThuePhongs và DatPhongs
            var phongTrong = queryPhong.Where(p =>
                                    // Kiểm tra KHÔNG có lịch thuê trùng
                                    !db.ThuePhongs.Any(t =>
                                        t.MaPhong == p.MaPhong &&
                                        t.NgayRa > ngayVao &&
                                        t.NgayVao < ngayRa) &&
                                    // Kiểm tra KHÔNG có lịch đặt trùng
                                    !db.DatPhongs.Any(d =>
                                        d.MaPhong == p.MaPhong &&
                                        d.NgayRa > ngayVao &&
                                        d.NgayVao < ngayRa)
                                    )
                                    .Select(p => new // Lựa chọn các cột cuối cùng
                                    {
                                        MaPhong = p.MaPhong,
                                        TenPhong = p.TenPhong,
                                        TenLoai = p.TenLoai,
                                        TrangThai = "Trống", // Gán trạng thái 'Trống' 
                                        DonGia = p.DonGia,
                                        GhiChu = p.GhiChu
                                    });

            dgvPhongTrong.DataSource = phongTrong.ToList();
        }
        private void LoadDanhSachPhongDangThue()
        {
            // Lấy ngày hiện tại (chỉ phần ngày, bỏ phần giờ)
            DateTime homNay = DateTime.Today;
            // Khởi tạo DbContext chỉ một lần (bạn đã có db global, nhưng nếu dùng local thì dùng DataDataContext db = new DataDataContext();)
            // dgvPhongThue.AutoGenerateColumns = false; // Giữ lại nếu cần thiết
            // Lấy phòng đã thuê (ThuePhongs): Lọc những lịch thuê ĐANG TRONG khoảng thời gian hôm nay
            var dsThue = from tp in db.ThuePhongs
                         join p in db.Phongs on tp.MaPhong equals p.MaPhong
                         join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                         // ĐIỀU KIỆN LỌC THEO NGÀY HIỆN TẠI: Ngày vào <= Hôm nay VÀ Ngày ra > Hôm nay
                         // Giả sử ngày ra là ngày trả phòng, nên cần Ngày ra > Hôm nay (hoặc >= nếu ngày ra cũng được tính)
                         where tp.NgayVao <= homNay && tp.NgayRa > homNay
                         select new
                         {
                             MaPhong = tp.MaPhong,
                             TenPhong = p.TenPhong,
                             LoaiPhong = lp.TenLoai,
                             NgayVao = tp.NgayVao,
                             NgayRa = tp.NgayRa,
                             DatCoc = tp.DatCoc,
                             TinhTrang = "Đang thuê", // Ghi rõ trạng thái
                             GhiChu = lp.GhiChu
                         };
            // Lấy phòng đã đặt (DatPhongs): Lọc những lịch đặt ĐANG TRONG khoảng thời gian hôm nay
            var dsDat = from dp in db.DatPhongs
                        join p in db.Phongs on dp.MaPhong equals p.MaPhong
                        join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                        // ĐIỀU KIỆN LỌC THEO NGÀY HIỆN TẠI: Ngày vào <= Hôm nay VÀ Ngày ra > Hôm nay
                        where dp.NgayVao <= homNay && dp.NgayRa > homNay
                        select new
                        {
                            MaPhong = dp.MaPhong,
                            TenPhong = p.TenPhong,
                            LoaiPhong = lp.TenLoai,
                            NgayVao = dp.NgayVao,
                            NgayRa = dp.NgayRa,
                            DatCoc = dp.DatCoc,
                            TinhTrang = "Đã đặt", // Ghi rõ trạng thái
                            GhiChu = lp.GhiChu

                        };
            var dsPhong = dsThue.ToList().Concat(dsDat.ToList()).ToList();
            dgvPhongThue.DataSource = dsPhong;
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DateTime ngayChon = dtTimkiem.Value.Date; // ngày tìm kiếm

            // Lấy tất cả phòng theo loại (hoặc tất cả nếu chưa chọn loại)
            var queryPhong = from p in db.Phongs
                             join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                             select new
                             {
                                 p.MaPhong,
                                 p.TenPhong,
                                 lp.TenLoai,
                                 p.TinhTrang, // Giữ lại TinhTrang từ DB để tham chiếu
                                 lp.DonGia,
                                 lp.GhiChu
                             };

            // Phòng trống: không có trong DatPhong lẫn ThuePhong tại NGÀY CHỌN
            var phongTrong = queryPhong
                .Where(p => !db.DatPhongs.Any(d => d.MaPhong == p.MaPhong &&
                                                   d.NgayVao <= ngayChon && d.NgayRa > ngayChon) // Dùng NgayRa > NgayChon
                         && !db.ThuePhongs.Any(t => t.MaPhong == p.MaPhong &&
                                                   t.NgayVao <= ngayChon && t.NgayRa > ngayChon)) // Dùng NgayRa > NgayChon
                .Select(p => new
                {
                    p.MaPhong,
                    p.TenPhong,
                    p.TenLoai,
                    TrangThai = "Trống", // <== CHỈNH SỬA: Luôn gán là "Trống" vì nó đã qua bộ lọc trống lịch
                    p.DonGia,
                    p.GhiChu
                }).ToList();

            // Phòng đã đặt hoặc đã thuê: có trong ít nhất 1 bảng tại NGÀY CHỌN
            var phongDaDat = queryPhong
                .Where(p => db.DatPhongs.Any(d => d.MaPhong == p.MaPhong &&
                                                  d.NgayVao <= ngayChon && d.NgayRa > ngayChon)
                         || db.ThuePhongs.Any(t => t.MaPhong == p.MaPhong &&
                                                  t.NgayVao <= ngayChon && t.NgayRa > ngayChon))
                .Select(p => new
                {
                    p.MaPhong,
                    p.TenPhong,
                    LoaiPhong = p.TenLoai,
                    // (Giữ nguyên logic lấy NgayVao/NgayRa/DatCoc... và TinhTrang/GhiChu)
                    NgayVao = db.ThuePhongs.Where(t => t.MaPhong == p.MaPhong && t.NgayVao <= ngayChon && t.NgayRa > ngayChon)
                                           .Select(t => (DateTime?)t.NgayVao)
                                           .FirstOrDefault()
                            ?? db.DatPhongs.Where(d => d.MaPhong == p.MaPhong && d.NgayVao <= ngayChon && d.NgayRa > ngayChon)
                                           .Select(d => (DateTime?)d.NgayVao)
                                           .FirstOrDefault(),
                    NgayRa = db.ThuePhongs.Where(t => t.MaPhong == p.MaPhong && t.NgayVao <= ngayChon && t.NgayRa > ngayChon)
                                          .Select(t => (DateTime?)t.NgayRa)
                                          .FirstOrDefault()
                           ?? db.DatPhongs.Where(d => d.MaPhong == p.MaPhong && d.NgayVao <= ngayChon && d.NgayRa > ngayChon)
                                          .Select(d => (DateTime?)d.NgayRa)
                                          .FirstOrDefault(),
                    DatCoc = db.ThuePhongs.Where(t => t.MaPhong == p.MaPhong && t.NgayVao <= ngayChon && t.NgayRa > ngayChon)
                                          .Select(t => (Double?)t.DatCoc)
                                          .FirstOrDefault()
                           ?? db.DatPhongs.Where(d => d.MaPhong == p.MaPhong && d.NgayVao <= ngayChon && d.NgayRa > ngayChon)
                                          .Select(d => (Double?)d.DatCoc)
                                          .FirstOrDefault(),
                    TinhTrang = p.TinhTrang, // Giữ TinhTrang từ DB để hiển thị trạng thái DB
                    p.GhiChu
                }).ToList();

            dgvPhongTrong.DataSource = phongTrong;
            dgvPhongThue.DataSource = phongDaDat;
        }
        private void btnDangKy_Click_1(object sender, EventArgs e)

        {
            try

            {
                // 1. KIỂM TRA DỮ LIỆU ĐẦU VÀO CẦN THIẾT
                if (txtDiaChi.Text == "" || txtHoVaTen.Text == "" ||
                    txtMaPhong.Text == "" || txtSoCMND.Text == "" ||
                    txtSoDienThoai.Text == "")
                {
                    throw new Exception("Chưa điền đầy đủ thông tin khách hàng và Mã phòng!");
                }
                string tienCocText = txtTiencoc.Text.Replace(",", "").Replace(".", "").Trim();
                double tienDatCoc = 0; // Giá trị mặc định
                // Cố gắng chuyển đổi chuỗi đã loại bỏ dấu phẩy/chấm sang kiểu double
                if (string.IsNullOrEmpty(tienCocText) || !double.TryParse(tienCocText, out tienDatCoc))
                {
                    // Nếu không thể chuyển đổi (ví dụ người dùng nhập chữ), có thể báo lỗi hoặc gán DatCoc = 0
                    // Ở đây tôi gán mặc định là 0 nếu không hợp lệ
                    tienDatCoc = 0;
                }
                // Lấy danh sách các Mã phòng từ textbox (ngăn cách bằng dấu phẩy)
                List<string> maPhongList = txtMaPhong.Text
                    .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .ToList();
                if (!maPhongList.Any())
                {
                    throw new Exception("Vui lòng chọn ít nhất một phòng.");
                }
                // Lấy thông tin ngày vào và ngày ra
                DateTime ngayVao = dtpNgayVao.Value.Date;
                DateTime ngayRa = dtpNgayRa.Value.Date;
                DateTime ngayDat = DateTime.Now.Date;
                double tiencoc = Convert.ToDouble(txtTiencoc.Text.ToString());
                // 2. THÊM KHÁCH HÀNG MỚI (và lấy Mã Khách hàng)
                // Lưu ý: Logic này luôn tạo Khách hàng mới, bạn nên cân nhắc tìm khách hàng đã tồn tại trước.
                var kh = new KhachHang
                {
                    TenKhachHang = txtHoVaTen.Text,
                    CMND = txtSoCMND.Text,
                    DiaChi = txtDiaChi.Text,
                    SoDienThoai = txtSoDienThoai.Text
                };
                db.KhachHangs.InsertOnSubmit(kh);
                db.SubmitChanges();
                int maKhachHangMoi = kh.MaKhachHang;
                // 3. LẶP QUA TỪNG PHÒNG ĐỂ ĐẶT VÀ CẬP NHẬT TÌNH TRẠNG PHÒNG

                foreach (string maPhong in maPhongList)
                {
                    // 3.1. Tạo Phiếu Đặt Phòng
                    var datPhong = new DatPhong
                    {
                        MaKhachHang = maKhachHangMoi,
                        MaPhong = maPhong,
                        NgayDat = ngayDat,
                        NgayVao = ngayVao,
                        NgayRa = ngayRa,
                        DatCoc = tienDatCoc, // <== Giả định tiền đặt cọc là 0 nếu bạn chưa có ô input
                        TrangThai = "Đặt trước" // <== Cần khớp với CHECK Constraint của bạn
                    };
                    db.DatPhongs.InsertOnSubmit(datPhong);
                    var phong = db.Phongs.FirstOrDefault(p => p.MaPhong == maPhong);
                    if (phong != null)
                    {
                        phong.TinhTrang = "Đã đặt"; // Hoặc "Đặt trước", phải khớp với CSDL
                    }
                }
                db.SubmitChanges();
                MessageBox.Show($"Đặt thành công {maPhongList.Count} phòng!", "Thông báo");
                txtDiaChi.Clear();
                txtHoVaTen.Clear();
                txtMaPhong.Clear();
                txtSoCMND.Clear();
                txtSoDienThoai.Clear();
                txtTiencoc.Clear();
                // Cập nhật lại danh sách phòng trống/phòng đang thuê trên DataGridView
                LoadDanhSachPhongTrong();
                LoadDanhSachPhongDangThue();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo lỗi");
            }
        }
        
        private void btnHuy_Click_1(object sender, EventArgs e)
        {
            txtDiaChi.Clear();
            txtHoVaTen.Clear();
            txtMaPhong.Clear();
            txtSoCMND.Clear();
            txtSoDienThoai.Clear();
            dtpNgayRa.Value = DateTime.Today;
            dtpNgayVao.Value = DateTime.Today;
        }
        private void btnThoat_Click_1(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private void LoadPhongTheoKhachHang(string tenKH)

        {
            var listPhongDaDat = from tp in db.ThuePhongs   // hoặc DatPhongs
                                 join kh in db.KhachHangs on tp.MaKhachHang equals kh.MaKhachHang
                                 join p in db.Phongs on tp.MaPhong equals p.MaPhong
                                 join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                                 where kh.TenKhachHang == tenKH
                                 select new
                                 {
                                     p.MaPhong,
                                     p.TenPhong,
                                     lp.TenLoai,
                                     p.TinhTrang,
                                     lp.DonGia,
                                     lp.GhiChu
                                 };
            dgvPhongThue.DataSource = listPhongDaDat.ToList();

        }
        private void dtpNgayVao_ValueChanged(object sender, EventArgs e)

        {
            DateTime ngayVaoMoi = dtpNgayVao.Value.Date;
            // Nếu Ngày ra (checkout) đang ở trước Ngày vào (check-in), tự động đặt Ngày ra = Ngày vào + 1 ngày

            if (dtpNgayRa.Value.Date <= ngayVaoMoi)

            {
                dtpNgayRa.Value = ngayVaoMoi.AddDays(1);
            }
            // Tải lại danh sách phòng dựa trên khoảng thời gian mới (ngayVao và ngayRa)

            LoadDanhSachPhongTrong(); // Hàm này sẽ dùng dtpNgayVao và dtpNgayRa

            LoadPhongDaThueVaDat(ngayVaoMoi); // Chỉ lọc phòng ĐÃ ĐẶT HOẶC THUÊ có Ngày vào là ngày này

        }
        private void LoadPhongDaThueVaDat(DateTime ngayChon)

        {
            // 1. Lấy phòng đã thuê có ngày vào trùng với ngày được chọn
            var dsThue = from tp in db.ThuePhongs
                         join p in db.Phongs on tp.MaPhong equals p.MaPhong
                         join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                         // Lọc phòng có Ngày vào == ngày được chọn (hoặc <= nếu bạn muốn hiển thị các phòng Đang thuê)
                         where tp.NgayVao.Date == ngayChon.Date
                         select new

                         {
                             MaPhongThue = tp.MaPhong,
                             TenPhongThue = p.TenPhong,
                             TenLoaiThue = lp.TenLoai,
                             NgayVaoThue = tp.NgayVao,
                             NgayRaThue = tp.NgayRa,
                             TienDatCocThue = tp.DatCoc,
                             TrangThaiThue = "Đang thuê", // Ghi rõ trạng thái
                             GhiChuThue = lp.GhiChu

                         };

            // 2. Lấy phòng đã đặt có ngày vào trùng với ngày được chọn
            var dsDat = from dp in db.DatPhongs
                        join p in db.Phongs on dp.MaPhong equals p.MaPhong
                        join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                        // Lọc phòng có Ngày vào == ngày được chọn
                        where dp.NgayVao.Date == ngayChon.Date
                        select new
                        {
                            MaPhongThue = dp.MaPhong,
                            TenPhongThue = p.TenPhong,
                            TenLoaiThue = lp.TenLoai,
                            NgayVaoThue = dp.NgayVao,
                            NgayRaThue = dp.NgayRa,
                            TienDatCocThue = dp.DatCoc,
                            TrangThaiThue = "Đã đặt", // Ghi rõ trạng thái
                            GhiChuThue = lp.GhiChu
                        };
            // 3. Gộp 2 danh sách lại
            var dsPhong = dsThue.ToList().Concat(dsDat.ToList()).ToList();
            // 4. Hiển thị lên DataGridView
            dgvPhongThue.DataSource = dsPhong;
        }
        private void dgvTimKiemPhong_SelectionChanged(object sender, EventArgs e)

        {
            // Đảm bảo chỉ xử lý khi dgvPhongTrong đang được dùng (thay vì dgvTimKiemPhong)
            DataGridView dgv = sender as DataGridView;

            if (dgv == null) return;
            // Lấy tất cả các dòng đang được chọn
            if (dgv.SelectedRows.Count > 0)
            {
                List<string> maPhongList = new List<string>();
                // Lặp qua TẤT CẢ các dòng đã chọn
                foreach (DataGridViewRow row in dgv.SelectedRows)
                {
                    // Kiểm tra xem dòng có phải là dòng dữ liệu (không phải dòng header hay dòng trống)
                    if (!row.IsNewRow && row.Cells["MaPhong"].Value != null)
                    {
                        // Giả định tên cột chứa Mã phòng là "MaPhong" (đúng theo truy vấn LINQ của bạn)
                        maPhongList.Add(row.Cells["MaPhong"].Value.ToString());
                    }

                }
                // Gán chuỗi Mã phòng (ngăn cách bởi dấu phẩy và khoảng trắng) vào ô text
                txtMaPhong.Text = string.Join(", ", maPhongList);
            }
            else
            {
                // Nếu không có dòng nào được chọn, xóa nội dung
                txtMaPhong.Clear();
            }

        }
        private int GetOrCreateKhachHang(string tenKH, string sdt)
        {
            var kh = db.KhachHangs.FirstOrDefault(k => k.SoDienThoai == sdt);
            if (kh != null) return kh.MaKhachHang;
            KhachHang khMoi = new KhachHang
            {
                TenKhachHang = tenKH,
                SoDienThoai = sdt
            };
            db.KhachHangs.InsertOnSubmit(khMoi);
            db.SubmitChanges();
            return khMoi.MaKhachHang;
        }
        private bool IsPhongTrong(int maPhong, DateTime ngayDen, DateTime ngayDi)
        {
            return !db.DatPhongs.Any(pt => pt.MaPhong == maPhong.ToString() &&

                                            pt.NgayVao <= ngayDi &&

                                            pt.NgayRa >= ngayDen);

        }
        private void DatNhieuPhong(int maKH, DateTime ngayDen, DateTime ngayDi)
        {
            foreach (DataGridViewRow row in dgvPhongTrong.SelectedRows)
            {
                int maPhong = Convert.ToInt32(row.Cells["MaPhong"].Value);
                if (!IsPhongTrong(maPhong, ngayDen, ngayDi))
                {
                    MessageBox.Show($"Phòng {row.Cells["TenPhong"].Value} đã được đặt!");
                    continue;
                }
                DatPhong pt = new DatPhong
                {
                    MaKhachHang = maKH,
                    MaPhong = maPhong.ToString(),
                    NgayVao = ngayDen,
                    NgayRa = ngayDi,
                    NgayDat = DateTime.Now
                };
                db.DatPhongs.InsertOnSubmit(pt);
            }
            db.SubmitChanges();
            MessageBox.Show("Đặt phòng thành công!");
        }
        private void txtTiencoc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Chặn ký tự không phải số
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }

}