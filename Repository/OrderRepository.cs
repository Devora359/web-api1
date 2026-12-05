using MyWebApi.Models.Database;
using Repositories.Models.Database;
using System;
using System.Collections.Generic;
using System.Text;
using static Repositories.OrderRepository;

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
                await _context.AddAsync(order);
                await _context.SaveChangesAsync();
                return order;
            }
            public async Task<Order> GetOrderById(int id)
            {
                var order = await _context.Orders.FindAsync(id);
                return order;
            }

        }
    }

