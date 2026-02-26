using AutoMapper;
using BLL.DTOs;
using DAL.EF.Models;

namespace BLL
{
    public class MapperConfig
    {
        static MapperConfiguration cfg = new MapperConfiguration(c => {
            c.CreateMap<Expense, ExpenseDTO>().ReverseMap();
            c.CreateMap<Budget, BudgetDTO>().ReverseMap();
            c.CreateMap<Category, CategoryDTO>().ReverseMap();
            c.CreateMap<Category, CategoryExpenseDTO>().ForMember(
                    dto => dto.TotalAmount,
                    src => src.MapFrom(d => d.Expenses.Sum(x => x.Amount))
            );

        });

        public static Mapper GetMapper()
        {
            return new Mapper(cfg);
        }

    }
}
