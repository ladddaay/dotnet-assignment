using Domain.Models;

namespace Domain.Abstractions
{
    public interface IProductRepository
    {
        Task AddProduct(Product product, CancellationToken cancellationToken);
        Task<List<Product>> GetProduts(CancellationToken cancellationToken);
        Task<int> GetTotalProductCount(CancellationToken cancellationToken);
    }
}
