using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.Domain.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace BSUIR_Kotov.UI.Services
{
    public class ApiCategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _serializerOptions;

        public ApiCategoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _serializerOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var url = new Uri(_httpClient.BaseAddress, "categories");
            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ResponseData<List<Category>>>(_serializerOptions) ?? ResponseData<List<Category>>.Error("No data");
            }
            return ResponseData<List<Category>>.Error(response.StatusCode.ToString());
        }
    }
}