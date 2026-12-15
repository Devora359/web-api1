using DTOs;
using Moq;
using Repositories;
using Repositories.Models;
using Services;

namespace Tests.Services
{
    public class OrderServiceTests
    {
        private const int UserId = 5;

        private readonly Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>();
        private readonly Mock<IProductRepository> productRepository = new Mock<IProductRepository>();
        private readonly OrderService orderService;

        public OrderServiceTests()
        {
            orderService = new OrderService(orderRepository.Object, productRepository.Object);
            orderRepository.Setup(repository => repository.AddOrder(It.IsAny<Order>())).ReturnsAsync((Order order) => order);
        }

        [Fact]
        public async Task AddOrder_ExistingProducts_SavesSumFromDatabasePrices()
        {
            SetupProducts(new Product { ProductId = 1, ProductName = "Ball", Price = 20 }, new Product { ProductId = 2, ProductName = "Book", Price = 35 });

            OrderDTOGet? result = await orderService.AddOrder(UserId, CreateOrder(new OrderItemDTOPost(1, 2), new OrderItemDTOPost(2, 3)));

            Assert.Equal(145, result?.Sum);
            Assert.Equal(2, result?.Items.Count);
            orderRepository.Verify(repository => repository.AddOrder(It.Is<Order>(order => order.OrderSum == 145)), Times.Once);
        }

        [Fact]
        public async Task AddOrder_ValidOrder_SetsUserAndCurrentDate()
        {
            SetupProducts(new Product { ProductId = 1, Price = 20 });
            DateOnly dateBefore = DateOnly.FromDateTime(DateTime.Now);

            OrderDTOGet? result = await orderService.AddOrder(UserId, CreateOrder(new OrderItemDTOPost(1, 1)));

            Assert.NotNull(result?.Date);
            Assert.InRange(result.Date.Value, dateBefore, DateOnly.FromDateTime(DateTime.Now));
            orderRepository.Verify(repository => repository.AddOrder(It.Is<Order>(order => order.UserId == UserId)), Times.Once);
        }

        [Fact]
        public async Task AddOrder_SameProductTwice_KeepsBothItems()
        {
            SetupProducts(new Product { ProductId = 1, Price = 20 });

            OrderDTOGet? result = await orderService.AddOrder(UserId, CreateOrder(new OrderItemDTOPost(1, 1), new OrderItemDTOPost(1, 2)));

            Assert.Equal(60, result?.Sum);
            Assert.Equal(2, result?.Items.Count);
        }

        [Fact]
        public async Task AddOrder_MissingProduct_ReturnsNullAndDoesNotSave()
        {
            SetupProducts(new Product { ProductId = 1, Price = 20 });

            OrderDTOGet? result = await orderService.AddOrder(UserId, CreateOrder(new OrderItemDTOPost(1, 1), new OrderItemDTOPost(99, 1)));

            Assert.Null(result);
            orderRepository.Verify(repository => repository.AddOrder(It.IsAny<Order>()), Times.Never);
        }

        [Fact]
        public async Task GetOrderById_OwnOrder_ReturnsOrderWithItems()
        {
            OrderItem item = new OrderItem { ProductId = 1, Product = new Product { ProductName = "Ball" }, Quantity = 2 };
            orderRepository.Setup(repository => repository.GetOrderById(7))
                .ReturnsAsync(new Order { OrderId = 7, UserId = UserId, OrderSum = 40, OrderItems = [item] });

            OrderDTOGet? result = await orderService.GetOrderById(7, UserId);

            Assert.Equal(7, result?.OrderId);
            Assert.Equal(40, result?.Sum);
            Assert.Equal([new OrderItemDTOGet(1, "Ball", 2)], result?.Items);
        }

        [Fact]
        public async Task GetOrderById_OrderOfAnotherUser_ReturnsNull()
        {
            orderRepository.Setup(repository => repository.GetOrderById(7)).ReturnsAsync(new Order { OrderId = 7, UserId = 6 });

            Assert.Null(await orderService.GetOrderById(7, UserId));
        }

        [Fact]
        public async Task GetOrderById_MissingOrder_ReturnsNull()
        {
            Assert.Null(await orderService.GetOrderById(7, UserId));
        }

        private void SetupProducts(params Product[] products)
        {
            productRepository.Setup(repository => repository.GetProductsByIds(It.IsAny<List<int>>()))
                .ReturnsAsync((List<int> ids) => products.Where(product => ids.Contains(product.ProductId)).ToList());
        }

        private static OrderDTOPost CreateOrder(params OrderItemDTOPost[] items)
        {
            return new OrderDTOPost([.. items]);
        }
    }
}
