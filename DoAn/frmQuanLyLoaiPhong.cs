using System;
using System.Linq;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmQuanLyLoaiPhong : Form
    {
        private DataDataContext db = new DataDataContext();
        private string selectedMaLoai = "";

        public frmQuanLyLoaiPhong()
        {
            InitializeComponent();
        }

        private void frmQuanLyLoaiPhong_Load(object sender, EventArgs e)
        {
            LoadLoaiPhong();
            dgvQuanLyLoaiPhong.ReadOnly = true;
        }

        private void LoadLoaiPhong()
        {
            var ds = from lp in db.LoaiPhongs
                     select new
                     {
                         lp.MaLoai,
                         lp.TenLoai,
                         lp.SoNguoiChuan,
                         lp.SoNguoiToiDa,
                         lp.DonGia,
                         lp.GhiChu
                     };

            dgvQuanLyLoaiPhong.DataSource = ds.ToList();
        }

        private void dgvQuanLyLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvQuanLyLoaiPhong.Rows.Count)
                {
                    var row = dgvQuanLyLoaiPhong.Rows[e.RowIndex];
                    selectedMaLoai = row.Cells["MaLoai"].Value.ToString();
                    txtMaLoai.Text = selectedMaLoai;
                    txtTenLoai.Text = row.Cells["TenLoai"].Value.ToString();
                    txtDonGia.Text = row.Cells["DonGia"].Value.ToString();
                    nudSoNguoiChuan.Value = Convert.ToInt32(row.Cells["SoNguoiChuan"].Value);
                    nudSoNguoiToiDa.Value = Convert.ToInt32(row.Cells["SoNguoiToiDa"].Value);
                    txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString();
                    txtMaLoai.ReadOnly = true;
                    btnThem.Enabled = false;
                }
            }
            catch
            {
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaLoai.Text)) throw new Exception("Mã Loại không được trống!");
                if (string.IsNullOrWhiteSpace(txtTenLoai.Text)) throw new Exception("Tên Loại không được trống!");
                if (!float.TryParse(txtDonGia.Text, out float dongia)) throw new Exception("Đơn Giá không hợp lệ");

                var lp = new LoaiPhong
                {
                    MaLoai = txtMaLoai.Text.Trim(),
                    TenLoai = txtTenLoai.Text.Trim(),
                    SoNguoiChuan = Convert.ToInt32(nudSoNguoiChuan.Value),
                    SoNguoiToiDa = Convert.ToInt32(nudSoNguoiToiDa.Value),
                    DonGia = dongia,
                    GhiChu = txtGhiChu.Text.Trim()
                };

                db.LoaiPhongs.InsertOnSubmit(lp);
                db.SubmitChanges();

                LoadLoaiPhong();
                ClearForm();
                MessageBox.Show("Thêm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông Báo");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(selectedMaLoai))
                    throw new Exception("Vui lòng chọn loại phòng!");

                var lp = db.LoaiPhongs.SingleOrDefault(l => l.MaLoai == selectedMaLoai);
                if (lp != null)
                {
                    if (string.IsNullOrWhiteSpace(txtTenLoai.Text)) throw new Exception("Tên Loại không được trống!");
                    if (!float.TryParse(txtDonGia.Text, out float dongia)) throw new Exception("Đơn Giá không hợp lệ");

                    DialogResult result = MessageBox.Show("Bạn có chắc chắn sửa không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        lp.TenLoai = txtTenLoai.Text.Trim();
                        lp.SoNguoiChuan = Convert.ToInt32(nudSoNguoiChuan.Value);
                        lp.SoNguoiToiDa = Convert.ToInt32(nudSoNguoiToiDa.Value);
                        lp.DonGia = dongia;
                        lp.GhiChu = txtGhiChu.Text.Trim();

                        db.SubmitChanges();
                        LoadLoaiPhong();
                        ClearForm();
                        MessageBox.Show("Sửa thành công!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông Báo");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(selectedMaLoai))
                    throw new Exception("Vui lòng chọn loại phòng!");

                var lp = db.LoaiPhongs.SingleOrDefault(l => l.MaLoai == selectedMaLoai);
                if (lp != null)
                {
                    DialogResult result = MessageBox.Show("Bạn có chắc chắn xóa không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        db.LoaiPhongs.DeleteOnSubmit(lp);
                        db.SubmitChanges();
                        LoadLoaiPhong();
                        ClearForm();
                        MessageBox.Show("Xóa thành công!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông Báo");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void ClearForm()
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            txtDonGia.Clear();
            nudSoNguoiChuan.Value = 1;
            nudSoNguoiToiDa.Value = 1;
            txtGhiChu.Clear();
            selectedMaLoai = "";
            txtMaLoai.ReadOnly = false;
            btnThem.Enabled = true;
        }
    }
}
