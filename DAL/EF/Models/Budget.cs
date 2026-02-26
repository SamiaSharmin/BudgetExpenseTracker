using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Models
{
    public class Budget
    {
        public int Id { get; set; }
        [Required]
        [Range(1,12,ErrorMessage ="Month must be between 1 to 12")]
        public int Month {  get; set; }
        [Required]
        public int Year {  get; set; }
        [Required]
        [Column(TypeName="decimal(10,2)")]
        public decimal LimitedAmount { get; set; }
        [Required]
        public DateTime CreatedAt {  get; set; }
    }
}
