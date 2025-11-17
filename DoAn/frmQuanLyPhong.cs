using System;
using System.Data;
using System.Data.Linq;
using System.Linq;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmQuanLyPhong : Form
    {
        int hang_chon = -1;
        DataDataContext db = new DataDataContext();

        public frmQuanLyPhong()
        {
            InitializeComponent();
        }

        private void frmQuanLyPhong_Load(object sender, EventArgs e)
        {
            LoadLoaiPhong();
            LoadQuanLyPhong();
            cbbTinhTrang.SelectedIndex = 0;
            dgvQuanLyPhong.ReadOnly = true;
        }

        // Load danh sách phòng vào DataGridView
        private void LoadQuanLyPhong()
        {
            var listPhong = from p in db.Phongs
                            join l in db.LoaiPhongs on p.MaLoai equals l.MaLoai
                            select new
                            {
                                p.MaPhong,
                                p.TenPhong,
                                l.TenLoai,
                                p.TinhTrang,
                                l.GhiChu
                            };

            dgvQuanLyPhong.DataSource = listPhong.ToList();
        }

        // Load danh sách loại phòng vào ComboBox
        private void LoadLoaiPhong()
        {
            var loaiPhong = db.LoaiPhongs.ToList();
            cbbLoaiPhong.DataSource = loaiPhong;
            cbbLoaiPhong.DisplayMember = "TenLoai";
            cbbLoaiPhong.ValueMember = "MaLoai";
            cbbLoaiPhong.DisplayMember = "GhiChu";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaPhong.Text) || string.IsNullOrWhiteSpace(txtTenPhong.Text))
                    throw new Exception("Mã phòng và tên phòng không được để trống!");

                // Kiểm tra trùng MaPhong
                var phongCheck = db.Phongs.SingleOrDefault(p => p.MaPhong == txtMaPhong.Text);
                if (phongCheck != null)
                    throw new Exception("Mã phòng đã tồn tại!");

                Phong newPhong = new Phong
                {
                    MaPhong = txtMaPhong.Text,
                    TenPhong = txtTenPhong.Text,
                    MaLoai = cbbLoaiPhong.SelectedValue.ToString(),
                    TinhTrang = cbbTinhTrang.Text
                };

                db.Phongs.InsertOnSubmit(newPhong);
                db.SubmitChanges();

                MessageBox.Show("Thêm thành công!", "Thông báo");

                txtMaPhong.Clear();
                txtTenPhong.Clear();
                cbbTinhTrang.SelectedIndex = 0;
                cbbLoaiPhong.SelectedIndex = 0;
                LoadQuanLyPhong();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void dgvQuanLyPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                hang_chon = e.RowIndex;
                if (hang_chon >= 0 && hang_chon < dgvQuanLyPhong.Rows.Count)
                {
                    txtMaPhong.Text = dgvQuanLyPhong.Rows[hang_chon].Cells["MaPhong"].Value.ToString();
                    txtTenPhong.Text = dgvQuanLyPhong.Rows[hang_chon].Cells["TenPhong"].Value.ToString();
                    cbbLoaiPhong.Text = dgvQuanLyPhong.Rows[hang_chon].Cells["TenLoai"].Value.ToString();
                    cbbTinhTrang.Text = dgvQuanLyPhong.Rows[hang_chon].Cells["TinhTrang"].Value.ToString();
                    cbbTinhTrang.Text = dgvQuanLyPhong.Rows[hang_chon].Cells["GhiChu"].Value.ToString();
                    txtMaPhong.Enabled = false;
                }
            }
            catch { }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn sửa không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    var phong = db.Phongs.SingleOrDefault(p => p.MaPhong == txtMaPhong.Text);
                    if (phong != null)
                    {
                        phong.TenPhong = txtTenPhong.Text;
                        phong.MaLoai = cbbLoaiPhong.SelectedValue.ToString();
                        phong.TinhTrang = cbbTinhTrang.Text;
                        db.SubmitChanges();

                        MessageBox.Show("Sửa thành công!", "Thông báo");

                        txtMaPhong.Clear();
                        txtTenPhong.Clear();
                        cbbTinhTrang.SelectedIndex = 0;
                        cbbLoaiPhong.SelectedIndex = 0;
                        txtMaPhong.Enabled = true;
                        LoadQuanLyPhong();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phòng để sửa!", "Thông báo");
                    }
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
                DialogResult result = MessageBox.Show("Bạn có chắc chắn xóa không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    var phong = db.Phongs.SingleOrDefault(p => p.MaPhong == txtMaPhong.Text);
                    if (phong != null)
                    {
                        db.Phongs.DeleteOnSubmit(phong);
                        db.SubmitChanges();

                        MessageBox.Show("Xóa thành công!", "Thông báo");

                        txtMaPhong.Clear();
                        txtTenPhong.Clear();
                        cbbTinhTrang.SelectedIndex = 0;
                        cbbLoaiPhong.SelectedIndex = 0;
                        txtMaPhong.Enabled = true;
                        LoadQuanLyPhong();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phòng để xóa!", "Thông báo");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTenPhong.Text))
                    throw new Exception("Tên phòng trống!");

                var phong = from p in db.Phongs
                            join l in db.LoaiPhongs on p.MaLoai equals l.MaLoai
                            where p.TenPhong == txtTenPhong.Text
                            select new
                            {
                                p.MaPhong,
                                p.TenPhong,
                                l.TenLoai,
                                p.TinhTrang
                            };

                dgvQuanLyPhong.DataSource = phong.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            LoadQuanLyPhong();
        }
    }
}
