using ResourceGuard.Common.Enums;
using ResourceGuard.Framework;

namespace ResourceGuard.ClientShared.Features.Products;

public class ProductFilterViewModel : BaseFilterViewModel
{
    public string? Name { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public ProductStatus? ProductStatus { get; set; }
}
