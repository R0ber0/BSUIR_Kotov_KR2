using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.Domain.Models;
using BSUIR_Kotov.UI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BSUIR_Kotov.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public AdminController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string? categoryNormalizedName, int pageNo = 1)
        {
            var productResponse = await _productService.GetProductListAsync(categoryNormalizedName, pageNo);
            ViewData["categories"] = (await _categoryService.GetCategoryListAsync()).Data;
            ViewData["currentCategory"] = categoryNormalizedName ?? "Все";
            return View(productResponse.Data);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["categories"] = (await _categoryService.GetCategoryListAsync()).Data;
            return View(new Dish());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Dish dish, IFormFile? formFile)
        {
            if (ModelState.IsValid)
            {
                await _productService.CreateProductAsync(dish, formFile);
                return RedirectToAction("Index");
            }
            ViewData["categories"] = (await _categoryService.GetCategoryListAsync()).Data;
            return View(dish);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var response = await _productService.GetProductByIdAsync(id);
            if (!response.Successfull) return NotFound();
            ViewData["categories"] = (await _categoryService.GetCategoryListAsync()).Data;
            return View(response.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Dish dish, IFormFile? formFile)
        {
            if (ModelState.IsValid)
            {
                await _productService.UpdateProductAsync(id, dish, formFile);
                return RedirectToAction("Index");
            }
            ViewData["categories"] = (await _categoryService.GetCategoryListAsync()).Data;
            return View(dish);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _productService.GetProductByIdAsync(id);
            if (!response.Successfull) return NotFound();
            return View(response.Data);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productService.DeleteProductAsync(id);
            return RedirectToAction("Index");
        }
    }
}