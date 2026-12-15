using DTOs;
using Repositories;
using Repositories.Models;

namespace Services
{
    public class OrderService : IOrderService
    {
        private IOrderRepository _repository;
        private IProductRepository _productRepository;

        public OrderService(IOrderRepository repository, IProductRepository productRepository)
        {
            _repository = repository;
            _productRepository = productRepository;
        }
        public async Task<OrderDTOGet?> AddOrder(int userId, OrderDTOPost newOrder)
        {
            List<int> ids = newOrder.Items.Select(item => item.ProductId).Distinct().ToList();
            Dictionary<int, Product> products = (await _productRepository.GetProductsByIds(ids))
                .ToDictionary(product => product.ProductId);
            if (products.Count != ids.Count)
                return null;

            Order order = new Order
            {
                UserId = userId,
                OrderDate = DateOnly.FromDateTime(DateTime.Now),
                OrderSum = newOrder.Items.Sum(item => products[item.ProductId].Price * item.Quantity),
                OrderItems = newOrder.Items
                    .Select(item => new OrderItem { Product = products[item.ProductId], Quantity = item.Quantity })
                    .ToList()
            };
            return (await _repository.AddOrder(order)).ToDTO();
        }
        public async Task<OrderDTOGet?> GetOrderById(int id, int userId)
        {
            Order? order = await _repository.GetOrderById(id);
            return order?.UserId == userId ? order.ToDTO() : null;
        }
    }
}
