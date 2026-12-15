using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Repositories
{
    public class OrderRepository : IOrderRepository
    {
        ShopContext _context;

        public OrderRepository(ShopContext context)
        {
            _context = context;
        }
        public async Task<Order> AddOrder(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order;
        }
        public async Task<Order?> GetOrderById(int id)
        {
            return await _context.Orders
                .Include(order => order.OrderItems)
                .ThenInclude(item => item.Product)
                .FirstOrDefaultAsync(order => order.OrderId == id);
        }
    }
}
