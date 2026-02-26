using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        ExpenseService service;
        public ExpenseController(ExpenseService service)
        {
            this.service = service;
        }
        [HttpGet("all")]
        public IActionResult All()
        {
            var data = service.All();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var data = service.Get(id);
            if (data == null) { return NotFound(); }
            return Ok(data);
        }
        [HttpPost("create")]
        public IActionResult Create(ExpenseDTO d)
        {
            var result = service.Create(d);
            if (result == true)
            {
                return Ok(result);
            }
            return BadRequest();
        }
        [HttpPut("update/{id}")]
        public IActionResult Update(int id, ExpenseDTO d)
        {
            var data = service.Get(id);
            if (data == null) { return NotFound(); }
            else
            {
                var result = service.Update(d);
                if (result ==true) 
                { 
                    return Ok(result); 
                }
                return BadRequest();
            }
        }
        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var data = service.Get(id);
            if (data == null) { return BadRequest(); }
            else 
            {
                var rs = service.Delete(id);
                return Ok(rs);
            }
            
        }
        [HttpGet("date")]
        public IActionResult SearchByDate(DateTime date)
        {
            var data = service.GetByDate(date);
            return Ok(data);
        }
        [HttpGet("date-range")]
        public IActionResult SearchByDateRange(DateTime from,DateTime to)
        {
            var data = service.GetByDateRange(from,to);
            return Ok(data);
        }
        [HttpGet("total-expense-by-category")]
        public IActionResult TotalExpenseByCategory(int id)
        {
            var data = service.GetTotalExpenseByCategory(id);
            return Ok(data);
        }
        [HttpGet("monthly-expense")]
        public IActionResult TotalExpenseOfMonth(int month,int year)
        {
            if(month<1 || month > 12) {  return BadRequest("Invalid month"); }

            var now = DateTime.Now;
            if(year>now.Year || (year == now.Year && month > now.Month))
            {
                return BadRequest("No expenses or budget for this month is set.");
            }

            var data = service.GetTotalExpenseOfMonth(month,year);
            return Ok(data);
        }
    }
}
