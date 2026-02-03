using Domain.Abstractions;
using Domain.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Repositories
{
    internal class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext cotext)
        {
            _context = cotext; 
        }

        Task IProductRepository.AddProduct(Product product, CancellationToken cancellationToken)
        {
            _context.Products.Add(product);
            return _context.SaveChangesAsync(cancellationToken);
        }

        Task<List<Product>> IProductRepository.GetProduts(CancellationToken cancellationToken)
        {
            return _context.Products
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<int> GetTotalProductCount(CancellationToken cancellationToken)
        {
            var connectionString = "Server=localhost,57102;Database=IMS;User Id=sa;Password=StrongPassword123;Encrypt=True;TrustServerCertificate=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Products", connection);

                try
                {
                    await connection.OpenAsync(cancellationToken);
                    object result = await command.ExecuteScalarAsync(cancellationToken);

                    return Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    return 0;
                }
            }
        }

    }
}
