namespace DTOs
{
    public record ProductDTO(int ProductId, string? ProductName, int Price, int? CategoryId, string? CategoryName, string? Description, string? ImageUrl);

    public record ProductsPageDTO(List<ProductDTO> Items, int TotalCount);
}
