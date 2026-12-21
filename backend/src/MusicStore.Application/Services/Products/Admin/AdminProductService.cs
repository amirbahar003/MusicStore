
using System.Text.Json;
using MusicStore.Application.DTOS.Products;
using MusicStore.Application.Interface.File;
using MusicStore.Application.Interface.Products.Repositories;
using MusicStore.Application.Interface.Products.Services.admin;
using MusicStore.Application.Mappers;
using MusicStore.Domain.Common.Utilities;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Services.Products.Admin
{
    public class AdminProductService : IAdminProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IFileStorageService _fileStorageService;

        public AdminProductService(
            IProductRepository productRepository,
            IFileStorageService fileStorageService)
        {
            _productRepository = productRepository;
            _fileStorageService = fileStorageService;
        }




        private static Dictionary<string, string> ParseAttributes(string? attributes)
        {
            if (string.IsNullOrWhiteSpace(attributes))
                return new Dictionary<string, string>();

            return JsonSerializer.Deserialize<Dictionary<string, string>>(attributes)
                   ?? new Dictionary<string, string>();
        }
        private async Task<string> GenerateUniqueSlugAsync(string title, string? currentProductId = null)
        {
            var baseSlug = SlugGenerator.Generate(title);

            var slug = baseSlug;
            var counter = 2;

            while (true)
            {
                var existingProduct = await _productRepository.GetBySlugAsync(slug);

                if (existingProduct == null ||
                    existingProduct.Id == currentProductId)
                {
                    return slug;
                }

                slug = $"{baseSlug}-{counter}";
                counter++;
            }
        }

        public async Task<ProductDto> CreateAsync(CreateProductRequestDto request)
        {
            var imageIds = new List<string>();

            if (request.Images != null)
            {
                foreach (var image in request.Images)
                {
                    if (image.Length > 0)
                    {
                        var imageId = await _fileStorageService.UploadFileAsync(image);
                        imageIds.Add(imageId);
                    }
                }
            }

            var product = new Product
            {
                Title = request.Title.Trim(),

                Slug = await GenerateUniqueSlugAsync(request.Title),

                Description = request.Description,
                Price = request.Price,
                DiscountPrice = request.DiscountPrice,
                Stock = request.Stock,
                CategoryId = request.CategoryId,
                ImageIds = imageIds,
                Attributes = ParseAttributes(request.AttributesJson),
                IsActive = request.IsActive
            };

            await _productRepository.CreateAsync(product);

            return ProductMapper.ToDto(product);
        }

        public async Task<ProductDto?> GetByIdAsync(string Id)
        {
            var product = await _productRepository.GetByIdAsync(Id);

            if (product == null)
                return null;

            return ProductMapper.ToDto(product);
        }

        public async Task<ProductDto?> UpdateAsync(string Id, UpdateProductRequestDto request)
        {
            var product = await _productRepository.GetByIdAsync(Id);

            if (product == null)
                return null;
            Console.WriteLine($"Received AttributesJson: {request.AttributesJson}");
            Console.WriteLine($"AttributesJson is null: {request.AttributesJson == null}");

            // نگهداری تصاویر قبلی
            var oldImageIds = product.ImageIds.ToList();

            var keepImageIds = request.KeepImageIds == null
                ? oldImageIds
                : oldImageIds.Intersect(request.KeepImageIds).ToList();

            // آپلود تصاویر جدید
            var newImageIds = new List<string>();

            if (request.NewImages != null)
            {
                foreach (var image in request.NewImages)
                {
                    if (image.Length > 0)
                    {
                        var imageId = await _fileStorageService.UploadFileAsync(image);
                        newImageIds.Add(imageId);
                    }
                }
            }

            // ویرایش اطلاعات محصول
            product.Title = request.Title.Trim();

            product.Slug = await GenerateUniqueSlugAsync(request.Title, Id);

            product.Description = request.Description;
            product.Price = request.Price;
            product.DiscountPrice = request.DiscountPrice;
            product.Stock = request.Stock;
            product.CategoryId = request.CategoryId;

            if (request.AttributesJson != null)
            {
                product.Attributes = ParseAttributes(request.AttributesJson);
                Console.WriteLine("========== PARSED ATTRIBUTES ==========");

                foreach (var attribute in product.Attributes)
                {
                    Console.WriteLine($"{attribute.Key} = {attribute.Value}");
                }
            }
            product.IsActive = request.IsActive;

            // به‌روزرسانی تصاویر
            product.ImageIds = keepImageIds.Concat(newImageIds).ToList();

            product.UpdatedAt = DateTime.UtcNow;

            // ذخیره تغییرات
            var updated = await _productRepository.UpdateAsync(product);

            Console.WriteLine($"Received AttributesJson: {request.AttributesJson}");
            Console.WriteLine($"AttributesJson is null: {request.AttributesJson == null}");

            if (!updated)
            {
                foreach (var imageId in newImageIds)
                {
                    await _fileStorageService.DeleteAsync(imageId);
                }

                return null;
            }

            // حذف تصاویر قدیمی استفاده‌نشده
            var removedImageIds = oldImageIds.Except(keepImageIds).ToList();

            foreach (var imageId in removedImageIds)
            {
                await _fileStorageService.DeleteAsync(imageId);
            }

            return ProductMapper.ToDto(product);
        }

        public async Task<bool> DeleteAsync(string Id)
        {
            // 1. دریافت محصول
            var product = await _productRepository.GetByIdAsync(Id);

            if (product == null)
                return false;

            // 2. حذف محصول از دیتابیس
            var deleted = await _productRepository.DeleteAsync(Id);

            if (!deleted)
                return false;

            // 3. حذف تصاویر محصول
            foreach (var imageId in product.ImageIds)
            {
                await _fileStorageService.DeleteAsync(imageId);
            }

            return true;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return products.Select(ProductMapper.ToDto).ToList();
        }
    }
}
