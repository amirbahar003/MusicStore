
using MusicStore.Application.DTOS.Categories;

namespace MusicStore.Application.Interface.Categories.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDto>> GetAllAsync();

        Task<CategoryResponseDto?> GetByIdAsync(string Id);

        Task<CategoryResponseDto?> GetBySlugAsync(string slug);

        Task<CategoryResponseDto> AddAsync(CategoryCreateDto categoryDto);

        Task<CategoryResponseDto> UpdateAsync(string Id,CategoryUpdateDto categoryDto);

        Task DeleteAsync(string Id);
    }
}
