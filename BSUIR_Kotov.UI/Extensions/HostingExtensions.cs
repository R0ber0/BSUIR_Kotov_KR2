using Microsoft.AspNetCore.Builder;
using BSUIR_Kotov.UI.Services;

namespace BSUIR_Kotov.UI.Extensions
{
    public static class HostingExtensions
    {
        public static void RegisterCustomServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(opt => opt.BaseAddress = new Uri(builder.Configuration.GetSection("UriData")["ApiUri"]));
            builder.Services.AddHttpClient<IProductService, ApiProductService>(opt => opt.BaseAddress = new Uri(builder.Configuration.GetSection("UriData")["ApiUri"]));
        }
    }
}