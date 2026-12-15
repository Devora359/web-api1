using DTOs;
using Moq;
using Repositories;
using Repositories.Models;
using Services;

namespace Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> productRepository = new Mock<IProductRepository>();
        private readonly ProductService productService;

        public ProductServiceTests()
        {
            productService = new ProductService(productRepository.Object);
        }

        [Fact]
        public async Task GetProducts_Filters_PassesThemOnAndReturnsPageWithTotal()
        {
            int?[] categoryIds = [1, 2];
            Product product = new Product { ProductId = 3, ProductName = "Ball", Price = 20 };
            productRepository.Setup(repository => repository.GetProducts(2, 10, "round", categoryIds, 5, 50))
                .ReturnsAsync(([product], 11));

            ProductsPageDTO result = await productService.GetProducts(2, 10, "round", categoryIds, 5, 50);

            Assert.Equal([new ProductDTO(3, "Ball", 20, null, null, null, null)], result.Items);
            Assert.Equal(11, result.TotalCount);
        }

        [Fact]
        public async Task GetProductById_ExistingProduct_ReturnsProductWithCategoryName()
        {
            productRepository.Setup(repository => repository.GetProductById(3)).ReturnsAsync(new Product
            {
                ProductId = 3,
                ProductName = "Ball",
                Price = 20,
                CategoryId = 1,
                Category = new Category { CategoryId = 1, CategoryName = "Toys" },
                Description = "A round ball",
                ImageUrl = "ball.png"
            });

            ProductDTO? result = await productService.GetProductById(3);

            Assert.Equal(new ProductDTO(3, "Ball", 20, 1, "Toys", "A round ball", "ball.png"), result);
        }

        [Fact]
        public async Task GetProductById_MissingProduct_ReturnsNull()
        {
            Assert.Null(await productService.GetProductById(3));
        }
    }
}
