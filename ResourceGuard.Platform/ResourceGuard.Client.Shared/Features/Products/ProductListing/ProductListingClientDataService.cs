using ResourceGuard.Framework;
using ResourceGuard.Framework.Extensions;
using ResourceGuard.ServiceContracts.Features.Products;

namespace ResourceGuard.ClientShared.Features.Products;

internal class ProductListingClientDataService : IProductListingDataService
{
    private readonly BaseHttpClient httpClient;

    public ProductListingClientDataService(BaseHttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<PagedDataList<ProductListingBusinessModel>> GetPaginatedItemsAsync(ProductFilterBusinessModel filterViewModel)
    {
        return await httpClient.GetFromJsonAsync<PagedDataList<ProductListingBusinessModel>>("api/productListing/GetPaginatedItems" + filterViewModel.ToQueryString());
    }
}

