
using MusicStore.Application.DTOS.Categories;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Mappers
{
    public static class CategoryMapper
    {
        public static CategoryResponseDto ToDto(Category category)
        {
            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                ParentId = category.ParentId,
                CreatedAt = category.CreatedAt
            };
        }
    }
}
