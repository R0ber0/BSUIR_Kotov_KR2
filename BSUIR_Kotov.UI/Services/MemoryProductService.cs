using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BSUIR_Kotov.UI.Services
{
    public class MemoryProductService : IProductService
    {
        private List<Dish> _dishes = new();
        private readonly IConfiguration _config;
        private readonly ICategoryService _categoryService;

        public MemoryProductService(IConfiguration config, ICategoryService categoryService)
        {
            _config = config;
            _categoryService = categoryService;
            SetupData();
        }

        private void SetupData()
        {
            var categories = _categoryService.GetCategoryListAsync().Result.Data;
            _dishes = new List<Dish>
            {
                new Dish { Id = 1, Name = "Суп-харчо", Description = "Очень острый, невкусный", Calories = 200, Image = "Images/soup.jpg", Category = categories.Find(c => c.NormalizedName == "soups") },
                new Dish { Id = 2, Name = "Борщ", Description = "Много сала, без сметаны", Calories = 330, Image = "Images/borsh.jpg", Category = categories.Find(c => c.NormalizedName == "soups") },
                new Dish { Id = 3, Name = "Котлета по-киевски", Description = "Хлеб, 80% мяса, 20% сала", Calories = 635, Image = "Images/kotlet.jpg", Category = categories.Find(c => c.NormalizedName == "main-dishes") },
                // Добавь больше для теста
            };
        }

        public async Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1, int pageSize = 3)
        {
            pageSize = int.Parse(_config.GetSection("ItemsPerPage").Value ?? "3");
            var query = _dishes.AsQueryable();
            if (categoryNormalizedName != null)
            {
                query = query.Where(d => d.Category != null && d.Category.NormalizedName == categoryNormalizedName);
            }
            int count = query.Count();
            int totalPages = (int)Math.Ceiling(count / (double)pageSize);
            var items = query.Skip((pageNo - 1) * pageSize).Take(pageSize).ToList();
            var model = new ListModel<Dish> { Items = items, CurrentPage = pageNo, TotalPages = totalPages };
            return ResponseData<ListModel<Dish>>.Success(model);
        }

        public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
        {
            var dish = _dishes.FirstOrDefault(d => d.Id == id);
            return dish != null ? ResponseData<Dish>.Success(dish) : ResponseData<Dish>.Error("Not found");
        }

        public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            product.Id = _dishes.Max(d => d.Id) + 1;
            _dishes.Add(product);
            // Заглушка для файла
            if (formFile != null) product.Image = "Images/new.jpg";
            return ResponseData<Dish>.Success(product);
        }

        public async Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
        {
            var dish = _dishes.FirstOrDefault(d => d.Id == id);
            if (dish != null)
            {
                dish.Name = product.Name;
                dish.Description = product.Description;
                dish.Calories = product.Calories;
                dish.Category = product.Category;
                if (formFile != null) dish.Image = "Images/updated.jpg";
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            var dish = _dishes.FirstOrDefault(d => d.Id == id);
            if (dish != null) _dishes.Remove(dish);
        }

        public Task<ResponseData<string>> SaveImageAsync(int id, IFormFile formFile)
        {
            throw new NotImplementedException();
        }
    }
}