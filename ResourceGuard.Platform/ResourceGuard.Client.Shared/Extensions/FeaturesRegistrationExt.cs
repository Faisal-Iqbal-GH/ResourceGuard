using Microsoft.Extensions.DependencyInjection;

namespace ResourceGuard.ClientShared.Extensions
{
    public static class FeaturesRegistrationExt
    {
        public static void AddClientSideFeatureServices(this IServiceCollection services)
        {
            // Products
            services.AddScoped<ServiceContracts.Features.Products.IProductListingDataService, Features.Products.ProductListingClientDataService>();
            services.AddScoped<ServiceContracts.Features.Products.IProductFormDataService, Features.Products.ProductFormClientDataService>();

            //##ClientDataService##

        }
    }
}
