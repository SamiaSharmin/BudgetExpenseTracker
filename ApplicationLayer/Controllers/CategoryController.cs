using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        CategoryService service;
        public CategoryController(CategoryService service)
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
        public IActionResult Create(CategoryDTO d)
        {
            var result = service.Create(d);
            return Ok(result);
        }
        [HttpPut("update/{id}")]
        public IActionResult Update(int id, CategoryDTO d)
        {
            var data = service.Get(id);
            var result = service.Update(d);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var data = service.Get(id);
            var rs = service.Delete(id);
            return Ok(rs);
        }

        [HttpGet("top/{n}")]
        public IActionResult NTopCategories(int n) 
        {
            if (n <= 0) {  return BadRequest(); }

            var data = service.TopNCategoriesWithHighestExpense(n);
            return Ok(data);
        }
        [HttpGet("least")]
        public IActionResult LeastExpensesCategory()
        {
            var data = service.CategoryWithLowestExpense();
            return Ok(data);
        }
    }
}
