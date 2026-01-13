using BSUIR_Kotov.Domain.Models;
using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.UI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BSUIR_Kotov.UI.Controllers
{

    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string? categoryNormalizedName, int pageNo = 1)
        {
            var response = await _productService.GetProductListAsync(categoryNormalizedName, pageNo);
            if (!response.Successfull) return NotFound(response.ErrorMessage);
            var productResponse = await _productService.GetProductListAsync(categoryNormalizedName, pageNo);
            if (!productResponse.Successfull)
            {
                return NotFound(productResponse.ErrorMessage);
            }

            var categoryResponse = await _categoryService.GetCategoryListAsync();
            ViewData["categories"] = categoryResponse.Data;
            ViewData["currentCategory"] = string.IsNullOrEmpty(categoryNormalizedName) ? "Все" : categoryResponse.Data.Find(c => c.NormalizedName == categoryNormalizedName)?.Name;

            return View(productResponse.Data);
        }
    }
}