using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        ShopContext _context;

        public ProductRepository(ShopContext context)
        {
            _context = context;
        }

        // position is the page number (starting at 1), skip is the page size.
        public async Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc,
             int?[] categoryids, int? minprice, int? maxprice)
        {
            var query = _context.Products.Where(product =>
            (desc == null ? (true) : (product.Description.Contains(desc)))
            && (minprice == null ? (true) : (product.Price >= minprice))
            && (maxprice == null ? (true) : (product.Price <= maxprice))
            && ((categoryids.Length == 0) ? (true) : (categoryids.Contains(product.CategoryId))))
                .OrderBy(product => product.Price)
                .ThenBy(product => product.ProductId);

            List<Product> products = await query.Skip((position - 1) * skip)
                .Take(skip).Include(product => product.Category).ToListAsync();
            var total = await query.CountAsync();
            return (products, total);
        }

        public async Task<Product?> GetProductById(int id)
        {
            return await _context.Products.Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.ProductId == id);
        }

        public async Task<List<Product>> GetProductsByIds(List<int> ids)
        {
            return await _context.Products.Where(product => ids.Contains(product.ProductId)).ToListAsync();
        }
    }
}
