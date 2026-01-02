using System.Collections.Generic;
using System.Linq;
using Lab06.DAL;

namespace Lab06.BUS
{
    public class CategoryService
    {
        public List<LoaiSach> GetAllCategories()
        {
            using (var context = new QuanLySachContext())
            {
                return context.LoaiSaches.ToList();
            }
        }

        public LoaiSach FindById(int id)
        {
            using (var context = new QuanLySachContext())
            {
                return context.LoaiSaches.Find(id);
            }
        }

        public void Add(LoaiSach ls)
        {
             using (var context = new QuanLySachContext())
            {
                context.LoaiSaches.Add(ls);
                context.SaveChanges();
            }
        }

        public void Update(LoaiSach ls)
        {
            using (var context = new QuanLySachContext())
            {
                var existing = context.LoaiSaches.Find(ls.MaLoai);
                if (existing != null)
                {
                    existing.TenLoai = ls.TenLoai;
                    context.SaveChanges();
                }
            }
        }

        public void Delete(int id)
        {
            using (var context = new QuanLySachContext())
            {
                var existing = context.LoaiSaches.Find(id);
                if (existing != null)
                {
                    context.LoaiSaches.Remove(existing);
                    context.SaveChanges();
                }
            }
        }
    }
}