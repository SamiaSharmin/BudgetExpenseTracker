using DAL.EF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IExpenseFeature
    {
        List<Expense> GetByDate(DateTime date);
        List<Expense> GetByDateRange(DateTime from, DateTime to);
        decimal TotalExpenseByCategory(int id);
        List<Expense> TotalExpenseOfMonth(int month, int year);
    }
}
