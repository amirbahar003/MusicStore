
    using MusicStore.Application.DTOS.Categories;
    using MusicStore.Application.Exrensions;
    using MusicStore.Application.Interface.Categories.Repositories;
    using MusicStore.Application.Interface.Categories.Services;
    using MusicStore.Application.Interface.Courses.Repositories;
    using MusicStore.Application.Mappers;
    using MusicStore.Domain.Common.Utilities;
    using MusicStore.Domain.Entities;

    namespace MusicStore.Application.Services.CategoryServices
    {
        public class CategoryService : ICategoryService
        {
            private readonly ICategoryRepository _categoryRepository;
        private readonly ICourseRepository _courseRepository;

        public CategoryService(ICategoryRepository categoryRepository, ICourseRepository courseRepository)
        {
            _categoryRepository = categoryRepository;
            _courseRepository = courseRepository;
        }


        private async Task ValidateParentAsync(string categoryId, string parentId)
        {
            var categories = await _categoryRepository.GetAllAsync();

            var currentParentId = parentId;

            while (!string.IsNullOrWhiteSpace(currentParentId))
            {
                if (currentParentId == categoryId)
                    throw new ArgumentException(
                        "A category cannot be a parent of its own ancestor."
                    );

                var parent = categories.FirstOrDefault(
                    c => c.Id == currentParentId
                );

                if (parent == null)
                    throw new NotFoundException("Parent category not found.");

                currentParentId = parent.ParentId;
            }
        }

        private async Task<string> GenerateUniqueSlugAsync(string title,string? currentCourseId = null)
        {
            var baseSlug = SlugGenerator.Generate(title);

            var slug = baseSlug;
            var counter = 2;

            while (true)
            {
                var existingCourse =
                    await _courseRepository.GetBySlugAsync(slug);

                if (existingCourse == null ||
                    existingCourse.Id == currentCourseId)
                {
                    return slug;
                }

                slug = $"{baseSlug}-{counter}";
                counter++;
            }
        }
        public async Task<CategoryResponseDto> AddAsync(CategoryCreateDto categoryDto)
            {
                if (string.IsNullOrWhiteSpace(categoryDto.Name))
                    throw new ArgumentException("Category name is required.");

                if (!string.IsNullOrWhiteSpace(categoryDto.ParentId))
                {
                    var parent = await _categoryRepository.GetByIdAsync(categoryDto.ParentId);

                    if (parent == null)
                        throw new NotFoundException("Parent category not found.");
                }

                var category = new Category
                {
                    Name = categoryDto.Name.Trim(),
                    Slug = await GenerateUniqueSlugAsync(categoryDto.Name),
                    ParentId = categoryDto.ParentId
                };

                await _categoryRepository.AddAsync(category);

                return CategoryMapper.ToDto(category);
            }

        public async Task DeleteAsync(string Id)
        {
            var categories = await _categoryRepository.GetAllAsync();

            var hasChildren = categories.Any(c => c.ParentId == Id);

            if (hasChildren)
                throw new ConflictException(
                    "Cannot delete a category that has child categories."
                );

            var hasCourses = await _courseRepository.ExistsByCategoryIdAsync(Id);

            if (hasCourses)
                throw new ConflictException(
                    "Cannot delete a category that is assigned to courses."
                );

            await _categoryRepository.DeleteAsync(Id);
        }

        public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
            {
                var categories = await _categoryRepository.GetAllAsync();

                return categories
                    .Select(CategoryMapper.ToDto)
                    .ToList();
            }

            public async Task<CategoryResponseDto?> GetByIdAsync(string Id)
            {
                var category = await _categoryRepository.GetByIdAsync(Id);

                if (category == null)
                    return null;

                return CategoryMapper.ToDto(category);
            }

            public async Task<CategoryResponseDto?> GetBySlugAsync(string slug)
            {
                var category = await _categoryRepository.GetBySlugAsync(slug);

                if (category == null)
                    return null;

                return CategoryMapper.ToDto(category);
            }

        public async Task<CategoryResponseDto> UpdateAsync(string Id,CategoryUpdateDto categoryDto)
        {
            var category = await _categoryRepository.GetByIdAsync(Id);

            if (category == null)
                throw new NotFoundException("Category not found.");

            if (string.IsNullOrWhiteSpace(categoryDto.Name))
                throw new ArgumentException("Category name is required.");

            var name = categoryDto.Name.Trim();

            if (!string.IsNullOrWhiteSpace(categoryDto.ParentId))
            {
                await ValidateParentAsync(Id, categoryDto.ParentId);
            }

            category.Name = name;
            category.Slug = await GenerateUniqueSlugAsync(name, category.Id);
            category.ParentId = categoryDto.ParentId;
            category.UpdatedAt = DateTime.UtcNow;

            await _categoryRepository.UpdateAsync(category);

            return CategoryMapper.ToDto(category);
        }
    }
    }
