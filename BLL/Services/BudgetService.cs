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
    public class BudgetService
    {
        DataAccessFactory factory;
        public BudgetService(DataAccessFactory factory)
        {
            this.factory = factory;
        }
        public bool Create(BudgetDTO dto)
        {
            Budget data = MapperConfig.GetMapper().Map<Budget>(dto);
            factory.BudgetData().Create(data);
            return true;
        }
        public List<BudgetDTO> All()
        {
            var data = factory.BudgetData().GetAll();
            var ret = MapperConfig.GetMapper().Map<List<BudgetDTO>>(data);
            return ret;

        }
        public BudgetDTO Get(int id)
        {
            Budget data = factory.BudgetData().Get(id);
            BudgetDTO ret = MapperConfig.GetMapper().Map<BudgetDTO>(data);
            return ret;
        }

        public bool Delete(int id)
        {
            return factory.BudgetData().Delete(id);
        }
        public bool Update(BudgetDTO dto)
        {
            Budget data = MapperConfig.GetMapper().Map<Budget>(dto);
            return factory.BudgetData().Update(data);
        }

        public string GetRecommendation(int month,int year)
        {
            return factory.BudgetFeature().BudgetRecommendation(month, year);
        }
        public decimal RemainingBudget(int month,int year)
        {
            return factory.BudgetFeature().RemainingBudget(month, year);
        }
        public decimal DailyBudgetSuggestion(int month,int year)
        {
            return factory.BudgetFeature().DailyBudgetSuggestion(month, year);
        }

    }
}
