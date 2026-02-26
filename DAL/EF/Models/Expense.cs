using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Models
{
    public class Expense
    {
        public int Id { get; set; }
        [Required]
        [ForeignKey("Category")]
        public int CategoryId {  get; set; }
        [Required]
        public decimal Amount {get; set; }
        [Required]
        public DateTime ExpenseDate { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
        public virtual Category Category { get; set; }

    }
}
