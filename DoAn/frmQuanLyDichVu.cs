using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmQuanLyDichVu : Form
    {
        private int hang_chon = -1;
        private DataDataContext db = new DataDataContext();

        public frmQuanLyDichVu()
        {
            InitializeComponent();
        }

        // Load danh sách dịch vụ
        private void loadDichVu()
        {
            var ds = from dv in db.DichVus
                     select new
                     {
                         dv.MaDichVu,
                         dv.LoaiDichVu,
                         dv.TenDichVu,
                         dv.DonGia
                     };
            dgvDichVu.DataSource = ds.ToList();
        }

        private void frmQuanLyDichVu_Load(object sender, EventArgs e)
        {
            loadDichVu();
            dgvDichVu.ReadOnly = true;
            if (cbbLoaiDichVu.Items.Count > 0)
                cbbLoaiDichVu.SelectedIndex = 0;
        }

        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                hang_chon = e.RowIndex;
                if (hang_chon >= 0 && hang_chon < dgvDichVu.Rows.Count)
                {
                    txtMaDichVu.Text = dgvDichVu.Rows[hang_chon].Cells["MaDichVu"].Value.ToString();
                    cbbLoaiDichVu.Text = dgvDichVu.Rows[hang_chon].Cells["LoaiDichVu"].Value.ToString();
                    txtTenDichVu.Text = dgvDichVu.Rows[hang_chon].Cells["TenDichVu"].Value.ToString();
                    txtDonGia.Text = dgvDichVu.Rows[hang_chon].Cells["DonGia"].Value.ToString();
                    txtMaDichVu.ReadOnly = true;
                }
            }
            catch { }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaDichVu.Text) ||
                    string.IsNullOrWhiteSpace(txtTenDichVu.Text) ||
                    string.IsNullOrWhiteSpace(txtDonGia.Text) ||
                    string.IsNullOrWhiteSpace(cbbLoaiDichVu.Text))
                {
                    throw new Exception("Không được để trống!");
                }

                if (!float.TryParse(txtDonGia.Text.Trim(), out float dongia))
                    throw new Exception("Đơn giá phải là số!");

                // Kiểm tra mã dịch vụ đã tồn tại chưa
                var existing = db.DichVus.SingleOrDefault(d => d.MaDichVu == txtMaDichVu.Text.Trim());
                if (existing != null)
                {
                    throw new Exception("Mã dịch vụ đã tồn tại!");
                }

                DichVu dvMoi = new DichVu()
                {
                    MaDichVu = txtMaDichVu.Text.Trim(),
                    LoaiDichVu = cbbLoaiDichVu.Text.Trim(),
                    TenDichVu = txtTenDichVu.Text.Trim(),
                    DonGia = dongia
                };
                db.DichVus.InsertOnSubmit(dvMoi);
                db.SubmitChanges();

                loadDichVu();
                ClearInputs();
                MessageBox.Show("Thêm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaDichVu.Text) ||
                    string.IsNullOrWhiteSpace(txtTenDichVu.Text) ||
                    string.IsNullOrWhiteSpace(txtDonGia.Text) ||
                    string.IsNullOrWhiteSpace(cbbLoaiDichVu.Text))
                {
                    throw new Exception("Không được để trống!");
                }

                if (!float.TryParse(txtDonGia.Text.Trim(), out float dongia))
                    throw new Exception("Đơn giá phải là số!");

                var dv = db.DichVus.SingleOrDefault(d => d.MaDichVu == txtMaDichVu.Text.Trim());
                if (dv != null)
                {
                    dv.LoaiDichVu = cbbLoaiDichVu.Text.Trim();
                    dv.TenDichVu = txtTenDichVu.Text.Trim();
                    dv.DonGia = dongia;

                    db.SubmitChanges();
                    loadDichVu();
                    ClearInputs();
                    MessageBox.Show("Sửa thành công!");
                }
                else
                {
                    throw new Exception("Không tìm thấy dịch vụ để sửa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaDichVu.Text))
                    throw new Exception("Vui lòng chọn dịch vụ để xóa!");

                DialogResult result = MessageBox.Show("Bạn có chắc chắn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    var dv = db.DichVus.SingleOrDefault(d => d.MaDichVu == txtMaDichVu.Text.Trim());
                    if (dv != null)
                    {
                        db.DichVus.DeleteOnSubmit(dv);
                        db.SubmitChanges();
                        loadDichVu();
                        ClearInputs();
                        MessageBox.Show("Xóa thành công!");
                    }
                    else
                    {
                        throw new Exception("Không tìm thấy dịch vụ để xóa!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnXuatDSDV_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"C:\Users\VTP\Desktop\DanhSachDichVu.txt";
                using (TextWriter writer = new StreamWriter(path))
                {
                    writer.WriteLine("-------------------Danh Sách Dịch Vụ-------------------");
                    writer.WriteLine("|Mã DV  |Loại Dịch Vụ    |Tên Dịch Vụ             |  Đơn giá  |");
                    foreach (var dv in db.DichVus)
                    {
                        writer.WriteLine($"{dv.MaDichVu}\t{dv.LoaiDichVu}\t{dv.TenDichVu}\t{dv.DonGia}");
                    }
                }
                MessageBox.Show("Xuất danh sách dịch vụ thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất danh sách: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void ClearInputs()
        {
            txtMaDichVu.ReadOnly = false;
            txtMaDichVu.Text = "";
            txtTenDichVu.Text = "";
            txtDonGia.Text = "";
            if (cbbLoaiDichVu.Items.Count > 0)
                cbbLoaiDichVu.SelectedIndex = 0;
            hang_chon = -1;
        }
    }
}
