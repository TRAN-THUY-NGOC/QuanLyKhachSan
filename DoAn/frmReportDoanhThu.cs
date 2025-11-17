using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms; // Cần thêm tham chiếu (Reference)

namespace DoAn
{
    public partial class frmReportDoanhThu : Form
    {
        // Danh sách dữ liệu đã lọc
        private readonly IEnumerable<DoanhThuReportData> _dataSource;
        private readonly string _tieuDeBaoCao;

        // Constructor để nhận dữ liệu và tiêu đề
        public frmReportDoanhThu(IEnumerable<DoanhThuReportData> dataSource, string tieuDe)
        {
            InitializeComponent();
            _dataSource = dataSource;
            _tieuDeBaoCao = tieuDe;
        }

        // File: frmReportDoanhThu.cs

        private void frmReportDoanhThu_Load(object sender, System.EventArgs e)
        {
            // Đảm bảo ReportViewer được khởi tạo
            this.reportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local;

            // Thiết lập ReportEmbeddedResource trước khi thiết lập Tham số
            // THAY THẾ 'DoAn' BẰNG TÊN NAMESPACE CHÍNH XÁC CỦA BẠN.
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "DoAn.ReportDoanhThu.rdlc";

            // Xóa DataSources cũ (Vị trí này vẫn ổn)
            this.reportViewer1.LocalReport.DataSources.Clear();

            // Thiết lập Data Source
            ReportDataSource rds = new ReportDataSource();
            rds.Name = "dsDoanhThu";
            rds.Value = _dataSource;
            this.reportViewer1.LocalReport.DataSources.Add(rds);

            // Thiết lập Tham số (Chỉ có thể chạy sau khi ReportEmbeddedResource được gán)
            ReportParameter paramTieuDe = new ReportParameter("Param_TieuDeLoc", _tieuDeBaoCao);
            this.reportViewer1.LocalReport.SetParameters(paramTieuDe);

            // CHỈ CẦN GỌI 1 LẦN
            this.reportViewer1.RefreshReport();
        }
    }
}