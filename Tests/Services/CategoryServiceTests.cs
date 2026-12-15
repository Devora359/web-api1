using DTOs;
using Moq;
using Repositories;
using Repositories.Models;
using Services;

namespace Tests.Services
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task GetCategories_ExistingCategories_ReturnsAll()
        {
            Mock<ICategoryRepository> categoryRepository = new Mock<ICategoryRepository>();
            categoryRepository.Setup(repository => repository.GetCategories()).ReturnsAsync(
            [
                new Category { CategoryId = 1, CategoryName = "Books" },
                new Category { CategoryId = 2, CategoryName = "Toys" }
            ]);

            List<CategoryDTO> result = await new CategoryService(categoryRepository.Object).GetCategories();

            Assert.Equal([new CategoryDTO(1, "Books"), new CategoryDTO(2, "Toys")], result);
        }
    }
}
