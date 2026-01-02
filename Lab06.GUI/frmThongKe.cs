using Lab06.BUS;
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
    public partial class frmThongKe : Form
    {
        private readonly BookService _bookService = new BookService();

        private readonly CategoryService _categoryService = new CategoryService();

        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                var books = _bookService.GetAll();
                var categories = _categoryService.GetAllCategories();

                // 1. Cards
                lblTotalBooks.Text = books.Count.ToString();
                lblTotalCategories.Text = categories.Count.ToString();

                // 2. Chart Years (Books per Year)
                var statsYear = books.GroupBy(s => s.NamXB)
                                     .Select(g => new { NamXB = g.Key, SoLuong = g.Count() })
                                     .OrderBy(x => x.NamXB)
                                     .ToList();

                chartYears.Series["Books"].Points.Clear();
                foreach (var item in statsYear)
                {
                    chartYears.Series["Books"].Points.AddXY(item.NamXB, item.SoLuong);
                }

                // 3. Chart Genres (Books per Category)
                // Need to join with Categories to get Names if LoaiSach is null
                var statsGenre = books.GroupBy(b => b.MaLoai)
                                      .Select(g => new 
                                      { 
                                          MaLoai = g.Key, 
                                          SoLuong = g.Count(),
                                          TenLoai = categories.FirstOrDefault(c => c.MaLoai == g.Key)?.TenLoai ?? "Unknown"
                                      })
                                      .ToList();

                chartGenres.Series["Genres"].Points.Clear();
                foreach (var item in statsGenre)
                {
                     chartGenres.Series["Genres"].Points.AddXY(item.TenLoai, item.SoLuong);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
