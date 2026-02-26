using DAL.EF;
using DAL.EF.Models;
using DAL.Interfaces;
using DAL.Repos;

namespace DAL
{
    public class DataAccessFactory
    {
        BESContext db;
        public DataAccessFactory(BESContext db)
        {
            this.db = db;
        }
        public IRepository<Budget> BudgetData()
        {
            return new BudgetRepo(db);
        }
        public IBudgetFeature BudgetFeature()
        {
            return new BudgetRepo(db);
        }
        public IRepository<Category> CategoryData()
        {
            return new CategoryRepo(db);
        }
        public ICategoryFeature CategoryFeature()
        {
            return new CategoryRepo(db);
        }
        public IRepository<Expense> ExpenseData()
        {
            return new ExpenseRepo(db);
        }
        public IExpenseFeature ExpenseFeature()
        {
            return new ExpenseRepo(db);
        }

    }
}
