using Domain.DTOs;

namespace Domain.Abstractions
{
    public interface IProductService
    {
        Task AddProduct(ProductDto product, CancellationToken cancellationToken);
        Task<List<ProductDetailDto>> GetAllProducts(CancellationToken cancellationToken);
        Task<int> GetTotalProductCount(CancellationToken cancellationToken);
    }
}
