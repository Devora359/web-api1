using Repositories;
using Repositories.Models;

namespace Tests.Repositories
{
    public class OrderRepositoryTests : RepositoryTestBase
    {
        private readonly OrderRepository orderRepository;

        public OrderRepositoryTests(DatabaseFixture database) : base(database)
        {
            orderRepository = new OrderRepository(Context);
        }

        [Fact]
        public async Task AddOrder_NewOrder_SavesOrderWithItemsAndProducts()
        {
            Order order = new Order
            {
                OrderDate = new DateOnly(2026, 1, 15),
                OrderSum = 40,
                OrderItems = [new OrderItem { Product = new Product { ProductName = "Ball", Price = 20 }, Quantity = 2 }]
            };

            await orderRepository.AddOrder(order);
            ForgetLoadedEntities();

            Order? savedOrder = await orderRepository.GetOrderById(order.OrderId);
            Assert.NotNull(savedOrder);
            Assert.Equal(new DateOnly(2026, 1, 15), savedOrder.OrderDate);
            Assert.Equal(40, savedOrder.OrderSum);
            OrderItem savedItem = Assert.Single(savedOrder.OrderItems);
            Assert.Equal(2, savedItem.Quantity);
            Assert.Equal("Ball", savedItem.Product.ProductName);
        }

        [Fact]
        public async Task GetOrderById_MissingOrder_ReturnsNull()
        {
            Assert.Null(await orderRepository.GetOrderById(-1));
        }
    }
}
