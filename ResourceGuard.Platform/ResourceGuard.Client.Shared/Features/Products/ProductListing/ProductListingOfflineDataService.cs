using ResourceGuard.Framework;
using ResourceGuard.ServiceContracts.Features.Products;

namespace ResourceGuard.ClientShared.Features.Products;

public class ProductListingOfflineDataService : IProductListingDataService
{
    public Task<PagedDataList<ProductListingBusinessModel>> GetPaginatedItemsAsync(ProductFilterBusinessModel filterViewModel)
    {
        throw new NotImplementedException();
    }
}