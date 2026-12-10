using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public interface IProductService
    {
        Task<(List<Product> items, int totalcount)> GetProducts(int position,
            int skip, string? desc, int?[] categoryids, int? minprice, int? maxprice);
    }
}
