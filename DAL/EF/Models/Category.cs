using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        [Column(TypeName ="VARCHAR(100)")]
        public string Name { get; set; }
        [Column(TypeName = "VARCHAR(255)")]
        public string Description { get; set; }
        public virtual List<Expense> Expenses{ get; set; }
        public Category()
        {
            Expenses = new List<Expense>();
        }

    }
}
