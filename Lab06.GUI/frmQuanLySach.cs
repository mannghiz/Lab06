using Lab06.BUS;
using Lab06.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab06.GUI
{
    public partial class frmQuanLySach : Form
    {
        private readonly BookService _bookService = new BookService();
        private readonly CategoryService _categoryService = new CategoryService();
        private string _selectedAvatarPath = null;

        public frmQuanLySach()
        {
            InitializeComponent();
        }

        private void frmQuanLySach_Load(object sender, EventArgs e)
        {
            try
            {
                var categories = _categoryService.GetAllCategories();
                cmbTheLoai.DataSource = categories;
                cmbTheLoai.DisplayMember = "TenLoai";
                cmbTheLoai.ValueMember = "MaLoai";

                BindGrid();

                // Create Images folder if not exists
                string imagesDir = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(imagesDir))
                {
                    Directory.CreateDirectory(imagesDir);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindGrid()
        {
            var books = _bookService.GetAll();
            dgvSach.DataSource = books;
            
            // Grid Styling
            dgvSach.EnableHeadersVisualStyles = false;
            dgvSach.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvSach.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSach.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvSach.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
            dgvSach.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvSach.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvSach.RowHeadersVisible = false;

            if (dgvSach.Columns["LoaiSach"] != null) dgvSach.Columns["LoaiSach"].Visible = false;
             dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = row.Cells["colMaSach"].Value?.ToString(); // Using column names from Designer
                txtTenSach.Text = row.Cells["colTenSach"].Value?.ToString();
                txtNamXB.Text = row.Cells["colNamXB"].Value?.ToString();
                
                // For ComboBox, we need to match the ValueMember
                // Since the grid might show TenLoai, we need the underlying object or MaLoai
                // If we bound List<Sach>, the row.DataBoundItem is a Sach object
                if (row.DataBoundItem is Sach sach)
                {
                    cmbTheLoai.SelectedValue = sach.MaLoai;
                    
                    // Display Avatar
                    ShowAvatar(sach.Avatar);
                    txtMaSach.Enabled = false; // Disable ID edit on selection
                }
            }
        }

        private void ShowAvatar(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                picAvatar.Image = null;
                return;
            }

            string path = Path.Combine(Application.StartupPath, "Images", fileName);
            if (File.Exists(path))
            {
                picAvatar.Image = Image.FromFile(path);
                picAvatar.Tag = fileName; // Store current filename
            }
            else
            {
                picAvatar.Image = null;
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    picAvatar.Image = Image.FromFile(dlg.FileName);
                    _selectedAvatarPath = dlg.FileName;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                if (_bookService.FindById(txtMaSach.Text) != null)
                {
                    MessageBox.Show("Mã sách đã tồn tại!", "Thông báo");
                    return;
                }

                string avatarFileName = SaveAvatar(txtMaSach.Text);

                Sach s = new Sach
                {
                    MaSach = txtMaSach.Text,
                    TenSach = txtTenSach.Text,
                    NamXB = int.Parse(txtNamXB.Text),
                    MaLoai = (int)cmbTheLoai.SelectedValue,
                    Avatar = avatarFileName
                };

                _bookService.Add(s);
                MessageBox.Show("Thêm thành công!");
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
                if (!ValidateInput()) return;

                string avatarFileName = SaveAvatar(txtMaSach.Text);
                // If no new image selected, keep old one? 
                // SaveAvatar returns null if _selectedAvatarPath is null.
                // But we might want to keep existing avatar if not changed.
                // Let's modify SaveAvatar logic or handle passed avatar.
                
                // If _selectedAvatarPath is null, it means user didn't pick UP A NEW ONE.
                // We should check if there was an existing one.
                if (avatarFileName == null && picAvatar.Image != null && picAvatar.Tag != null)
                {
                    avatarFileName = picAvatar.Tag.ToString();
                }

                Sach s = new Sach
                {
                    MaSach = txtMaSach.Text,
                    TenSach = txtTenSach.Text,
                    NamXB = int.Parse(txtNamXB.Text),
                    MaLoai = (int)cmbTheLoai.SelectedValue,
                    Avatar = avatarFileName
                };

                _bookService.Update(s);
                MessageBox.Show("Cập nhật thành công!");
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
                string id = txtMaSach.Text;
                if (string.IsNullOrEmpty(id))
                {
                    MessageBox.Show("Vui lòng chọn sách để xóa!");
                    return;
                }

                if (_bookService.FindById(id) == null)
                {
                    MessageBox.Show("Sách không tồn tại!");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _bookService.Delete(id);
                    MessageBox.Show("Xóa thành công!");
                    BindGrid();
                    ResetForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text;
            var results = _bookService.Search(keyword);
            dgvSach.DataSource = results;
        }
        
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Real-time search optional, uncomment to enable
             btnSearch_Click(sender, e);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV|*.csv", ValidateNames = true })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName))
                        {
                            // Write Header
                            string header = "";
                            foreach (DataGridViewColumn col in dgvSach.Columns)
                            {
                                if (col.Visible) header += col.HeaderText + ",";
                            }
                            sw.WriteLine(header.TrimEnd(','));

                            // Write Data
                            foreach (DataGridViewRow row in dgvSach.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    string line = "";
                                    foreach (DataGridViewColumn col in dgvSach.Columns)
                                    {
                                        if (col.Visible)
                                        {
                                            line += (row.Cells[col.Name].Value?.ToString() ?? "") + ",";
                                        }
                                    }
                                    sw.WriteLine(line.TrimEnd(','));
                                }
                            }
                        }
                        MessageBox.Show("Export thành công!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi export: " + ex.Message);
            }
            }


        private void btnImport_Click(object sender, EventArgs e)
        {
             try
            {
                using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "CSV|*.csv", ValidateNames = true })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        var lines = File.ReadAllLines(ofd.FileName);
                        if (lines.Length > 0)
                        {
                            // Skip header checking for simplicity or check if first line contains "Mã Sách"
                            // Format: MaSach,TenSach,NamXB,TenLoai
                            foreach (var line in lines)
                            {
                                var parts = line.Split(',');
                                if (parts.Length >= 3)
                                {
                                    string maSach = parts[0].Trim();
                                    string tenSach = parts[1].Trim();
                                    if (maSach == "Mã Sách") continue; // Header row

                                    int namXB = 0;
                                    int.TryParse(parts[2].Trim(), out namXB);
                                    
                                    // Verify if exists
                                    var existing = _bookService.FindById(maSach);
                                    if (existing == null)
                                    {
                                        Sach s = new Sach()
                                        {
                                            MaSach = maSach,
                                            TenSach = tenSach,
                                            NamXB = namXB,
                                            MaLoai = 1 // Default or find by name if extended
                                        };
                                        _bookService.Add(s);
                                    }
                                }
                            }
                            BindGrid();
                            MessageBox.Show("Import hoàn tất!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Import: " + ex.Message);
            }
        }

        private string SaveAvatar(string maSach)
        {
            if (string.IsNullOrEmpty(_selectedAvatarPath)) return null;

            string folder = Path.Combine(Application.StartupPath, "Images");
            string ext = Path.GetExtension(_selectedAvatarPath);
            string fileName = $"{maSach}{ext}";
            string destPath = Path.Combine(folder, fileName);

            File.Copy(_selectedAvatarPath, destPath, true);
            return fileName;
        }

        private bool ValidateInput()
        {
            if (txtMaSach.Text.Length != 6)
            {
                MessageBox.Show("Mã sách phải có 6 ký tự!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTenSach.Text))
            {
                MessageBox.Show("Tên sách không được để trống!");
                return false;
            }
            if (!int.TryParse(txtNamXB.Text, out _))
            {
                MessageBox.Show("Năm xuất bản phải là số!");
                return false;
            }
            return true;
        }

        private void ResetForm()
        {
            txtMaSach.Text = "";
            txtTenSach.Text = "";
            txtNamXB.Text = "";
            cmbTheLoai.SelectedIndex = 0;
            picAvatar.Image = null;
            picAvatar.Tag = null;
            _selectedAvatarPath = null;
            txtMaSach.Enabled = true;
        }



        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
