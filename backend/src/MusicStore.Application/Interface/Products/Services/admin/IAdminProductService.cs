using MusicStore.Application.DTOS.Products;

namespace MusicStore.Application.Interface.Products.Services.admin
{
    public interface IAdminProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto> CreateAsync(CreateProductRequestDto request);

        Task<ProductDto?> GetByIdAsync(string id);

        Task<ProductDto?> UpdateAsync(string id, UpdateProductRequestDto request);

        Task<bool> DeleteAsync(string id);
    }
}