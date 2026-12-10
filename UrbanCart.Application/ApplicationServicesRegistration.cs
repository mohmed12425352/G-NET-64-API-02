using UrbanCart.Application.Contracts;
using UrbanCart.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace UrbanCart.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(ApplicationServicesRegistration).Assembly);

            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IBasketService, BasketService>();
            return services;
        }
    }
}
