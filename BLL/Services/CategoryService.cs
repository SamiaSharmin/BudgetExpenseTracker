using BLL.DTOs;
using DAL;
using DAL.EF.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class CategoryService
    {
        DataAccessFactory factory;
        public CategoryService(DataAccessFactory factory) 
        {
            this.factory = factory;
        }
        public bool Create(CategoryDTO dto)
        {
            Category data = MapperConfig.GetMapper().Map<Category>(dto);
            factory.CategoryData().Create(data);
            return true;
        }
        public List<CategoryDTO> All()
        {
            var data = factory.CategoryData().GetAll();
            var ret = MapperConfig.GetMapper().Map<List<CategoryDTO>>(data);
            return ret;

        }
        public CategoryDTO Get(int id)
        {
            Category data = factory.CategoryData().Get(id);
            CategoryDTO ret = MapperConfig.GetMapper().Map<CategoryDTO>(data);
            return ret;
        }
        public bool Delete(int id) 
        {
            return factory.CategoryData().Delete(id);
        }
        public bool Update(CategoryDTO dto) 
        {
            Category data = MapperConfig.GetMapper().Map<Category>(dto);
            return factory.CategoryData().Update(data);
        }
        public List<CategoryExpenseDTO> TopNCategoriesWithHighestExpense(int n)
        {
            var data = factory.CategoryFeature().TopNCategoriesWithHighestExpense(n);
            return MapperConfig.GetMapper().Map<List<CategoryExpenseDTO>>(data);
        }
        public CategoryExpenseDTO CategoryWithLowestExpense()
        {
            var data = factory.CategoryFeature().CategoryWithLowestExpense();
            return MapperConfig.GetMapper().Map<CategoryExpenseDTO>(data);
        }
    }
}
