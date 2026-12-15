using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record OrderItemDTOGet(int? ProductId, string? ProductName, int? Quantity);

    public record OrderDTOGet(int OrderId, int? Sum, DateOnly? Date, List<OrderItemDTOGet> Items);

    public record OrderItemDTOPost(int ProductId, [Range(1, 1000)] int Quantity);

    // The user, date and sum are set by the server, not by the client.
    public record OrderDTOPost([Required, MinLength(1)] List<OrderItemDTOPost> Items);
}
