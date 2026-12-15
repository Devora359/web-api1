using DTOs;
using Repositories;
using Repositories.Models;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        private ICategoryRepository categoriesRepository;

        public CategoryService(ICategoryRepository categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }
        public async Task<List<CategoryDTO>> GetCategories()
        {
            IEnumerable<Category> categories = await categoriesRepository.GetCategories();
            return categories.Select(category => category.ToDTO()).ToList();
        }
    }
}
