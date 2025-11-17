using System;
using System.Data;
using System.Data.Linq;
using System.Data.Linq.SqlClient;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using System.Collections.Generic; // Cần thiết cho ReportViewer data source

namespace DoAn
{
    public partial class frmThanhToan : Form
    {
        string manhanvien = "";
        string tennhanvien = "";
        string diachi = "";
        string sodienthoai = "";
        string chucvu = "";
        string maphong = "";
        string loaiphong = "";
        string tenphong = "";
        string tenkhachhang = "";
        DateTime ngaylap = DateTime.Today;
        string makhachhang = "";
        string maphieuthue = "";
        DateTime ngayvao;
        DateTime ngayra;
        int songayo = 0;
        float dongia = 0;
        float datcoc = 0;
        float tongtien = 0;
        float tiendichvu = 0;
        float tienphong = 0;

        DataDataContext db = new DataDataContext();

        public frmThanhToan(NhanVien user)
        {
            InitializeComponent();
            this.manhanvien = user.MaNhanVien;
            this.tennhanvien = user.TenNhanVien;
            this.diachi = user.DiaChi;
            this.sodienthoai = user.SoDienThoai;
            this.chucvu = user.ChucVu;
        }
        private void LoadDataThuePhong()
        {
            using (var db = new DataDataContext())
            {
                var query = (from p in db.Phongs
                             join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                             // Cần tìm bản ghi ThuePhong đang "Đang thuê" (hoặc trạng thái hoạt động)
                             join tp in db.ThuePhongs.Where(t => t.TrangThai == "Đang thuê") on p.MaPhong equals tp.MaPhong
                             join kh in db.KhachHangs on tp.MaKhachHang equals kh.MaKhachHang
                             where p.TinhTrang == "Đang thuê" // Lọc các phòng đang thuê

                             select new
                             {
                                 // Đảm bảo có MaThue để sử dụng cho việc in và tính tiền dịch vụ
                                 MaThue = tp.MaThue,
                                 MaKH = kh.MaKhachHang,
                                 TenKhachHang = kh.TenKhachHang,
                                 MaPhong = p.MaPhong,
                                 TenPhong = p.TenPhong,
                                 LoaiPhong = lp.TenLoai,
                                 NgayVao = tp.NgayVao,
                                 NgayRa = tp.NgayRa,
                                 GiaPhong = lp.DonGia,
                                 DatCoc = tp.DatCoc,
                                 // Chỉ hiển thị số ngày và tiền phòng nếu NgayRa đã được cập nhật
                                 // Tốt hơn là tính toán số ngày thuê đến hiện tại
                                 SoNgay = (double)SqlMethods.DateDiffDay(tp.NgayVao, DateTime.Today) <= 0 ? 1 : (double)SqlMethods.DateDiffDay(tp.NgayVao, DateTime.Today),
                                 TongTienPhong = ((double)SqlMethods.DateDiffDay(tp.NgayVao, DateTime.Today) <= 0 ? 1 : (double)SqlMethods.DateDiffDay(tp.NgayVao, DateTime.Today)) * lp.DonGia
                             });

                // Gán dữ liệu vào DataGridView
                dgvPhongThue.DataSource = query.ToList();

            }
        }
        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            txtTenKH.ReadOnly = false;
            txtTenPhong.ReadOnly = false;
            // Lấy danh sách nhân viên từ database
            var dsNV = db.NhanViens
            .Select(nv => new
            {
                nv.MaNhanVien,
                nv.TenNhanVien
            })
            .ToList();
            // Gán vào ComboBox
            cboNguoiLap.DataSource = dsNV;
            cboNguoiLap.DisplayMember = "TenNhanVien"; // Hiển thị tên
            cboNguoiLap.ValueMember = "MaNhanVien";
            LoadDataThuePhong();

            // Chọn người lập là người dùng hiện tại
            cboNguoiLap.SelectedValue = this.manhanvien;
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string tenKH = txtTenKH.Text.Trim();
                string tenPhong = txtTenPhong.Text.Trim();

                // 🎯 FIX: Nếu cả hai ô rỗng, load lại toàn bộ danh sách đang thuê.
                if (string.IsNullOrEmpty(tenKH) && string.IsNullOrEmpty(tenPhong))
                {
                    LoadDataThuePhong();
                    return;
                }

                // Truy vấn cơ bản, sử dụng các tên cột đã được chuẩn hóa ở bước trước
                var query = from tp in db.ThuePhongs
                            join kh in db.KhachHangs on tp.MaKhachHang equals kh.MaKhachHang
                            join p in db.Phongs on tp.MaPhong equals p.MaPhong
                            join lp in db.LoaiPhongs on p.MaLoai equals lp.MaLoai
                            where tp.TrangThai == "Đang thuê" // Chỉ tìm các phiếu đang thuê
                            select new
                            {
                                MaThue = tp.MaThue,
                                MaKhachHang = kh.MaKhachHang,
                                TenKhachHang = kh.TenKhachHang,
                                MaPhong = p.MaPhong,
                                TenPhong = p.TenPhong,
                                LoaiPhong = lp.TenLoai,
                                DonGia = lp.DonGia,
                                DatCoc = tp.DatCoc,
                                NgayVao = tp.NgayVao,
                                NgayRa = tp.NgayRa,
                            };

                // Áp dụng lọc động
                // Dùng Contains() cho phép tìm kiếm gần đúng (nhập "an" tìm ra "Nguyễn Văn An")
                if (!string.IsNullOrEmpty(tenKH))
                    query = query.Where(x => x.TenKhachHang.Contains(tenKH));

                if (!string.IsNullOrEmpty(tenPhong))
                    query = query.Where(x => x.TenPhong.Contains(tenPhong));

                // Lấy danh sách kết quả
                var list = query.ToList();

                if (list == null || list.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả phù hợp.", "Thông báo");
                    dgvPhongThue.DataSource = null;
                    ClearDetailFields();
                    return;
                }

                // Hiển thị danh sách lên dgvPhongThue
                dgvPhongThue.DataSource = list;
                dgvPhongThue.AutoGenerateColumns = true;

                // Auto select nếu tìm thấy
                if (list.Count > 0)
                {
                    dgvPhongThue.Rows[0].Selected = true;
                    // Gọi thủ công để kích hoạt FillDetails (hoặc đảm bảo SelectionChanged được gọi)
                    FillDetailsFromSearchResult(list.First());
                }
                else
                {
                    ClearDetailFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Thông báo");
            }
        }

        // ** LOẠI BỎ PHƯƠNG THỨC btnInHoaDon_Click TRÙNG LẶP **

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvPhongThue.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một phòng đang thuê để tiến hành thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Sửa lỗi: Lấy MaPhong từ cột MaPhong trong DataGridView
            string maPhong = dgvPhongThue.SelectedRows[0].Cells["Phong"].Value.ToString();

            // Lấy Tên người lập (giả định là tên nhân viên hiện tại)
            string nguoiLap = this.tennhanvien;

            try
            {
                // 1. Tạo bản ghi ThanhToan và Lấy tổng tiền dịch vụ
                // Cập nhật NgayRa thành DateTime.Today trong TaoBanGhiThanhToan
                double tongTienDichVu = TaoBanGhiThanhToan(maPhong, nguoiLap);

                // 2. Cập nhật trạng thái phòng (ThuePhong -> Đã thanh toán, Phong -> Trống)
                CapNhatTrangThaiSauThanhToan(maPhong);

                // ----------------------------------------------------------------------
                // 3. Yêu cầu In Hóa Đơn
                // ----------------------------------------------------------------------

                // Hiển thị thông báo thành công và hỏi có muốn in hóa đơn không
                DialogResult result = MessageBox.Show(
                    $"Thanh toán cho phòng {maPhong} thành công! Tổng tiền dịch vụ: {tongTienDichVu:N0} VNĐ. \nBạn có muốn In Hóa Đơn ngay bây giờ không?",
                    "Thành công",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Gọi hàm In Hóa Đơn
                    InHoaDon(maPhong);
                }

                // 4. Tải lại DataGridView và làm sạch chi tiết
                LoadDataThuePhong();
                dgvDichVu.DataSource = null;
                ClearDetailFields(); // Xóa các trường chi tiết
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        // Phương thức giả định cho việc in hóa đơn
        private void InHoaDon(string maPhong)
        {
            var hoaDon = db.ThanhToans
                           .Where(tt => tt.MaPhong == maPhong)
                           .OrderByDescending(tt => tt.NgayLap)
                           .FirstOrDefault();

            if (hoaDon == null)
            {
                MessageBox.Show("Không tìm thấy thông tin hóa đơn vừa thanh toán để in.", "Lỗi In", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Tìm thông tin chi tiết dịch vụ (SuDungDichVu) theo MaThue của hóa đơn.
            int maThue = hoaDon.MaThue;

            var chiTietDichVu = (from sd in db.SuDungDichVus
                                 join dv in db.DichVus on sd.MaDichVu equals dv.MaDichVu
                                 where sd.MaThue == maThue
                                 select new
                                 {
                                     dv.TenDichVu,
                                     dv.LoaiDichVu,
                                     sd.SoLuong,
                                     sd.DonGia,
                                     ThanhTien = sd.SoLuong * sd.DonGia
                                 }).ToList();

            // 3. Chuẩn bị dữ liệu và in bằng ReportViewer
            try
            {
                /*MessageBox.Show($"Đang tiến hành tạo báo cáo/in hóa đơn cho Mã Thanh Toán: {hoaDon.MaThue}.\n" +
                                "Để in hóa đơn thực tế, bạn cần triển khai logic nạp dữ liệu (hoaDon, chiTietDichVu) vào ReportViewer.",
                                "Thông báo In", MessageBoxButtons.OK, MessageBoxIcon.Information);*/

                ReportDataSource rdsHoaDon = new ReportDataSource("DsHoaDonChung", new List<ThanhToan> { hoaDon }); // Bọc vào List nếu cần
                ReportDataSource rdsDichVu = new ReportDataSource("DsChiTietDichVu", chiTietDichVu);
                
                using (frmReportHoaDon f = new frmReportHoaDon()) 
                {
                   f.reportViewer1.LocalReport.DataSources.Clear();
                   f.reportViewer1.LocalReport.DataSources.Add(rdsHoaDon);
                   f.reportViewer1.LocalReport.DataSources.Add(rdsDichVu);
                   f.reportViewer1.LocalReport.ReportPath = "D:\\QuanLyKhachSan\\DoAn\\ReportHoaDon.rdlc";
                   f.reportViewer1.RefreshReport();
                   f.ShowDialog();
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình chuẩn bị in hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double TaoBanGhiThanhToan(string maPhong, string nguoiLap)
        {
            using (var db = new DataDataContext())
            {
                // 1. Lấy thông tin lần thuê hiện tại và thông tin khách hàng, loại phòng.
                var dataThue = (from t in db.ThuePhongs
                                join k in db.KhachHangs on t.MaKhachHang equals k.MaKhachHang
                                join lp in db.LoaiPhongs on t.Phong.MaLoai equals lp.MaLoai
                                where t.MaPhong == maPhong && t.TrangThai == "Đang thuê" // Điều kiện lọc lần thuê đang hoạt động
                                select new
                                {
                                    Thue = t,
                                    KhachHang = k,
                                    DonGiaPhong = lp.DonGia
                                }).FirstOrDefault();

                if (dataThue == null)
                {
                    throw new Exception("Lỗi: Không tìm thấy lần thuê đang hoạt động cho phòng này. Vui lòng kiểm tra lại trạng thái thuê phòng.");
                }

                var tp = dataThue.Thue;
                var kh = dataThue.KhachHang;

                // ----------------------------------------------------------------------
                // 2. Tính toán các giá trị tiền tệ
                // ----------------------------------------------------------------------

                // 2.1. Tính tiền phòng
                // Số ngày: Tính từ Ngày Vào đến ngày Thanh toán (DateTime.Today)
                double soNgay = (double)SqlMethods.DateDiffDay(tp.NgayVao, DateTime.Today);
                if (soNgay <= 0) soNgay = 1; // Đảm bảo tính tối thiểu 1 ngày thuê

                double tongTienPhong = soNgay * dataThue.DonGiaPhong;

                // 2.2. Tính tổng tiền dịch vụ (từ bảng SuDungDichVu)
                double tongTienDichVu = db.SuDungDichVus
                                             .Where(sd => sd.MaThue == tp.MaThue)
                                             .Sum(sd => (double?)(sd.SoLuong * sd.DonGia)) ?? 0;

                // 2.3. Tính tổng Thu và Thành Tiền
                double tongThu = tongTienPhong + tongTienDichVu;      // Tổng chi phí (Phòng + Dịch vụ)
                double thanhTienPhaiTra = tongThu - tp.DatCoc;        // Số tiền khách cần trả thêm (Tổng Thu - Đặt Cọc)

                // ----------------------------------------------------------------------
                // 3. Tạo đối tượng ThanhToan mới và Insert vào Database
                // ----------------------------------------------------------------------
                ThanhToan newThanhToan = new ThanhToan
                {
                    // Lấy từ ThuePhong và KhachHang
                    MaThue = tp.MaThue,
                    MaKhachHang = tp.MaKhachHang,
                    MaPhong = tp.MaPhong,
                    NgayVao = tp.NgayVao,

                    // Giá trị tại thời điểm thanh toán
                    NgayRa = DateTime.Today,      // Ngày kết thúc thuê/thanh toán
                    DatCoc = tp.DatCoc,

                    // Giá trị tính toán
                    Thu = tongThu,             // Tổng tiền trước khi trừ đặt cọc
                    ThanhTien = thanhTienPhaiTra, // Tổng tiền khách phải trả

                    // Thông tin người lập
                    NgayLap = DateTime.Now,
                    NguoiLap = nguoiLap,
                    TenKhachHang = kh.TenKhachHang
                };

                db.ThanhToans.InsertOnSubmit(newThanhToan);
                db.SubmitChanges();

                return tongTienDichVu; // Trả về tổng tiền dịch vụ (ví dụ)
            }
        }

        private void CapNhatTrangThaiSauThanhToan(string maPhong)
        {
            using (var db = new DataDataContext())
            {
                // Cập nhật ThuePhong
                var thuePhongHienTai = db.ThuePhongs
                                             .FirstOrDefault(t => t.MaPhong == maPhong && t.TrangThai == "Đang thuê");
                if (thuePhongHienTai != null)
                {
                    thuePhongHienTai.TrangThai = "Đã thanh toán";
                    thuePhongHienTai.NgayRa = DateTime.Today; // Cập nhật ngày ra chính xác
                }

                // Cập nhật Phong
                var phongCanCapNhat = db.Phongs.SingleOrDefault(p => p.MaPhong == maPhong);
                if (phongCanCapNhat != null)
                {
                    phongCanCapNhat.TinhTrang = "Trống";
                }

                db.SubmitChanges();
            }
        }
        private void btnHuyBo_Click(object sender, EventArgs e)

        {
            // Thêm logic hủy bỏ nếu cần
        }


        private void btnThoat_Click(object sender, EventArgs e)

        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                this.Close();
        }
        private void label12_Click(object sender, EventArgs e)

        {


        }


        private void textBox1_TextChanged(object sender, EventArgs e)

        {

        }
        private void groupBox1_Enter(object sender, EventArgs e)

        {

        }


        private void label1_Click(object sender, EventArgs e)

        {

        }
        private void txtTenKH_TextChanged(object sender, EventArgs e)
        {

        }

        

        private void FillDetailsFromSearchResult(dynamic thue)

        {
            try
            {
                // Các thuộc tính truy cập đã được chuẩn hóa (MaKhachHang, TenKhachHang, DonGia)
                makhachhang = thue.MaKH.ToString();
                tenkhachhang = thue.TenKhachHang;
                maphieuthue = thue.MaThue.ToString(); // Lấy MaThue từ kết quả truy vấn
                maphong = thue.MaPhong;
                datcoc = Convert.ToSingle(thue.DatCoc);
                dongia = Convert.ToSingle(thue.GiaPhong);
                ngayvao = thue.NgayVao;

                // Tính toán Ngày Ra là ngày hiện tại
                ngayra = DateTime.Today;

                tenphong = thue.TenPhong;
                loaiphong = thue.LoaiPhong;

                // tính
                TimeSpan soNgayTS = ngayra - ngayvao;
                songayo = soNgayTS.Days;

                // Thêm logic tính 1 ngày nếu thời gian thuê dưới 1 ngày (hoặc chỉ tính Days nếu làm tròn)
                if (songayo <= 0) songayo = 1;

                tienphong = dongia * songayo;
                // hiển thị
                txtTenKH.Text = tenkhachhang;
                txtTenPhong.Text = thue.TenPhong;
                dtNgayVao.Value = ngayvao;
                dtNgayRa.Value = ngayra; // Cập nhật hiển thị Ngày Ra

                // Load dịch vụ theo MaThue
                int maThue = int.Parse(maphieuthue);
                var dvQuery = from sddv in db.SuDungDichVus
                              join d in db.DichVus on sddv.MaDichVu equals d.MaDichVu
                              where sddv.MaThue == maThue
                              select new
                              {
                                  sddv.Ngay,
                                  d.TenDichVu,
                                  LoaiDichVu = d.LoaiDichVu,
                                  DonGia = (float)d.DonGia,
                                  sddv.SoLuong,
                                  TienDV = sddv.SoLuong * (float)d.DonGia
                              };
                var dvList = dvQuery.ToList();
                tiendichvu = dvList.Sum(x => x.TienDV);
                tongtien = tienphong + tiendichvu - datcoc;
                dgvDichVu.DataSource = dvList;

                // Cập nhật lblTongTien sau khi tính toán
                lblTongTien.Text = $"{tongtien:N0} VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load chi tiết: " + ex.Message);
            }

        }
        private void ClearDetailFields()

        {
            makhachhang = "";
            tenkhachhang = "";
            maphieuthue = "";
            maphong = "";
            datcoc = 0;
            dongia = 0;
            ngayvao = DateTime.Today;
            ngayra = DateTime.Today;
            songayo = 0;
            tienphong = 0;
            tiendichvu = 0;
            tongtien = 0;
            txtTenKH.Text = "";
            txtTenPhong.Text = "";
            dtNgayVao.Value = DateTime.Today;
            dtNgayRa.Value = DateTime.Today;
            dgvDichVu.DataSource = null;
            lblTongTien.Text = "0 VNĐ"; // Clear tổng tiền
        }

        private void dgvPhongThue_SelectionChanged(object sender, EventArgs e)
        {
            // Đảm bảo có dòng được chọn và không phải là header
            if (dgvPhongThue.SelectedRows.Count > 0)
            {
                var selectedRow = dgvPhongThue.SelectedRows[0];

                // Sửa lỗi: Lấy MaPhong từ cột MaPhong trong DataGridView
                string maPhong = selectedRow.Cells["Phong"].Value.ToString();

                // Gọi hàm tải danh sách dịch vụ
                LoadDichVuSuDung(maPhong, dgvDichVu);
                double tongTien = TinhTongTienPhaiTra(maPhong);

                // Định dạng số tiền: "N0" là định dạng số nguyên có dấu phẩy ngăn cách hàng nghìn
                lblTongTien.Text = $"{tongTien:N0} VNĐ";

                // Cập nhật các trường chi tiết
                FillDetailsFromSearchResult(dgvPhongThue.SelectedRows[0].DataBoundItem);
            }
            else
            {
                // Xóa dữ liệu khi không có dòng nào được chọn
                dgvDichVu.DataSource = null;
                lblTongTien.Text = "0 VNĐ";
                ClearDetailFields();
            }

        }

        private double TinhTongTienPhaiTra(string maPhong)
        {
            // Thay thế YourDataContext bằng tên DataContext thực tế của bạn
            using (var db = new DataDataContext())
            {
                // Lấy thông tin lần thuê hiện tại (ThuePhong) và đơn giá (LoaiPhong)
                var dataThue = (from t in db.ThuePhongs
                                join lp in db.LoaiPhongs on t.Phong.MaLoai equals lp.MaLoai
                                where t.MaPhong == maPhong && t.TrangThai == "Đang thuê"
                                select new
                                {
                                    Thue = t,
                                    DonGiaPhong = lp.DonGia
                                }).FirstOrDefault();

                if (dataThue == null)
                {
                    return 0; // Trả về 0 nếu không tìm thấy lần thuê đang hoạt động
                }

                var tp = dataThue.Thue;
                int maThue = tp.MaThue;

                // --- 1. Tính tiền phòng ---
                // Số ngày thuê: Tính từ Ngày Vào đến Ngày Hiện Tại (NgayRa giả định)
                double soNgay = (double)SqlMethods.DateDiffDay(tp.NgayVao, DateTime.Today);
                if (soNgay <= 0) soNgay = 1; // Tính tối thiểu 1 ngày

                double tongTienPhong = soNgay * dataThue.DonGiaPhong;

                // --- 2. Tính tổng tiền dịch vụ ---
                double tongTienDichVu = db.SuDungDichVus
                                             .Where(sd => sd.MaThue == maThue)
                                             // Sử dụng Sum với cast nullable để xử lý trường hợp không có bản ghi nào
                                             .Sum(sd => (double?)(sd.SoLuong * sd.DonGia)) ?? 0;

                // --- 3. Tính Tổng tiền phải trả ---
                double tongThu = tongTienPhong + tongTienDichVu;
                double thanhTienPhaiTra = tongThu - tp.DatCoc;

                return thanhTienPhaiTra;
            }
        }

        private void LoadDichVuSuDung(string maPhong, DataGridView dgvDanhSachDichVu)
        {
            using (var db = new DataDataContext())
            {
                // 1. Tìm MaThue hiện tại (đang "active") của phòng đó
                var thuePhongHienTai = db.ThuePhongs
                                             .FirstOrDefault(t => t.MaPhong == maPhong && t.TrangThai == "Đang thuê");

                if (thuePhongHienTai != null)
                {
                    int maThue = thuePhongHienTai.MaThue;

                    // 2. Truy vấn chi tiết dịch vụ dựa trên MaThue
                    var danhSachDichVu = (from sd in db.SuDungDichVus // Bảng Sử Dụng Dịch Vụ
                                          join dv in db.DichVus on sd.MaDichVu equals dv.MaDichVu // Bảng Dịch Vụ
                                          where sd.MaThue == maThue
                                          select new
                                          {
                                              // 1. Ngày
                                              Ngay = sd.Ngay,

                                              // 2. Tên Dịch Vụ
                                              TenDichVu = dv.TenDichVu,

                                              // 3. Loại Dịch Vụ
                                              LoaiDichVu = dv.LoaiDichVu,

                                              // 4. Giá dịch vụ (sử dụng DonGia từ bảng SuDungDichVu vì giá có thể thay đổi theo thời điểm sử dụng)
                                              GiaDichVu = sd.DonGia,

                                              // 5. Số Lượng
                                              SoLuong = sd.SoLuong,

                                              // 6. Tiền dịch vụ (Tính thành tiền)
                                              TienDichVu = sd.SoLuong * sd.DonGia
                                          }).ToList();

                    // Gán kết quả cho DataGridView dịch vụ
                    dgvDanhSachDichVu.DataSource = danhSachDichVu;

                }
                else
                {
                    dgvDanhSachDichVu.DataSource = null;
                }
            }
        }
    }

}