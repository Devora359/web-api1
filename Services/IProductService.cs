using DTOs;

namespace Services
{
    public interface IProductService
    {
        Task<ProductsPageDTO> GetProducts(int position, int skip, string? desc, int?[] categoryids, int? minprice, int? maxprice);
        Task<ProductDTO?> GetProductById(int id);
    }
}
