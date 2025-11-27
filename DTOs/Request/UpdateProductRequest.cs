namespace MyWebApi.DTOs.Request
{
    public class UpdateProductRequest
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
    }
}
