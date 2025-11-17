using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmThuePhong : Form
    {
        int mathue = -1;
        string loaiLichHienTai = string.Empty; // Chứa "Thue" hoặc "Dat"
        int hang_chon = -1;
        //DataDataContext db = new DataDataContext();

        public frmThuePhong()
        {
            InitializeComponent();
        }

        private void frmThuePhong_Load(object sender, EventArgs e)
        {
            KiemTraVaCapNhatTinhTrangPhong();
            LoadThuePhong(DateTime.Today);
            KiemTraVaLoadPhongTrong();
        }

        // --- HÀM LOAD DỮ LIỆU ---

        private void LoadThuePhong(DateTime ngayXem)
        {
            using (DataDataContext db = new DataDataContext())
            {
                // Lấy tất cả lịch thuê/đặt (Giữ nguyên logic lọc ngày)
                var dsThueGoc = (from tp in db.ThuePhongs
                                 join p in db.Phongs on tp.MaPhong equals p.MaPhong
                                 join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                                 join k in db.KhachHangs on tp.MaKhachHang equals k.MaKhachHang
                                 where tp.NgayVao.Date <= ngayXem.Date && tp.NgayRa.Date > ngayXem.Date
                                 select new
                                 {
                                     MaKhachHang = k.MaKhachHang, // Dùng để Group
                                     IDLich = tp.MaThue,
                                     LoaiLich = "Thue",
                                     TenKhachHang = k.TenKhachHang,
                                     MaPhong = tp.MaPhong,
                                     NgayVao = tp.NgayVao,
                                     NgayRa = tp.NgayRa,
                                     DatCoc = tp.DatCoc,
                                     TinhTrang = "Đang thuê",
                                     GhiChu = lp.GhiChu
                                 }).ToList();

                var dsDatGoc = (from dp in db.DatPhongs
                                join p in db.Phongs on dp.MaPhong equals p.MaPhong
                                join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                                join k in db.KhachHangs on dp.MaKhachHang equals k.MaKhachHang
                                where dp.NgayVao.Date <= ngayXem.Date && dp.NgayRa.Date > ngayXem.Date
                                select new
                                {
                                    MaKhachHang = k.MaKhachHang, // Dùng để Group
                                    IDLich = dp.MaDatPhong,
                                    LoaiLich = "Dat",
                                    TenKhachHang = k.TenKhachHang,
                                    MaPhong = dp.MaPhong,
                                    NgayVao = dp.NgayVao,
                                    NgayRa = dp.NgayRa,
                                    DatCoc = dp.DatCoc,
                                    TinhTrang = "Đã đặt",
                                    GhiChu = lp.GhiChu
                                }).ToList();

                // Gộp 2 danh sách
                var dsTongGoc = dsThueGoc.Concat(dsDatGoc);

                // Gom nhóm theo Khách hàng
                var dsPhongDaGomNhom = dsTongGoc
                .GroupBy(x => x.MaKhachHang)
                .Select(group => new
                {
                    TenKhachHang = group.First().TenKhachHang,
                    MaKhachHangGroup = group.Key, // Giữ lại MaKhachHang để truy vấn ngược lại
                    // **GOM CÁC PHÒNG VÀ ID LỊCH LẠI**
                    MaPhong = string.Join(", ", group.Select(x => x.MaPhong)),
                    IDLichs = string.Join(",", group.Select(x => $"{x.IDLich}|{x.LoaiLich}")), // Gộp tất cả ID và Loại lịch

                    // Hiển thị thông tin lịch đầu tiên của nhóm
                    NgayVao = group.Min(x => x.NgayVao),
                    NgayRa = group.Max(x => x.NgayRa),
                    DatCoc = group.Sum(x => x.DatCoc),
                    TinhTrang = group.Count() > 1 ? "Nhiều phòng" : group.First().TinhTrang,
                    GhiChu = string.Join("; ", group.Select(x => x.GhiChu).Distinct())
                })
                .ToList();

                dgvDanhSachKhachHang.DataSource = dsPhongDaGomNhom;
                dgvDanhSachKhachHang.AutoGenerateColumns = false;
                if (dgvDanhSachKhachHang.Columns.Contains("IDLichs"))
                {
                    dgvDanhSachKhachHang.Columns["IDLichs"].Visible = false; // Ẩn trường IDLichs đã được gộp
                }
                if (dgvDanhSachKhachHang.Columns.Contains("MaKhachHangGroup"))
                {
                    dgvDanhSachKhachHang.Columns["MaKhachHangGroup"].Visible = false;
                }
            }
        }

        private void KiemTraVaCapNhatTinhTrangPhong()
        {
            using (DataDataContext db = new DataDataContext()) // Dùng DataContext mới
            {
                var dsPhongCanCapNhat = db.Phongs
                    .Where(p => p.TinhTrang == "Đang thuê" || p.TinhTrang == "Đã đặt")
                    .ToList();

                foreach (var phong in dsPhongCanCapNhat)
                {
                    // Kiểm tra trên DataContext mới
                    bool conLichThue = db.ThuePhongs.Any(t =>
                        t.MaPhong == phong.MaPhong &&
                        t.NgayRa > DateTime.Today
                    );
                    bool conLichDat = db.DatPhongs.Any(d =>
                        d.MaPhong == phong.MaPhong &&
                        d.NgayRa > DateTime.Today
                    );

                    if (!conLichThue && !conLichDat)
                    {
                        phong.TinhTrang = "Trống";
                    }
                    else if (conLichThue)
                    {
                        phong.TinhTrang = "Đang thuê";
                    }
                    else if (conLichDat)
                    {
                        phong.TinhTrang = "Đã đặt";
                    }
                }
                db.SubmitChanges(); // SubmitChanges chỉ ảnh hưởng đến DataContext cục bộ này
            }
        }

        private void LoadPhong(DateTime ngayVao, DateTime ngayRa)
        {
            using (DataDataContext db = new DataDataContext())
            {
                KiemTraVaCapNhatTinhTrangPhong();

                // 1. Tìm các phòng đang bận trong khoảng [ngayVao, ngayRa)
                var dsPhongBanMa = db.ThuePhongs
                    .Where(t => t.NgayRa > ngayVao && t.NgayVao < ngayRa)
                    .Select(t => t.MaPhong)
                    .Concat(db.DatPhongs
                        .Where(d => d.NgayRa > ngayVao && d.NgayVao < ngayRa)
                        .Select(d => d.MaPhong))
                    .Distinct()
                    .ToList();

                // 2. Truy vấn danh sách phòng
                var phongTrong = (from p in db.Phongs
                                  join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                                  select new
                                  {
                                      MaPhong = p.MaPhong,
                                      TenPhong = p.TenPhong,
                                      TenLoai = lp.TenLoai,
                                      TinhTrang = dsPhongBanMa.Contains(p.MaPhong) ?
                                                          "Đã bận/Đặt" :
                                                          "Trống",
                                      DonGia = lp.DonGia,
                                      GhiChu = lp.GhiChu
                                  })
                                  // CHỈ LỌC RA NHỮNG PHÒNG KHÔNG BẬN TRONG KHOẢNG NGÀY NÀY
                                  .Where(p => !dsPhongBanMa.Contains(p.MaPhong))
                                  .ToList();

                // 3. Hiển thị tất cả phòng
                dgvDanhSachPhong.DataSource = phongTrong;

                if (dgvDanhSachPhong.Columns.Contains("IDLich"))
                {
                    dgvDanhSachPhong.Columns["IDLich"].Visible = false;
                }
                if (dgvDanhSachPhong.Columns.Contains("LoaiLich"))
                {
                    dgvDanhSachPhong.Columns["LoaiLich"].Visible = false;
                }
            }
        }

        // --- XỬ LÝ SỰ KIỆN ---

        private void dtpNgayVao_ValueChanged(object sender, EventArgs e)
        {
            KiemTraVaLoadPhongTrong();
        }

        private void dtpNgayRa_ValueChanged(object sender, EventArgs e)
        {
            KiemTraVaLoadPhongTrong();
        }

        private void KiemTraVaLoadPhongTrong()
        {
            using (DataDataContext db = new DataDataContext())
            {
                DateTime ngayVao = dtpNgayVao.Value.Date;
                DateTime ngayRa = dtpNgayRa.Value.Date;

                if (ngayVao >= ngayRa)
                {
                    dtpNgayRa.Value = ngayVao.AddDays(1);
                    ngayRa = dtpNgayRa.Value.Date;
                }

                LoadPhong(ngayVao, ngayRa);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            using (DataDataContext db = new DataDataContext())
            {
                try
                {
                    dgvDanhSachKhachHang.AutoGenerateColumns = false;
                    string cmnd = txtSoCMND.Text.Trim();
                    string tenkh = txtHoTen.Text.Trim();
                    string sdt = txtSoDienThoai.Text.Trim();

                    if (string.IsNullOrEmpty(cmnd) && string.IsNullOrEmpty(tenkh) && string.IsNullOrEmpty(sdt))
                    {
                        throw new Exception("Vui lòng nhập CMND, Tên hoặc Số điện thoại để tìm kiếm!");
                    }

                    var danhSachKhachHang = db.KhachHangs.Where(kh =>
                        (!string.IsNullOrEmpty(cmnd) && kh.CMND == cmnd) ||
                        (!string.IsNullOrEmpty(tenkh) && kh.TenKhachHang.Contains(tenkh)) ||
                        (!string.IsNullOrEmpty(sdt) && kh.SoDienThoai == sdt)
                    ).ToList();

                    if (!danhSachKhachHang.Any())
                    {
                        dgvDanhSachKhachHang.DataSource = null;
                        throw new Exception("Không tìm thấy khách hàng nào khớp với thông tin đã nhập!");
                    }

                    List<int> maKhachHangList = danhSachKhachHang.Select(kh => kh.MaKhachHang).ToList();

                    // 3. TÌM KIẾM LỊCH THUÊ HIỆN TẠI/TƯƠNG LAI (ThuePhongs)
                    var dsThue = (from tp in db.ThuePhongs
                                  join p in db.Phongs on tp.MaPhong equals p.MaPhong
                                  join kh in db.KhachHangs on tp.MaKhachHang equals kh.MaKhachHang
                                  join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                                  where maKhachHangList.Contains(tp.MaKhachHang) && tp.NgayRa >= DateTime.Today
                                  select new
                                  {
                                      MaKhachHang = kh.MaKhachHang, // Thêm trường này để GroupBy chính xác
                                      IDLich = tp.MaThue,
                                      LoaiLich = "Thue",
                                      TenKhachHang = kh.TenKhachHang,
                                      MaPhong = tp.MaPhong,
                                      NgayVao = tp.NgayVao,
                                      NgayRa = tp.NgayRa,
                                      DatCoc = tp.DatCoc,
                                      TinhTrang = "Đang thuê",
                                      GhiChu = lp.GhiChu
                                  }).ToList();

                    // 4. TÌM KIẾM LỊCH ĐẶT TRƯỚC (DatPhongs)
                    var dsDat = (from dp in db.DatPhongs
                                 join p in db.Phongs on dp.MaPhong equals p.MaPhong
                                 join kh in db.KhachHangs on dp.MaKhachHang equals kh.MaKhachHang
                                 join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                                 where maKhachHangList.Contains(dp.MaKhachHang) && dp.NgayRa >= DateTime.Today
                                 select new
                                 {
                                     MaKhachHang = kh.MaKhachHang, // Thêm trường này để GroupBy chính xác
                                     IDLich = dp.MaDatPhong,
                                     LoaiLich = "Dat",
                                     TenKhachHang = kh.TenKhachHang,
                                     MaPhong = dp.MaPhong,
                                     NgayVao = dp.NgayVao,
                                     NgayRa = dp.NgayRa,
                                     DatCoc = dp.DatCoc,
                                     TinhTrang = "Đã đặt",
                                     GhiChu = lp.GhiChu
                                 }).ToList();

                    // 5. GỘP KẾT QUẢ VÀ HIỂN THỊ
                    var dsTongGoc = dsThue.Concat(dsDat);

                    var ketQuaTong = dsTongGoc
                        .GroupBy(x => x.MaKhachHang) // Group theo Mã khách hàng để chính xác
                        .Select(group => new
                        {
                            TenKhachHang = group.First().TenKhachHang,
                            MaKhachHangGroup = group.Key,
                            MaPhong = string.Join(", ", group.Select(x => x.MaPhong)),
                            IDLichs = string.Join(",", group.Select(x => $"{x.IDLich}|{x.LoaiLich}")),
                            NgayVao = group.Min(x => x.NgayVao),
                            NgayRa = group.Max(x => x.NgayRa),
                            DatCoc = group.Sum(x => x.DatCoc),
                            TinhTrang = group.Count() > 1 ? "Nhiều phòng" : group.First().TinhTrang,
                            GhiChu = string.Join("; ", group.Select(x => x.GhiChu).Distinct())
                        })
                        .ToList();

                    // 6. Xử lý hiển thị thông tin khách hàng lên TextBoxes
                    var khachDauTien = danhSachKhachHang.First();
                    txtHoTen.Text = khachDauTien.TenKhachHang;
                    txtDiaChi.Text = khachDauTien.DiaChi;
                    txtSoDienThoai.Text = khachDauTien.SoDienThoai;
                    if (string.IsNullOrEmpty(cmnd)) txtSoCMND.Text = khachDauTien.CMND;

                    if (ketQuaTong.Any())
                    {
                        dgvDanhSachKhachHang.DataSource = ketQuaTong;
                        txtMaPhong.Clear();
                        txtDatCoc.Text = "0";
                        MessageBox.Show($"Tìm thấy {ketQuaTong.Count} lịch thuê/đặt cho khách hàng!", "Thông báo");
                    }
                    else
                    {
                        dgvDanhSachKhachHang.DataSource = null;
                        txtMaPhong.Clear();
                        txtDatCoc.Text = "0";
                        dtpNgayVao.Value = DateTime.Today;
                        dtpNgayRa.Value = DateTime.Today.AddDays(1);

                        MessageBox.Show("Khách hàng này không có lịch thuê hoặc đặt phòng hiện tại/tương lai.", "Thông báo");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Thông báo");
                }
            }
        }

        private void dgvDanhSachKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            using (DataDataContext db = new DataDataContext())
            {
                try
                {
                    hang_chon = e.RowIndex;
                    mathue = -1;
                    loaiLichHienTai = string.Empty;
                    btnSua.Enabled = false;

                    if (hang_chon >= 0 && hang_chon < dgvDanhSachKhachHang.Rows.Count)
                    {
                        string idLichsValue = dgvDanhSachKhachHang.Rows[hang_chon].Cells["IDLichs"].Value?.ToString() ?? string.Empty;
                        int maKhachHang = (int)(dgvDanhSachKhachHang.Rows[hang_chon].Cells["MaKhachHangGroup"].Value ?? -1);

                        if (string.IsNullOrEmpty(idLichsValue) || maKhachHang == -1) return;

                        // Lấy MaPhong và thông tin khách hàng
                        string maPhongGop = dgvDanhSachKhachHang.Rows[hang_chon].Cells["MaPhong"].Value?.ToString() ?? string.Empty;
                        txtMaPhong.Text = maPhongGop;

                        var khachHang = db.KhachHangs.FirstOrDefault(k => k.MaKhachHang == maKhachHang);
                        if (khachHang != null)
                        {
                            txtHoTen.Text = khachHang.TenKhachHang;
                            txtDiaChi.Text = khachHang.DiaChi;
                            txtSoDienThoai.Text = khachHang.SoDienThoai;
                            txtSoCMND.Text = khachHang.CMND;
                        }

                        // Xử lý phiếu thuê/đặt đầu tiên trong chuỗi gộp để hiển thị thông tin
                        var lichDauTienStr = idLichsValue.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

                        if (!string.IsNullOrEmpty(lichDauTienStr))
                        {
                            string[] parts = lichDauTienStr.Split('|');
                            int idLich = int.Parse(parts[0]);
                            string loaiLich = parts[1];

                            mathue = idLich; // Lưu MaThue hoặc MaDatPhong
                            loaiLichHienTai = loaiLich; // Lưu loại lịch
                            btnSua.Enabled = true;

                            if (loaiLich.Equals("Thue", StringComparison.OrdinalIgnoreCase))
                            {
                                var tp = db.ThuePhongs.FirstOrDefault(t => t.MaThue == mathue);
                                if (tp != null)
                                {
                                    dtpNgayVao.Value = tp.NgayVao;
                                    dtpNgayRa.Value = tp.NgayRa;
                                    txtDatCoc.Text = tp.DatCoc.ToString();
                                }
                            }
                            else // loaiLich là "Dat"
                            {
                                var dp = db.DatPhongs.FirstOrDefault(d => d.MaDatPhong == idLich);
                                if (dp != null)
                                {
                                    dtpNgayVao.Value = dp.NgayVao;
                                    dtpNgayRa.Value = dp.NgayRa;
                                    txtDatCoc.Text = dp.DatCoc.ToString();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi khi lấy dữ liệu khách hàng: " + ex.Message, "Lỗi CellClick");
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            using (DataDataContext db = new DataDataContext())
            {
                txtDatCoc.Text = "0";
                txtDiaChi.Text = "";
                txtHoTen.Text = "";
                txtSoDienThoai.Text = "";
                txtMaPhong.Text = "";
                txtSoCMND.Text = "";
                dtpNgayVao.Value = DateTime.Today;
                dtpNgayRa.Value = DateTime.Today;
                mathue = -1;
                loaiLichHienTai = string.Empty;
                btnSua.Enabled = false;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            using (DataDataContext db = new DataDataContext())
            {
                if (MessageBox.Show("Bạn có muốn thoát không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    this.Close();
            }
        }

        // --- PHƯƠNG THỨC ĐƯỢC SỬA LỖI QUAN TRỌNG NHẤT ---
        private void btnThue_Click(object sender, EventArgs e)
        {
            // Bắt đầu khối 'using' để tạo một DataContext mới.
            using (DataDataContext db = new DataDataContext())
            {
                try
                {
                    // 1. KIỂM TRA DỮ LIỆU CƠ BẢN VÀ XỬ LÝ ĐẦU VÀO
                    if (string.IsNullOrWhiteSpace(txtMaPhong.Text) || string.IsNullOrWhiteSpace(txtSoCMND.Text))
                        throw new Exception("Vui lòng chọn phòng và nhập CMND!");

                    string tienCocText = txtDatCoc.Text.Replace(",", "").Replace(".", "").Trim();
                    double datCoc = 0;
                    if (!double.TryParse(tienCocText, out datCoc))
                    {
                        datCoc = 0;
                    }

                    DateTime ngayVao = dtpNgayVao.Value.Date;
                    DateTime ngayRa = dtpNgayRa.Value.Date;

                    List<string> maPhongList = txtMaPhong.Text
                        .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .ToList();

                    if (!maPhongList.Any())
                        throw new Exception("Vui lòng chọn ít nhất một phòng.");

                    // 2. TÌM HOẶC TẠO KHÁCH HÀNG
                    KhachHang khachHienTai = db.KhachHangs.FirstOrDefault(k => k.CMND == txtSoCMND.Text);
                    bool isNewKhach = false;

                    if (khachHienTai == null)
                    {
                        isNewKhach = true;
                        khachHienTai = new KhachHang
                        {
                            TenKhachHang = txtHoTen.Text,
                            CMND = txtSoCMND.Text,
                            DiaChi = txtDiaChi.Text,
                            SoDienThoai = txtSoDienThoai.Text
                        };
                        db.KhachHangs.InsertOnSubmit(khachHienTai);
                    }
                    else
                    {
                        // Cập nhật thông tin khách hàng nếu đã tồn tại
                        khachHienTai.TenKhachHang = txtHoTen.Text;
                        khachHienTai.DiaChi = txtDiaChi.Text;
                        khachHienTai.SoDienThoai = txtSoDienThoai.Text;
                    }

                    // GỌI SubmitChanges LẦN 1: Đảm bảo khách hàng được lưu và MaKhachHang được lấy
                    // Sử dụng db.GetChangeSet() để kiểm tra có thay đổi nào cần lưu không
                    if (isNewKhach || db.GetChangeSet().Updates.Any(u => u is KhachHang))
                    {
                        db.SubmitChanges();
                    }

                    // Kiểm tra MaKhachHang đã có chưa
                    if (khachHienTai.MaKhachHang <= 0)
                    {
                        throw new Exception("Không thể lấy Mã Khách hàng sau khi lưu!");
                    }
                    int maKhachHang = khachHienTai.MaKhachHang;
                    Phong phongCanThue = null;

                    // 3. LẶP QUA TỪNG PHÒNG ĐỂ XỬ LÝ THUÊ/NHẬN PHÒNG
                    foreach (string maPhong in maPhongList)
                    {
                        phongCanThue = db.Phongs.FirstOrDefault(p => p.MaPhong == maPhong);
                        if (phongCanThue == null)
                        {
                            throw new Exception($"Mã phòng {maPhong} không tồn tại.");
                        }

                        // TÌM LỊCH ĐẶT CỦA KHÁCH HÀNG NÀY (Để chuyển từ Đặt sang Thuê)
                        var datPhong = db.DatPhongs.FirstOrDefault(d =>
                            d.MaPhong == maPhong &&
                            d.MaKhachHang == khachHienTai.MaKhachHang &&
                            d.NgayVao.Date == ngayVao.Date
                        );

                        // Nếu có lịch đặt: Xóa lịch đặt
                        if (datPhong != null)
                        {
                            db.DatPhongs.DeleteOnSubmit(datPhong);
                            // Lệnh db.Refresh(RefreshMode.KeepChanges, db.DatPhongs) đã được loại bỏ.
                        }

                        // 4. TẠO PHIẾU THUÊ MỚI
                        ThuePhong tp = new ThuePhong
                        {
                            MaKhachHang = khachHienTai.MaKhachHang,
                            MaPhong = maPhong,
                            NgayVao = ngayVao,
                            NgayRa = ngayRa,
                            DatCoc = datCoc,
                            TrangThai = "Đang thuê"
                        };
                        db.ThuePhongs.InsertOnSubmit(tp);

                        // 5. CẬP NHẬT TÌNH TRẠNG PHÒNG
                        phongCanThue.TinhTrang = "Đang thuê";
                        // Lệnh db.Refresh(RefreshMode.KeepChanges, db.Phongs) đã được loại bỏ.
                    }

                    // 6. THỰC THI TẤT CẢ THAY ĐỔI (ThuePhong Insert, Phong Update, DatPhong Delete)
                    db.SubmitChanges();

                    MessageBox.Show($"Thuê thành công {maPhongList.Count} phòng!", "Thông báo");

                    // 7. TẢI LẠI DỮ LIỆU VÀ XÓA FORM
                    // Giữ lại các hàm làm mới dữ liệu của bạn
                    KiemTraVaCapNhatTinhTrangPhong();
                    LoadThuePhong(DateTime.Today);
                    KiemTraVaLoadPhongTrong();
                    btnClear_Click(null, null);
                }
                catch (ChangeConflictException cce)
                {
                    MessageBox.Show("Xung đột dữ liệu đã xảy ra! Hệ thống đang cố gắng giải quyết.", "Cảnh báo Xung đột", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    // Lặp qua từng xung đột
                    foreach (ObjectChangeConflict conflict in db.ChangeConflicts)
                    {
                        // Chọn giữ lại các thay đổi của người dùng hiện tại
                        conflict.Resolve(RefreshMode.KeepCurrentValues);
                    }

                    // Cố gắng SubmitChanges() lần nữa
                    try
                    {
                        db.SubmitChanges();
                        MessageBox.Show("Đã giải quyết xung đột và thuê phòng thành công!", "Thành công");

                        // Tải lại dữ liệu
                        KiemTraVaCapNhatTinhTrangPhong();
                        LoadThuePhong(DateTime.Today);
                        KiemTraVaLoadPhongTrong();
                        btnClear_Click(null, null);
                    }
                    catch (Exception exAfterResolve)
                    {
                        // Nếu vẫn thất bại lần nữa, có thể là lỗi khóa chính hoặc ràng buộc khác.
                        MessageBox.Show("Lỗi nghiêm trọng sau khi giải quyết xung đột: " + exAfterResolve.Message, "Lỗi Database");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thuê phòng: " + ex.Message, "Thông báo");
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            using (DataDataContext db = new DataDataContext())
            {
                try
                {
                    if (mathue == -1 || string.IsNullOrEmpty(loaiLichHienTai))
                        throw new Exception("Chưa chọn phiếu thuê/đặt để sửa!");

                    if (MessageBox.Show($"Bạn có chắc chắn sửa lịch {loaiLichHienTai} này không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        string tienCocText = txtDatCoc.Text.Replace(",", "").Replace(".", "").Trim();
                        double datCoc = 0;
                        if (!double.TryParse(tienCocText, out datCoc))
                        {
                            throw new Exception("Tiền cọc không hợp lệ.");
                        }

                        string maPhongMoi = txtMaPhong.Text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).FirstOrDefault() ?? "";

                        int maKhachHang = -1;

                        // 1. CẬP NHẬT LỊCH THUÊ/ĐẶT
                        if (loaiLichHienTai.Equals("Thue", StringComparison.OrdinalIgnoreCase))
                        {
                            var tp = db.ThuePhongs.First(t => t.MaThue == mathue);
                            tp.MaPhong = maPhongMoi;
                            tp.NgayVao = dtpNgayVao.Value;
                            tp.NgayRa = dtpNgayRa.Value;
                            tp.DatCoc = datCoc;
                            maKhachHang = tp.MaKhachHang;
                        }
                        else if (loaiLichHienTai.Equals("Dat", StringComparison.OrdinalIgnoreCase))
                        {
                            var dp = db.DatPhongs.First(d => d.MaDatPhong == mathue);
                            dp.MaPhong = maPhongMoi;
                            dp.NgayVao = dtpNgayVao.Value;
                            dp.NgayRa = dtpNgayRa.Value;
                            dp.DatCoc = datCoc;
                            maKhachHang = dp.MaKhachHang;
                        }
                        else
                        {
                            throw new Exception("Loại lịch không hợp lệ để sửa.");
                        }

                        // 2. CẬP NHẬT KHÁCH HÀNG (Áp dụng chung)
                        if (maKhachHang != -1)
                        {
                            var kh = db.KhachHangs.First(k => k.MaKhachHang == maKhachHang);
                            kh.TenKhachHang = txtHoTen.Text;
                            kh.CMND = txtSoCMND.Text;
                            kh.DiaChi = txtDiaChi.Text;
                            kh.SoDienThoai = txtSoDienThoai.Text;
                        }

                        // 3. THỰC THI VÀ LOAD LẠI
                        db.SubmitChanges();
                        LoadThuePhong(DateTime.Today);

                        btnSua.Enabled = false;
                        btnClear_Click(null, null);
                        MessageBox.Show("Sửa thành công!", "Thông báo");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Thông báo");
                }
            }
        }

        private void dgvDanhSachPhong_SelectionChanged(object sender, EventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            if (dgv == null) return;

            if (dgv.SelectedRows.Count > 0)
            {
                List<string> maPhongList = new List<string>();

                foreach (DataGridViewRow row in dgv.SelectedRows)
                {
                    if (!row.IsNewRow && row.Cells["MaPhong"].Value != null)
                    {
                        maPhongList.Add(row.Cells["MaPhong"].Value.ToString());
                    }
                }
                txtMaPhong.Text = string.Join(", ", maPhongList);
            }
            else
            {
                txtMaPhong.Clear();
            }
        }

        private void dgvDanhSachKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnTimKiemPhong_Click(object sender, EventArgs e)
        {
            DateTime ngayChon = dtpTimKiem.Value.Date;
            //KiemTraVaCapNhatTinhTrangPhong();
            LoadThuePhong(ngayChon);

            DateTime ngayVaoTimKiem = ngayChon;
            DateTime ngayRaTimKiem = ngayChon.AddDays(1);

            LoadPhong(ngayVaoTimKiem, ngayRaTimKiem);
            dgvDanhSachKhachHang.AutoGenerateColumns = false;
            if (dgvDanhSachKhachHang.Columns.Contains("IDLichs"))
            {
                dgvDanhSachKhachHang.Columns["IDLichs"].Visible = false;
            }
            if (dgvDanhSachKhachHang.Columns.Contains("MaKhachHangGroup"))
            {
                dgvDanhSachKhachHang.Columns["MaKhachHangGroup"].Visible = false;
            }
        }
    }
}