using Domain.Abstractions;
using Domain.DTOs;
using Domain.Models;

namespace Domain.Services
{
    internal class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository; 
        }

        Task IProductService.AddProduct(ProductDto productDto, CancellationToken cancellationToken)
        {
            Product product = new(
                    id: null,
                    name: productDto.Name,
                    price: productDto.Price,
                    quantity: productDto.Quantity,
                    category: productDto.Category
                );
            return _repository.AddProduct(product, cancellationToken);
        }

        async Task<List<ProductDetailDto>> IProductService.GetAllProducts(CancellationToken cancellationToken)
        {
            List<Product> products = await _repository.GetProduts(cancellationToken);

            List<ProductDetailDto> dtos = new List<ProductDetailDto>();
            
            foreach (Product product in products)
            {
                dtos.Add(
                    new ProductDetailDto
                    {
                        Id = product.Id,
                        Name = product.Name,
                        Price = product.Price,
                        Quantity = product.Quantity,
                        Category = product.Category
                    }
                );
            }

            return dtos;
        }

        public Task<int> GetTotalProductCount(CancellationToken cancellationToken)
        {
            return _repository.GetTotalProductCount(cancellationToken);
        }
    }
}
