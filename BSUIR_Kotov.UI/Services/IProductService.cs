using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.Domain.Models;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace BSUIR_Kotov.UI.Services  // Или твой namespace для API, если в API
{
    public interface IProductService
    {
        Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1, int pageSize = 3);
        Task<ResponseData<Dish>> GetProductByIdAsync(int id);
        Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile);
        Task UpdateProductAsync(int id, Dish product, IFormFile? formFile);
        Task DeleteProductAsync(int id);
        Task<ResponseData<string>> SaveImageAsync(int id, IFormFile formFile);  // Новый метод для сохранения изображения
    }
}