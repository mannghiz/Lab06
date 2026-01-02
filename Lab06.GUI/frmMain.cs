using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab06.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void thoatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void quanLySachToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLySach f = new frmQuanLySach();
            f.MdiParent = this;
            f.Show(); 
        }

        private void quanLyTheLoaiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyTheLoai f = new frmQuanLyTheLoai();
            f.MdiParent = this;
            f.Show();
        }

        private void thongKeSachToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmThongKe f = new frmThongKe();
            f.MdiParent = this;
            f.Show();
        }
    }
}
