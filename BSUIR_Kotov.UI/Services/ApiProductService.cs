using BSUIR_Kotov.Domain.Entities;
using BSUIR_Kotov.Domain.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace BSUIR_Kotov.UI.Services
{
    public class ApiProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _serializerOptions;

        public ApiProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _serializerOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        }

        public async Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1, int pageSize = 3)
        {
            var uriBuilder = new UriBuilder(_httpClient.BaseAddress + $"dishes/{categoryNormalizedName ?? ""}/page{pageNo}");
            uriBuilder.Query = $"pageSize={pageSize}";

            var response = await _httpClient.GetAsync(uriBuilder.Uri);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ResponseData<ListModel<Dish>>>(_serializerOptions) ?? ResponseData<ListModel<Dish>>.Error("No data");
            }
            return ResponseData<ListModel<Dish>>.Error(response.StatusCode.ToString());
        }

        public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
        {
            var url = new Uri(_httpClient.BaseAddress, $"dishes/{id}");
            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ResponseData<Dish>>(_serializerOptions) ?? ResponseData<Dish>.Error("No data");
            }
            return ResponseData<Dish>.Error(response.StatusCode.ToString());
        }

        public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            var url = new Uri(_httpClient.BaseAddress, "dishes");
            using var content = new MultipartFormDataContent();
            var productJson = JsonSerializer.Serialize(product, _serializerOptions);
            content.Add(new StringContent(productJson), "dish");
            content.Headers.ContentType.MediaType = "application/json";
            if (formFile != null)
            {
                var fileContent = new StreamContent(formFile.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(formFile.ContentType);
                content.Add(fileContent, "formFile", formFile.FileName);
            }
            var response = await _httpClient.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ResponseData<Dish>>(_serializerOptions) ?? ResponseData<Dish>.Error("No data");
            }
            return ResponseData<Dish>.Error(response.StatusCode.ToString());
        }

        public async Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
        {
            var url = new Uri(_httpClient.BaseAddress, $"dishes/{id}");
            using var content = new MultipartFormDataContent();
            var productJson = JsonSerializer.Serialize(product, _serializerOptions);
            content.Add(new StringContent(productJson), "dish");
            content.Headers.ContentType.MediaType = "application/json";
            if (formFile != null)
            {
                var fileContent = new StreamContent(formFile.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(formFile.ContentType);
                content.Add(fileContent, "formFile", formFile.FileName);
            }
            var response = await _httpClient.PutAsync(url, content);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(response.StatusCode.ToString());
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            var url = new Uri(_httpClient.BaseAddress, $"dishes/{id}");
            var response = await _httpClient.DeleteAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(response.StatusCode.ToString());
            }
        }

        public async Task<ResponseData<string>> SaveImageAsync(IFormFile formFile)
        {
            var url = new Uri(_httpClient.BaseAddress, "files");
            using var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(formFile.OpenReadStream());
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(formFile.ContentType);
            content.Add(fileContent, "file", formFile.FileName);
            var response = await _httpClient.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var imageUrl = await response.Content.ReadAsStringAsync();
                return ResponseData<string>.Success(imageUrl);
            }
            return ResponseData<string>.Error(response.StatusCode.ToString());
        }

        public Task<ResponseData<string>> SaveImageAsync(int id, IFormFile formFile)
        {
            throw new NotImplementedException();
        }
    }
}