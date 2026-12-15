using DTOs;
using Repositories.Models;

namespace Services
{
    internal static class Mapping
    {
        public static CategoryDTO ToDTO(this Category category)
        {
            return new CategoryDTO(category.CategoryId, category.CategoryName);
        }

        public static ProductDTO ToDTO(this Product product)
        {
            return new ProductDTO(product.ProductId, product.ProductName, product.Price, product.CategoryId,
                product.Category?.CategoryName, product.Description, product.ImageUrl);
        }

        public static UserDTO ToDTO(this User user)
        {
            return new UserDTO(user.UserId, user.Email, user.FirstName, user.LastName);
        }

        public static OrderDTOGet ToDTO(this Order order)
        {
            List<OrderItemDTOGet> items = order.OrderItems
                .Select(item => new OrderItemDTOGet(item.ProductId, item.Product?.ProductName, item.Quantity))
                .ToList();
            return new OrderDTOGet(order.OrderId, order.OrderSum, order.OrderDate, items);
        }
    }
}
