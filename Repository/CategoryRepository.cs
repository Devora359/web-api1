//using MyWebApi.Models.Database;
using Microsoft.EntityFrameworkCore;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    internal class CategoryRepository: ICategoryRepository
    {
        ShopContext _context;

        public CategoryRepository(ShopContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await _context.Categories.ToListAsync();
        }
    }
}
