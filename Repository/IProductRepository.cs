using MyWebApi.Models.Database;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public interface IProductRepository
    {
        Task<(List<Product> Items, int TotalCount)> GetProducts(int? position, int? skip, string? desc, int?[] categoryids, int? minprice, int? maxprice);

    }
}
