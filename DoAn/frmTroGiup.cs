using System;
using System.Linq;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmTroGiup : Form
    {
        // DataContext LINQ to SQL
        DataDataContext db = new DataDataContext();

        public frmTroGiup()
        {
            InitializeComponent();
        }

        private void frmTroGiup_Load(object sender, EventArgs e)
        {
            LoadTroGiup();
        }

        private void LoadTroGiup()
        {
            try
            {
                var listTroGiup = from tg in db.TroGiups
                                  select new
                                  {
                                      tg.MaTroGiup,
                                      tg.TieuDe,
                                      tg.NoiDung
                                  };

                dgvTroGiup.DataSource = listTroGiup.ToList();
                dgvTroGiup.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvTroGiup.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvTroGiup.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        private void dgvTroGiup_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvTroGiup.Rows.Count)
            {
                txtTieuDe.Text = dgvTroGiup.Rows[e.RowIndex].Cells["TieuDe"].Value.ToString();
                txtNoiDung.Text = dgvTroGiup.Rows[e.RowIndex].Cells["NoiDung"].Value.ToString();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (string.IsNullOrEmpty(keyword))
                {
                    LoadTroGiup();
                    return;
                }

                var listTroGiup = from tg in db.TroGiups
                                  where tg.TieuDe.Contains(keyword)
                                  select new
                                  {
                                      tg.MaTroGiup,
                                      tg.TieuDe,
                                      tg.NoiDung
                                  };

                dgvTroGiup.DataSource = listTroGiup.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
