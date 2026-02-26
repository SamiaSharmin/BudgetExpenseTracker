using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class CategoryExpenseDTO:CategoryDTO
    {
        //public string CategoryName { get; set; }
        public decimal TotalAmount {  get; set; }
    }
}
