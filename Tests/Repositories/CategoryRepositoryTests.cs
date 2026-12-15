using Repositories;
using Repositories.Models;

namespace Tests.Repositories
{
    public class CategoryRepositoryTests : RepositoryTestBase
    {
        public CategoryRepositoryTests(DatabaseFixture database) : base(database)
        {
        }

        [Fact]
        public async Task GetCategories_ExistingCategories_ReturnsAll()
        {
            await Save(new Category { CategoryName = "Books" }, new Category { CategoryName = "צעצועים" });

            IEnumerable<Category> result = await new CategoryRepository(Context).GetCategories();

            Assert.Equal(["Books", "צעצועים"], result.OrderBy(category => category.CategoryId).Select(category => category.CategoryName));
        }

        [Fact]
        public async Task GetCategories_NoCategories_ReturnsEmpty()
        {
            Assert.Empty(await new CategoryRepository(Context).GetCategories());
        }
    }
}
