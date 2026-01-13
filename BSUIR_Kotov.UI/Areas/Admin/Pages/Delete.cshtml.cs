using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace BSUIR_Kotov.UI.Areas.Admin.Pages
{
    public class DeleteModel : PageModel
    {
        private readonly IProductService _productService;

        public DeleteModel(IProductService productService)
        {
            _productService = productService;
        }

        public Dish Dish { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var response = await _productService.GetProductByIdAsync(id);
            if (!response.Successfull) return NotFound();
            Dish = response.Data;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            await _productService.DeleteProductAsync(id);
            return RedirectToPage("Index");
        }
    }
}