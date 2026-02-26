using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IBudgetFeature
    {
        string BudgetRecommendation(int month, int year);
        decimal RemainingBudget(int month, int year);
        decimal DailyBudgetSuggestion(int month, int year);
    }
}
