
namespace MusicStore.Application.DTOS.Products
{
    public sealed class ProductDto
    {
        public string Id { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }

        public int Stock { get; set; }

        public string CategoryId { get; set; } = string.Empty;

        public List<string> ImageIds { get; set; } = new();

        public List<ProductAttributeDto> Attributes { get; set; } = new();

        public bool IsActive { get; set; }
    }
}
