using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.Domain.Models;
using BSUIR_Kotov.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace BSUIR_Kotov.UI.Areas.Admin.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;

        public IndexModel(IProductService productService)
        {
            _productService = productService;
        }

        public ListModel<Dish> Dishes { get; set; } = new();

        public async Task OnGetAsync(int pageNo = 1)
        {
            var response = await _productService.GetProductListAsync(null, pageNo);
            Dishes = response.Data ?? new ListModel<Dish>();
        }
    }
}