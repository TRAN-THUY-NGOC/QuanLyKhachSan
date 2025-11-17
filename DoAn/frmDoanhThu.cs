using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic; // Cần thiết để dùng List<T>

namespace DoAn
{
    public partial class frmDoanhThu : Form
    {
        DataDataContext db = new DataDataContext();
        // 1. Thêm biến để lưu dữ liệu đã lọc cho báo cáo
        private List<DoanhThuReportData> _dataForReport;

        public frmDoanhThu()
        {
            InitializeComponent();
        }

        private void frmDoanhThu_Load(object sender, EventArgs e)
        {
            cboKieu.SelectedIndex = 0; // mặc định xem theo Ngày
            HienControl();
            LoadDoanhThu(); // Load dữ liệu mặc định
        }

        private void cboKieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienControl();
            LoadDoanhThu();
        }

        private void HienControl()
        {
            // Bỏ qua dòng: string kieu = cboKieu.SelectedItem.ToString(); vì không cần lọc theo kiểu nữa

            // 1. MẶC ĐỊNH HIỆN TẤT CẢ CÁC CONTROL

            // Hiển thị các control Lọc theo Ngày/Khoảng thời gian
            dtpFrom.Visible = true;
            lblFrom.Visible = true;
            dtpTo.Visible = true;
            lblTo.Visible = true;

            // Hiển thị các control Lọc theo Tháng
            numThang.Visible = true;
            lblThang.Visible = true;

            // Hiển thị các control Lọc theo Quý
            cboQuy.Visible = true;
            lblQuy.Visible = true;

            // Hiển thị control Lọc theo Năm
            lblNam.Visible = true;
            numNam.Visible = true;

            // LƯU Ý: Nếu các control này bị xếp chồng lên nhau
            // trong Designer (như ảnh), bạn cần sắp xếp lại vị trí 
            // của chúng trên Form để chúng không che khuất lẫn nhau.
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadDoanhThu();
        }

        private void LoadDoanhThu()
        {
            try
            {
                string kieu = cboKieu.SelectedItem.ToString();
                var data = db.v_HoaDonChiTiets.AsQueryable();

                // ------------------ PHẦN LỌC DỮ LIỆU ------------------
                // ... (Giữ nguyên logic lọc) ...
                if (kieu == "Ngày")
                {
                    DateTime from = dtpFrom.Value.Date;
                    DateTime to = dtpTo.Value.Date;
                    data = data.Where(x => x.NgayLap >= from && x.NgayLap <= to);
                }
                else if (kieu == "Tháng")
                {
                    int thang = (int)numThang.Value;
                    int nam = (int)numNam.Value;
                    data = data.Where(x => x.NgayLap.Month == thang && x.NgayLap.Year == nam);
                }
                else if (kieu == "Quý")
                {
                    int quy = int.Parse(cboQuy.SelectedItem.ToString());
                    int nam = (int)numNam.Value;
                    int monthFrom = (quy - 1) * 3 + 1;
                    int monthTo = monthFrom + 2;
                    data = data.Where(x => x.NgayLap.Year == nam &&
                                            x.NgayLap.Month >= monthFrom &&
                                            x.NgayLap.Month <= monthTo);
                }
                else if (kieu == "Năm")
                {
                    int nam = (int)numNam.Value;
                    data = data.Where(x => x.NgayLap.Year == nam);
                }

                // ------------------ PHẦN NHÓM VÀ TẠO DỮ LIỆU REPORT ------------------
                // Giải pháp triệt để:
                // 1. Ép kiểu từng cột thành double? (nullable double) trước khi Sum.
                // 2. Sử dụng ?? 0.0 để xử lý null (nếu không có bản ghi nào trong nhóm).
                _dataForReport = data
                    .GroupBy(g => g.NgayLap)
                    .Select(g => new DoanhThuReportData
                    {
                        Ngay = g.Key,
                        // Ép kiểu (double?) để kết quả Sum là double? (nullable)
                        TongDatCoc = (double)(g.Sum(x => (double?)x.DatCoc) ?? 0.0),
                        TongTienPhong = (double)(g.Sum(x => (double?)x.GiaPhong) ?? 0.0),
                        TongPhiDichVu = (double)(g.Sum(x => (double?)x.PhiDichVu) ?? 0.0),
                        DoanhThu = (double)(g.Sum(x => (double?)x.TongTienSauCoc) ?? 0.0)
                    })
                    .OrderBy(x => x.Ngay)
                    .ToList();

                // 3. Hiển thị lên DataGridView
                dgvDoanhThu.DataSource = _dataForReport;

                // ------------------ PHẦN FORMAT CỘT ------------------
                if (dgvDoanhThu.Columns.Count > 0)
                {
                    if (dgvDoanhThu.Columns.Contains("Ngay"))
                        dgvDoanhThu.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    if (dgvDoanhThu.Columns.Contains("TongDatCoc"))
                        dgvDoanhThu.Columns["TongDatCoc"].DefaultCellStyle.Format = "N0";
                    if (dgvDoanhThu.Columns.Contains("TongTienPhong"))
                        dgvDoanhThu.Columns["TongTienPhong"].DefaultCellStyle.Format = "N0";
                    if (dgvDoanhThu.Columns.Contains("TongPhiDichVu"))
                        dgvDoanhThu.Columns["TongPhiDichVu"].DefaultCellStyle.Format = "N0";
                    if (dgvDoanhThu.Columns.Contains("DoanhThu"))
                        dgvDoanhThu.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi Tải Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            // 4. Triển khai logic nút In
            if (_dataForReport == null || _dataForReport.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Tạo tiêu đề báo cáo dựa trên kiểu lọc
            string kieu = cboKieu.SelectedItem.ToString();
            string tieuDe = "BÁO CÁO DOANH THU ";

            if (kieu == "Ngày")
            {
                tieuDe += $"TỪ NGÀY {dtpFrom.Value.ToString("dd/MM/yyyy")} ĐẾN NGÀY {dtpTo.Value.ToString("dd/MM/yyyy")}";
            }
            else if (kieu == "Tháng")
            {
                tieuDe += $"THÁNG {numThang.Value} NĂM {numNam.Value}";
            }
            else if (kieu == "Quý")
            {
                tieuDe += $"QUÝ {cboQuy.SelectedItem.ToString()} NĂM {numNam.Value}";
            }
            else if (kieu == "Năm")
            {
                tieuDe += $"NĂM {numNam.Value}";
            }

            // Mở Form Report và truyền dữ liệu
            // Thay thế dòng code cũ bằng code này:
            frmReportDoanhThu report = new frmReportDoanhThu(_dataForReport, tieuDe);
            report.ShowDialog();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}