using Repositories;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class CategoryService: ICategoryService
    {
        private ICategoryRepository categoriesRepository;


        public CategoryService(ICategoryRepository categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }
        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await categoriesRepository.GetCategories();
        }
    }
}
