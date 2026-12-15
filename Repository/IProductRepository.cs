using Repositories.Models;

namespace Repositories
{
    public interface IProductRepository
    {
        Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc, int?[] categoryids, int? minprice, int? maxprice);
        Task<Product?> GetProductById(int id);
        Task<List<Product>> GetProductsByIds(List<int> ids);
    }
}
