using Lab06.BUS;
using Lab06.DAL;
using System;
using System.Windows.Forms;

namespace Lab06.GUI
{
    public partial class frmQuanLyTheLoai : Form
    {
        private readonly CategoryService _catService = new CategoryService();

        public frmQuanLyTheLoai()
        {
            InitializeComponent();
        }

        private void frmQuanLyTheLoai_Load(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void BindGrid()
        {
            dgvTheLoai.DataSource = _catService.GetAllCategories();
            dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvTheLoai.Columns["Saches"] != null) dgvTheLoai.Columns["Saches"].Visible = false;
        }

        private void dgvTheLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvTheLoai.Rows[e.RowIndex];
                txtMaLoai.Text = row.Cells["MaLoai"].Value.ToString();
                txtTenLoai.Text = row.Cells["TenLoai"].Value.ToString();
                txtMaLoai.Enabled = false; 
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtTenLoai.Text)) return;

                LoaiSach ls = new LoaiSach
                {
                    TenLoai = txtTenLoai.Text
                };
                // Note: MaLoai is Identity? If not, user needs to input.
                // Assuming MaLoai is Identity (int). But wait, user's input `txtMaLoai` exists. 
                // Let's check DAL Model. 
                // Checking previous code... MaLoai is int. 
                // If it's identity, we don't set it. If not, we parse txtMaLoai.
                // USUALLY int PKs are identities in these labs. 
                // However, I added txtMaLoai. I'll TryParse it if not empty, or ignore if identity.
                // Let's assume Identity for now, but if I need to set it:
                if (int.TryParse(txtMaLoai.Text, out int id))
                {
                    ls.MaLoai = id; 
                }

                _catService.Add(ls);
                BindGrid();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaLoai.Text, out int id)) return;
                
                LoaiSach ls = new LoaiSach
                {
                    MaLoai = id,
                    TenLoai = txtTenLoai.Text
                };
                _catService.Update(ls);
                BindGrid();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaLoai.Text, out int id)) return;

                if (MessageBox.Show("Xóa thể loại này?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _catService.Delete(id);
                    BindGrid();
                    ResetForm();
                }
            }
            catch (Exception ex)
            {
                 MessageBox.Show("Không thể xóa thể loại đang có sách!");
            }
        }

        private void ResetForm()
        {
            txtMaLoai.Text = "";
            txtTenLoai.Text = "";
            txtMaLoai.Enabled = true;
        }
    }
}
