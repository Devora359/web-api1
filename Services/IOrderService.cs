using DTOs;

namespace Services
{
    public interface IOrderService
    {
        /// <returns>The new order, or null if one of the products does not exist.</returns>
        Task<OrderDTOGet?> AddOrder(int userId, OrderDTOPost newOrder);

        /// <returns>The order, or null if it does not exist or belongs to another user.</returns>
        Task<OrderDTOGet?> GetOrderById(int id, int userId);
    }
}
