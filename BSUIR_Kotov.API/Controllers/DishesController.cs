using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.Domain.Models;
using BSUIR_Kotov.UI.Services;  
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Kotov.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DishesController : ControllerBase
    {
        private readonly IProductService _service;

        public DishesController(IProductService service)
        {
            _service = service;
        }

        [HttpGet("{categoryNormalizedName?}/page{pageNo:int}")]
        public async Task<ActionResult<ResponseData<ListModel<Dish>>>> GetDishes(string? categoryNormalizedName, int pageNo = 1, int pageSize = 3)
        {
            var result = await _service.GetProductListAsync(categoryNormalizedName, pageNo, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseData<Dish>>> GetDish(int id)
        {
            return Ok(await _service.GetProductByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<ResponseData<Dish>>> PostDish([FromForm] Dish dish, [FromForm] IFormFile? formFile)
        {
            return Ok(await _service.CreateProductAsync(dish, formFile));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> PutDish(int id, [FromForm] Dish dish, [FromForm] IFormFile? formFile)
        {
            await _service.UpdateProductAsync(id, dish, formFile);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDish(int id)
        {
            await _service.DeleteProductAsync(id);
            return Ok();
        }
    }
}