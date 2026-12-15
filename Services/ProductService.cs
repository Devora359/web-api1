using DTOs;
using Repositories;
using Repositories.Models;

namespace Services
{
    public class ProductService : IProductService
    {
        private IProductRepository repository;

        public ProductService(IProductRepository repository)
        {
            this.repository = repository;
        }
        public async Task<ProductsPageDTO> GetProducts(int position, int skip, string? desc, int?[] categoryids, int? minprice, int? maxprice)
        {
            (List<Product> items, int total) = await repository.GetProducts(position, skip, desc, categoryids, minprice, maxprice);
            return new ProductsPageDTO(items.Select(product => product.ToDTO()).ToList(), total);
        }
        public async Task<ProductDTO?> GetProductById(int id)
        {
            Product? product = await repository.GetProductById(id);
            return product?.ToDTO();
        }
    }
}
