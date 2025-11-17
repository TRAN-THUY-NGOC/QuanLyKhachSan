using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Linq;
// Dòng này rất quan trọng: Import namespace gốc (DoAn) để truy cập các Entity Model 
// (LoaiDichVu, DichVu, ThuePhong, SuDungDichVu) được sinh ra từ Data.dbml
using DoAn;

namespace DoAn.Business
{
    // Giả sử DataContext của bạn có tên là DataDataContext
    public class DichVuBus
    {
        private DataDataContext db = new DataDataContext();
        // 1. Tải danh sách phòng đang thuê
        public List<dynamic> GetDanhSachPhongDangThue()
        {
            // Lấy các phiếu thuê chưa có ngày trả phòng (NgayRa == null)
            var activeThuePhong = db.ThuePhongs
                                    .Where(tp => tp.NgayRa == null);

            var list = from tp in activeThuePhong
                       join p in db.Phongs on tp.MaPhong equals p.MaPhong
                       select new
                       {
                           MaPhong = p.MaPhong,
                           TenPhong = p.TenPhong,
                           MaThue = tp.MaThue // <<< Quan trọng: Phải dùng MaThue để xử lý dịch vụ sau này
                       };

            return list.Distinct().ToList<dynamic>();
        }
        // 2. Lấy thông tin phiếu thuê đang hoạt động của phòng (để lấy MaThue, MaKhachHang)
        public ThuePhong GetThuePhongDangHoatDongByMaPhong(string maPhong)
        {
            var thuePhong = db.ThuePhongs
                              .Where(tp => tp.MaPhong == maPhong && tp.NgayRa == null)
                              .FirstOrDefault();
            return thuePhong;
        }

        // 2. Tải danh sách loại dịch vụ (Khắc phục ComboBox không hiển thị)
        public List<dynamic> GetDanhSachLoaiDichVu()
        {
            // Group theo cột LoaiDichVu (string) trong bảng DichVu
            var list = (from dv in db.DichVus
                        group dv by dv.LoaiDichVu into g
                        select new
                        {
                            // Dùng chính tên loại dịch vụ để gán cho cả ValueMember và DisplayMember
                            MaLoai = g.Key,
                            TenLoai = g.Key
                        });

            return list.ToList<dynamic>();
        }

        // 3. Tải danh sách dịch vụ theo loại (Khắc phục thừa cột LoaiDichVu)
        public List<dynamic> GetDichVuByLoai(string maLoai)
        {
            // Lọc theo LoaiDichVu (lúc này maLoai chính là tên loại dịch vụ)
            var query = from dv in db.DichVus
                        where dv.LoaiDichVu == maLoai
                        select new // <<< Dùng Anonymous Type để chỉ lấy 3 cột cần hiển thị
                        {
                            dv.MaDichVu,
                            dv.TenDichVu,
                            dv.DonGia
                            // KHÔNG BAO GỒM LoaiDichVu
                        };

            return query.ToList<dynamic>();
        }

        // 5. Lấy dịch vụ đã sử dụng của phiếu thuê
        // Trả về {MaSuDung, TenDichVu, SoLuong, DonGia, ThanhTien, Ngay}
        public List<dynamic> GetDichVuDaSuDungByMaThue(int maThue)
        {
            var query = from sddv in db.SuDungDichVus
                        join dv in db.DichVus on sddv.MaDichVu equals dv.MaDichVu
                        where sddv.MaThue == maThue
                        select new
                        {
                            sddv.MaSuDung,
                            dv.TenDichVu,
                            sddv.SoLuong,
                            DonGia = dv.DonGia,
                            ThanhTien = sddv.SoLuong * dv.DonGia, // Tính Thành Tiền
                            // Format ngày thành chuỗi để hiển thị
                            Ngay = sddv.Ngay.ToString("dd/MM/yyyy HH:mm")
                        };
            return query.ToList<dynamic>();
        }

        // 6. Thêm dịch vụ sử dụng
        public void ThemSuDungDichVu(int maThue, string maDichVu, int soLuong)
        {
            SuDungDichVu sddv = new SuDungDichVu
            {
                MaThue = maThue,
                MaDichVu = maDichVu,
                SoLuong = soLuong,
                Ngay = DateTime.Now
            };

            db.SuDungDichVus.InsertOnSubmit(sddv);
            db.SubmitChanges();
        }

        // 7. Xóa dịch vụ đã sử dụng
        public void XoaSuDungDichVu(int maSuDung)
        {
            SuDungDichVu sddv = db.SuDungDichVus.Where(s => s.MaSuDung == maSuDung).FirstOrDefault();
            if (sddv != null)
            {
                db.SuDungDichVus.DeleteOnSubmit(sddv);
                db.SubmitChanges();
            }
            else
            {
                throw new Exception("Không tìm thấy dịch vụ để xóa.");
            }
        }
    }
}