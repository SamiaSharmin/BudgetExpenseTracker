using DAL.EF;
using DAL.EF.Models;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class CategoryRepo : IRepository<Category>,ICategoryFeature
    {
        BESContext db;
        public CategoryRepo(BESContext db)
        {
            this.db = db;
        }
        public bool Create(Category d)
        {
            db.Categories.Add(d);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.Categories.Remove(exobj);
            return db.SaveChanges() > 0;
        }

        public Category Get(int id)
        {
            return db.Categories.Find(id);
        }

        public List<Category> GetAll()
        {
            return db.Categories.ToList();
        }

        public bool Update(Category d)
        {
            var exobj = Get(d.Id);
            if (exobj == null) { return false; }
            db.Entry(exobj).CurrentValues.SetValues(d);
            return db.SaveChanges() > 0;
        }

        public List<Category> TopNCategoriesWithHighestExpense(int n)
        {
            var category = (from d in db.Categories.Include(ex => ex.Expenses)
                        orderby d.Expenses.Sum(e => e.Amount) descending
                        select d).Take(n).ToList();
            return category;
        }
        public Category CategoryWithLowestExpense()
        {
            var category = (from d in db.Categories.Include(ex => ex.Expenses)
                            orderby d.Expenses.Sum(e => e.Amount)
                            select d).FirstOrDefault();
            return category;
        }
    }
}
