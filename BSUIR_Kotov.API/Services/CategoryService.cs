using BSUIR_Kotov.API.Data;
using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.Domain.Models;
using BSUIR_Kotov.UI.Services;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BSUIR_Kotov.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var result = await _context.Categories.ToListAsync();
            return ResponseData<List<Category>>.Success(result);
        }
    }
}