
using Microsoft.AspNetCore.Http;

namespace MusicStore.Application.DTOS.Products
{
    public sealed class UpdateProductRequestDto
    {
        public string Title { get; set; } = string.Empty;

        public string? Slug { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }

        public int Stock { get; set; }

        public string CategoryId { get; set; } = string.Empty;

        public string? AttributesJson { get; set; }

        // تصاویر جدیدی که ادمین آپلود می‌کند
        public List<IFormFile>? NewImages { get; set; }

        // شناسه تصاویر قبلی که باید باقی بمانند
        public List<string>? KeepImageIds { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
