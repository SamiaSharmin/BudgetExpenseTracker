using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetController : ControllerBase
    {
        BudgetService service;
        public BudgetController(BudgetService service)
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
        public IActionResult Create(BudgetDTO d)
        {
            var result = service.Create(d);
            if (result == true)
            {
                return Ok(result);
            }
            return BadRequest();
        }
        [HttpPut("update/{id}")]
        public IActionResult Update(int id, BudgetDTO d)
        {
            var data = service.Get(id);
            var result = service.Update(d);
            if (result == true)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var data = service.Get(id);
            var result = service.Delete(id);
            return Ok(result);
        }
        [HttpGet("budget-recommendation")]
        public IActionResult BudgetRecommendation(int month,int year)
        {
            if (month < 1 || month > 12) { return BadRequest("Invalid month"); }

            var now = DateTime.Now;
            if (year > now.Year || (year == now.Year && month > now.Month))
            {
                return BadRequest("No budget for this month is set.");
            }
            var data=service.GetRecommendation(month,year);
            return Ok(data);
        }
        [HttpGet("budget-remaining")]
        public IActionResult BudgetRemaining(int month,int year)
        {
            if (month < 1 || month > 12) { return BadRequest("Invalid month"); }

            var now = DateTime.Now;
            if (year > now.Year || (year == now.Year && month > now.Month))
            {
                return BadRequest("No budget for this month is set.");
            }
            var data=service.RemainingBudget(month,year);
            return Ok(data);
        }
        [HttpGet("daily-budget-suggestion")]
        public IActionResult DailyBudgetSuggestion(int month,int year)
        {
            if (month < 1 || month > 12) { return BadRequest("Invalid month"); }

            var now = DateTime.Now;
            if (year > now.Year || (year == now.Year && month > now.Month))
            {
                return BadRequest("No expenses or budget for this month is set.");
            }
            var result = service.DailyBudgetSuggestion(month,year);
            return Ok(result);
        }
    }
}
