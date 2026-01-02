using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab06.DAL;
using System.Data.Entity;

namespace Lab06.BUS
{
    public class BookService
    {
        public List<Sach> GetAll()
        {
            using (var context = new QuanLySachContext())
            {
                return context.Saches.Include("LoaiSach").ToList();
            }
        }

        public Sach FindById(string bookId)
        {
            using (var context = new QuanLySachContext())
            {
                return context.Saches.FirstOrDefault(p => p.MaSach == bookId);
            }
        }

        public void Add(Sach s)
        {
            using (var context = new QuanLySachContext())
            {
                context.Saches.Add(s);
                context.SaveChanges();
            }
        }

        public void Update(Sach s)
        {
            using (var context = new QuanLySachContext())
            {
                var existing = context.Saches.FirstOrDefault(p => p.MaSach == s.MaSach);
                if (existing != null)
                {
                    existing.TenSach = s.TenSach;
                    existing.NamXB = s.NamXB;
                    existing.MaLoai = s.MaLoai;
                    existing.Avatar = s.Avatar;
                    context.SaveChanges();
                }
            }
        }

        public void Delete(string bookId)
        {
            using (var context = new QuanLySachContext())
            {
                var existing = context.Saches.FirstOrDefault(p => p.MaSach == bookId);
                if (existing != null)
                {
                    context.Saches.Remove(existing);
                    context.SaveChanges();
                }
            }
        }

        public List<Sach> Search(string keyword)
        {
            using (var context = new QuanLySachContext())
            {
                return context.Saches.Include("LoaiSach").ToList()
                    .Where(s => s.MaSach.ToLower().Contains(keyword.ToLower()) ||
                                s.TenSach.ToLower().Contains(keyword.ToLower()) ||
                                s.NamXB.ToString().Contains(keyword))
                    .ToList();
            }
        }
    }
}
