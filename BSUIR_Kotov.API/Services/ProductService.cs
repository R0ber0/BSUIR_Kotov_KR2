using BSUIR_Kotov.API.Data;
using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.Domain.Models;
using BSUIR_Kotov.UI.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace BSUIR_Kotov.API.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly int _maxPageSize = 20;

        public ProductService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1, int pageSize = 3)
        {
            if (pageSize > _maxPageSize) pageSize = _maxPageSize;
            var query = _context.Dishes.Include(d => d.Category).AsQueryable();
            if (categoryNormalizedName != null)
            {
                query = query.Where(d => d.Category != null && d.Category.NormalizedName == categoryNormalizedName);
            }
            var count = await query.CountAsync();
            if (count == 0) return ResponseData<ListModel<Dish>>.Success(new ListModel<Dish>());
            var totalPages = (int)Math.Ceiling(count / (double)pageSize);
            if (pageNo > totalPages) return ResponseData<ListModel<Dish>>.Error("No such page");
            var items = await query.OrderBy(d => d.Id).Skip((pageNo - 1) * pageSize).Take(pageSize).ToListAsync();
            var model = new ListModel<Dish> { Items = items, CurrentPage = pageNo, TotalPages = totalPages };
            return ResponseData<ListModel<Dish>>.Success(model);
        }

        public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
        {
            var dish = await _context.Dishes.Include(d => d.Category).FirstOrDefaultAsync(d => d.Id == id);
            return dish != null ? ResponseData<Dish>.Success(dish) : ResponseData<Dish>.Error("Not found");
        }

        public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            _context.Dishes.Add(product);
            await _context.SaveChangesAsync();
            if (formFile != null)
            {
                var imageUrl = await SaveImageAsync(product.Id, formFile);
                if (imageUrl.Successfull)
                {
                    product.Image = imageUrl.Data;
                    product.Mime = formFile.ContentType;
                    await _context.SaveChangesAsync();
                }
            }
            return ResponseData<Dish>.Success(product);
        }

        public async Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
        {
            var dish = await _context.Dishes.FindAsync(id);
            if (dish == null) throw new Exception("Not found");
            dish.Name = product.Name;
            dish.Description = product.Description;
            dish.Calories = product.Calories;
            dish.CategoryId = product.CategoryId;
            if (formFile != null)
            {
                var imageUrl = await SaveImageAsync(id, formFile);
                if (imageUrl.Successfull)
                {
                    dish.Image = imageUrl.Data;
                    dish.Mime = formFile.ContentType;
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var dish = await _context.Dishes.FindAsync(id);
            if (dish != null)
            {
                if (!string.IsNullOrEmpty(dish.Image))
                {
                    var filePath = Path.Combine(_env.WebRootPath, "Images", Path.GetFileName(dish.Image));
                    if (File.Exists(filePath)) File.Delete(filePath);
                }
                _context.Dishes.Remove(dish);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ResponseData<string>> SaveImageAsync(int id, IFormFile formFile)
        {
            var extension = Path.GetExtension(formFile.FileName);
            var fileName = $"dish_{id}{extension}";
            var filePath = Path.Combine(_env.WebRootPath, "Images", fileName);
            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await formFile.CopyToAsync(stream);
            }
            var url = $"/Images/{fileName}";
            return ResponseData<string>.Success(url);
        }
    }
}