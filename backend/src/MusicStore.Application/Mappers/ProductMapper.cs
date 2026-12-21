
using MusicStore.Application.DTOS.Products;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Mappers
{
    public static class ProductMapper
    {
        public static ProductDto ToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Title = product.Title,
                Slug = product.Slug,
                Description = product.Description,
                Price = product.Price,
                DiscountPrice = product.DiscountPrice,
                Stock = product.Stock,
                CategoryId = product.CategoryId,

                ImageIds = product.ImageIds?.ToList()
                    ?? new List<string>(),

                Attributes = product.Attributes?
                    .Select(attribute => new ProductAttributeDto
                    {
                        Name = attribute.Key,
                        Value = attribute.Value
                    })
                    .ToList() ?? new List<ProductAttributeDto>(),

                IsActive = product.IsActive       
            };
        }
    }
}
