using DAL.EF;
using DAL.EF.Models;
using DAL.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class BudgetRepo : IRepository<Budget> , IBudgetFeature
    {
        BESContext db;
        public BudgetRepo(BESContext db)
        {
            this.db = db;
        }

        public bool Create(Budget d)
        {
            db.Budgets.Add(d);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.Budgets.Remove(exobj);
            return db.SaveChanges() > 0;
        }

        public Budget Get(int id)
        {
            return db.Budgets.Find(id);
        }

        public List<Budget> GetAll()
        {
            return db.Budgets.ToList();
        }

        public bool Update(Budget d)
        {
            var exobj = Get(d.Id);
            db.Entry(exobj).CurrentValues.SetValues(d);
            return db.SaveChanges() > 0;
        }
        public string BudgetRecommendation(int month,int year)
        {
            var budget = db.Budgets.FirstOrDefault(b => b.Month == month && b.Year == year);
            if(budget == null) { return "No budget set"; }

            DateTime start = new DateTime(year, month, 1);
            DateTime end = start.AddMonths(1);

            var TotalExpense = db.Expenses
                               .Where(e => e.ExpenseDate >= start && e.ExpenseDate < end)
                               .Sum(e => e.Amount);
            decimal WarningLimit = budget.LimitedAmount * (decimal)0.8;

            if (TotalExpense >  budget.LimitedAmount) 
            {
                return "Exceeded monthly budget.";
            }
            if (TotalExpense > WarningLimit)
            {
                return "Very close to exceed budget.";
            }
            return "Within the budget.";

        }
        public decimal RemainingBudget(int month,int year)
        {
            var budget = db.Budgets.FirstOrDefault(b => b.Month == month && b.Year == year);
            if (budget == null) { return 0; }

            DateTime start = new DateTime(year, month, 1);
            DateTime end = start.AddMonths(1);

            var TotalExpense = db.Expenses
                               .Where(e => e.ExpenseDate >= start && e.ExpenseDate < end)
                               .Sum(e => e.Amount);
            var remainingAmount = budget.LimitedAmount - TotalExpense;
            return remainingAmount;

        }

        public decimal DailyBudgetSuggestion(int month, int year) 
        {
            var budget = db.Budgets.FirstOrDefault(b=>b.Month == month && b.Year == year);
            if (budget == null) { return 0; }
            var TotalExpense = db.Expenses
                               .Where(e => e.ExpenseDate.Month == month && e.ExpenseDate.Year == year)
                               .Sum(e => e.Amount);
            var remainingAmount = budget.LimitedAmount - TotalExpense;

            if(remainingAmount < 0) { return 0; }

            int remainingDays = DateTime.DaysInMonth(year, month) - DateTime.Now.Day;
            if (remainingDays <= 0) { return remainingAmount; }

            decimal suggestedAmount = remainingAmount / remainingDays;

            return suggestedAmount;

        }
    }
}
