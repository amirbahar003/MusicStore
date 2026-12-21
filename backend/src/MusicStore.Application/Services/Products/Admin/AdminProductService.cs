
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


        public async Task<ProductDto?> UpdateAsync(string id, UpdateProductRequestDto request)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
                return null;

            var oldImageIds = product.ImageIds?.ToList() ?? new List<string>();

            var keepImageIds = request.KeepImageIds == null
                ? oldImageIds
                : oldImageIds.Intersect(request.KeepImageIds).ToList();

            // Parse کردن AttributesJson
            Dictionary<string, string>? parsedAttributes = null;

            if (!string.IsNullOrWhiteSpace(request.AttributesJson) &&
                !string.Equals(
                    request.AttributesJson.Trim(),
                    "null",
                    StringComparison.OrdinalIgnoreCase))
            {
                parsedAttributes = ParseAttributes(request.AttributesJson);

          

                foreach (var attribute in parsedAttributes)
                {
                    Console.WriteLine($"{attribute.Key} = {attribute.Value}");
                }
            }

            // آپلود تصاویر جدید
            var newImageIds = new List<string>();

            if (request.NewImages != null)
            {
                foreach (var image in request.NewImages)
                {
                    if (image is { Length: > 0 })
                    {
                        var imageId = await _fileStorageService.UploadFileAsync(image);
                        newImageIds.Add(imageId);
                    }
                }
            }

            // به‌روزرسانی اطلاعات محصول
            var title = (request.Title ?? product.Title ?? string.Empty).Trim();

            product.Title = title;
            product.Slug = await GenerateUniqueSlugAsync(title, id);
            product.Description = request.Description;
            product.Price = request.Price;
            product.DiscountPrice = request.DiscountPrice;
            product.Stock = request.Stock;
            product.CategoryId = request.CategoryId;

            // جایگزینی ویژگی‌های محصول در صورت ارسال JSON
            if (parsedAttributes != null)
            {
                product.Attributes = parsedAttributes;
            }

            product.IsActive = request.IsActive;

            // به‌روزرسانی تصاویر
            product.ImageIds = keepImageIds
                .Concat(newImageIds)
                .ToList();

            product.UpdatedAt = DateTime.UtcNow;

            // ذخیره در MongoDB
            var updated = await _productRepository.UpdateAsync(product);

          

            if (!updated)
            {
                foreach (var imageId in newImageIds)
                {
                    await _fileStorageService.DeleteAsync(imageId);
                }

                return null;
            }

            // حذف تصاویر قدیمی که دیگر استفاده نمی‌شوند
            var removedImageIds = oldImageIds
                .Except(keepImageIds)
                .ToList();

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

            // 2. حذف محصول از MongoDB
            var deleted = await _productRepository.DeleteAsync(Id);

            if (!deleted)
                return false;

            // 3. حذف تصاویر محصول از GridFS
            var imageIds = product.ImageIds?
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct()
                .ToList() ?? new List<string>();

            foreach (var imageId in imageIds)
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
