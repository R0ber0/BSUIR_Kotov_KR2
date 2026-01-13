using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.UI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace BSUIR_Kotov.UI.Areas.Admin.Pages
{
    public class EditModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public EditModel(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [BindProperty]
        public Dish Dish { get; set; } = new();

        public List<Category> Categories { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var response = await _productService.GetProductByIdAsync(id);
            if (!response.Successfull) return NotFound();
            Dish = response.Data;
            Categories = (await _categoryService.GetCategoryListAsync()).Data ?? new();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id, IFormFile? image)
        {
            if (!ModelState.IsValid) return Page();
            await _productService.UpdateProductAsync(id, Dish, image);
            return RedirectToPage("Index");
        }
    }
}