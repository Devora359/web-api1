using Repositories;
using Repositories.Models;

namespace Tests.Repositories
{
    public class ProductRepositoryTests : RepositoryTestBase
    {
        private const int AllOnOnePage = 100;

        private readonly ProductRepository productRepository;
        private readonly Category toys = new Category { CategoryName = "Toys" };
        private readonly Category books = new Category { CategoryName = "Books" };

        public ProductRepositoryTests(DatabaseFixture database) : base(database)
        {
            productRepository = new ProductRepository(Context);
        }

        [Fact]
        public async Task GetProducts_NoFilters_ReturnsAllByPriceWithCategory()
        {
            await SaveProducts();

            (List<Product> items, int total) = await productRepository.GetProducts(1, AllOnOnePage, null, [], null, null);

            Assert.Equal(["Ball", "Atlas", "Doll", "Novel"], items.Select(product => product.ProductName));
            Assert.Equal("Toys", items[0].Category.CategoryName);
            Assert.Equal(4, total);
        }

        [Fact]
        public async Task GetProducts_SecondPage_ReturnsItsItemsAndFullTotal()
        {
            await SaveProducts();

            (List<Product> items, int total) = await productRepository.GetProducts(2, 3, null, [], null, null);

            Assert.Equal(["Novel"], items.Select(product => product.ProductName));
            Assert.Equal(4, total);
        }

        [Fact]
        public async Task GetProducts_PriceRange_IncludesBothLimits()
        {
            await SaveProducts();

            (List<Product> items, int total) = await productRepository.GetProducts(1, AllOnOnePage, null, [], 20, 30);

            Assert.Equal(["Atlas", "Doll"], items.Select(product => product.ProductName));
            Assert.Equal(2, total);
        }

        [Fact]
        public async Task GetProducts_Description_ReturnsProductsContainingIt()
        {
            await SaveProducts();

            (List<Product> items, _) = await productRepository.GetProducts(1, AllOnOnePage, "children", [], null, null);

            Assert.Equal(["Ball", "Doll"], items.Select(product => product.ProductName));
        }

        [Fact]
        public async Task GetProducts_Category_ReturnsOnlyItsProducts()
        {
            await SaveProducts();

            (List<Product> items, _) = await productRepository.GetProducts(1, AllOnOnePage, null, [books.CategoryId], null, null);

            Assert.Equal(["Atlas", "Novel"], items.Select(product => product.ProductName));
        }

        [Fact]
        public async Task GetProductById_ExistingProduct_ReturnsProductWithCategory()
        {
            Product product = new Product { ProductName = "Ball", Price = 10, Category = toys };
            await Save(product);

            Product? result = await productRepository.GetProductById(product.ProductId);

            Assert.Equal("Ball", result?.ProductName);
            Assert.Equal("Toys", result?.Category.CategoryName);
        }

        [Fact]
        public async Task GetProductById_MissingProduct_ReturnsNull()
        {
            Assert.Null(await productRepository.GetProductById(-1));
        }

        [Fact]
        public async Task GetProductsByIds_SomeMissing_ReturnsOnlyRequestedExistingProducts()
        {
            Product ball = new Product { ProductName = "Ball", Price = 10 };
            await Save(ball, new Product { ProductName = "Doll", Price = 30 });

            List<Product> result = await productRepository.GetProductsByIds([ball.ProductId, -1]);

            Assert.Equal(["Ball"], result.Select(product => product.ProductName));
        }

        private async Task SaveProducts()
        {
            await Save(
                new Product { ProductName = "Novel", Price = 40, Category = books },
                new Product { ProductName = "Doll", Price = 30, Category = toys, Description = "For children" },
                new Product { ProductName = "Ball", Price = 10, Category = toys, Description = "A ball for children" },
                new Product { ProductName = "Atlas", Price = 20, Category = books, Description = "World maps" });
        }
    }
}
