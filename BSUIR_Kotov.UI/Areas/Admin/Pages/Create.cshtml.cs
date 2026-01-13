using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.UI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace BSUIR_Kotov.UI.Areas.Admin.Pages
{
    public class CreateModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public CreateModel(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [BindProperty]
        public Dish Dish { get; set; } = new();

        public List<Category> Categories { get; set; } = new();

        public async Task OnGetAsync()
        {
            Categories = (await _categoryService.GetCategoryListAsync()).Data ?? new();
        }

        public async Task<IActionResult> OnPostAsync(IFormFile? image)
        {
            if (!ModelState.IsValid) return Page();
            await _productService.CreateProductAsync(Dish, image);
            return RedirectToPage("Index");
        }
    }
}