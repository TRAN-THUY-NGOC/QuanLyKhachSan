using System;

namespace DoAn
{
    public class DoanhThuReportData
    {
        public DateTime Ngay { get; set; }
        // Sử dụng double để khớp với kiểu dữ liệu số trong ReportViewer (FLOAT)
        public double TongDatCoc { get; set; }
        public double TongTienPhong { get; set; }
        public double TongPhiDichVu { get; set; }
        public double DoanhThu { get; set; }
    }
}