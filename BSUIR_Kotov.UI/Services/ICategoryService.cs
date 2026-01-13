using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.Domain.Models;
using System.Threading.Tasks;

namespace BSUIR_Kotov.UI.Services
{
    public interface ICategoryService
    {
        Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}