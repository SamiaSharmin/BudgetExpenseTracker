using BLL.DTOs;
using DAL;
using DAL.EF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class ExpenseService
    {
        DataAccessFactory factory;
        public ExpenseService(DataAccessFactory factory)
        {
            this.factory = factory;
        }
        public bool Create(ExpenseDTO dto)
        {
            Expense data = MapperConfig.GetMapper().Map<Expense>(dto);
            factory.ExpenseData().Create(data);
            return true;
        }
        public List<ExpenseDTO> All()
        {
            var data = factory.ExpenseData().GetAll();
            var ret = MapperConfig.GetMapper().Map<List<ExpenseDTO>>(data);
            return ret;

        }
        public ExpenseDTO Get(int id)
        {
            Expense data = factory.ExpenseData().Get(id);
            ExpenseDTO ret = MapperConfig.GetMapper().Map<ExpenseDTO>(data);
            return ret;
        }

        public bool Delete(int id)
        {
            return factory.ExpenseData().Delete(id);
        }
        public bool Update(ExpenseDTO dto)
        {
            Expense data = MapperConfig.GetMapper().Map<Expense>(dto);
            return factory.ExpenseData().Update(data);
        }
        public List<ExpenseDTO> GetByDate(DateTime date)
        {
            var data = factory.ExpenseFeature().GetByDate(date);
            return MapperConfig.GetMapper().Map<List<ExpenseDTO>>(data);

        }
        public List<ExpenseDTO> GetByDateRange(DateTime from,DateTime to)
        {
            var data = factory.ExpenseFeature().GetByDateRange(from,to);
            return MapperConfig.GetMapper().Map<List<ExpenseDTO>>(data);

        }
        public decimal GetTotalExpenseByCategory(int id) 
        {
            decimal total= factory.ExpenseFeature().TotalExpenseByCategory(id);
            return total;
        }
        public ExpenseMonthlySummaryDTO GetTotalExpenseOfMonth(int month, int year)
        {
            var data = factory.ExpenseFeature().TotalExpenseOfMonth(month, year);
            var info = MapperConfig.GetMapper().Map<List<ExpenseDTO>>(data);
            return new ExpenseMonthlySummaryDTO
            {
                Month = month,
                Year = year,
                TotalAmount = data.Sum(e => e.Amount),
                Expenses = info
            };
        }
    }
}
