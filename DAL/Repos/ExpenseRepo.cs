using DAL.EF;
using DAL.EF.Models;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class ExpenseRepo : IRepository<Expense>,IExpenseFeature
    {
        BESContext db;
        public ExpenseRepo(BESContext db)
        {
            this.db = db;
        }
        public bool Create(Expense d)
        {
            db.Expenses.Add(d);
            return db.SaveChanges()>0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.Expenses.Remove(exobj);
            return db.SaveChanges()>0;
        }

        public Expense Get(int id)
        {
            return db.Expenses.Find(id);
        }

        public List<Expense> GetAll()
        {
            return db.Expenses.ToList();
        }

        public bool Update(Expense d)
        {
            var exobj=Get(d.Id);
            db.Entry(exobj).CurrentValues.SetValues(d);
            return db.SaveChanges()>0;
        }

        public List<Expense> GetByDate(DateTime date)
        {
            DateTime start = date.Date;
            DateTime end = start.AddDays(1); 
            var exp = (from d in db.Expenses
                        where d.ExpenseDate >= start && d.ExpenseDate < end
                       select d).ToList();
            return exp;
        }
        public List<Expense> GetByDateRange(DateTime from,DateTime to)
        {
            DateTime start = from.Date;
            DateTime end = to.Date.AddDays(1);
            var exp = (from d in db.Expenses
                       where d.ExpenseDate >= start && d.ExpenseDate < end
                       select d).ToList();
            return exp;
        }
        public decimal TotalExpenseByCategory(int id)
        {
            var total = db.Expenses.Where(e => e.CategoryId == id).Sum(e => e.Amount);
            return total;
        }
        public List<Expense> TotalExpenseOfMonth(int month, int year)
        {
            var list = db.Expenses.Where(e => e.ExpenseDate.Month == month && e.ExpenseDate.Year == year)
                        .ToList();
            return list;
        }
    }
}
