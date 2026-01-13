using BSUIR_Kotov.API.Services;
using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.Domain.Models;
using BSUIR_Kotov.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Kotov.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseData<List<Category>>>> GetCategories()
        {
            return Ok(await _service.GetCategoryListAsync());
        }
    }
}