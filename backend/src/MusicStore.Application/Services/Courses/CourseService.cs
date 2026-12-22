
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MusicStore.Application.DTOS.Common;
using MusicStore.Application.DTOS.Courses;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Categories.Repositories;
using MusicStore.Application.Interface.Courses.Repositories;
using MusicStore.Application.Interface.Courses.Services;
using MusicStore.Application.Interface.Users.Repository;
using MusicStore.Application.Mappers.Courses;
using MusicStore.Domain.Common.Utilities;
using MusicStore.Domain.Entities;
using MusicStore.Domain.Enums;

namespace MusicStore.Application.Services.Courses
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserRepository _userRepository;

        public CourseService(ICourseRepository courseRepository, ICategoryRepository categoryRepository, IUserRepository userRepository)
        {
            _courseRepository = courseRepository;
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
        }


        private async Task ValidateInstructorAsync(string instructorId)
        {
            var instructor = await _userRepository.GetByIdAsync(instructorId);

            if (instructor == null)
                throw new NotFoundException("Instructor not found.");

            if (instructor.Role != UserRole.Instructor)
                throw new ArgumentException("Selected user is not an instructor.");

            if (!instructor.IsActive)
                throw new ArgumentException("Instructor account is inactive.");
        }


        private async Task<string> GenerateUniqueSlugAsync(string title, string? currentCourseId = null)
        {
            var baseSlug = SlugGenerator.Generate(title);

            var slug = baseSlug;
            var counter = 2;

            while (true)
            {
                var existingCourse = await _courseRepository.GetBySlugAsync(slug);

                if (existingCourse == null ||
                    existingCourse.Id == currentCourseId)
                {
                    return slug;
                }

                slug = $"{baseSlug}-{counter}";
                counter++;
            }
        }

        // اعتبارسنجی دوره‌های پیش‌نیاز
        private void ValidatePrerequisites(
            string? courseId,
            List<string> prerequisiteIds,
            IEnumerable<Course> allCourses)
        {
            var courses = allCourses.ToDictionary(c => c.Id);

            var uniqueIds = prerequisiteIds
                .Distinct()
                .ToList();

            // جلوگیری از شناسه تکراری
            if (uniqueIds.Count != prerequisiteIds.Count)
            {
                throw new ArgumentException(
                    "Duplicate prerequisite courses are not allowed.");
            }

            foreach (var prerequisiteId in uniqueIds)
            {
                // جلوگیری از پیش‌نیاز بودن خود دوره
                if (!string.IsNullOrEmpty(courseId) &&
                    prerequisiteId == courseId)
                {
                    throw new ArgumentException(
                        "A course cannot be its own prerequisite.");
                }

                // بررسی وجود دوره پیش‌نیاز
                if (!courses.ContainsKey(prerequisiteId))
                {
                    throw new ArgumentException(
                        $"Prerequisite course {prerequisiteId} does not exist.");
                }

                // بررسی وابستگی حلقوی
                var visited = new HashSet<string>();
                var stack = new Stack<string>();

                stack.Push(prerequisiteId);

                while (stack.Count > 0)
                {
                    var currentId = stack.Pop();

                    if (currentId == courseId)
                    {
                        throw new ArgumentException(
                            "Circular prerequisite dependency detected.");
                    }

                    if (!visited.Add(currentId))
                    {
                        continue;
                    }

                    if (!courses.TryGetValue(currentId, out var currentCourse))
                    {
                        continue;
                    }

                    foreach (var nextId in currentCourse.PrerequisiteCourseIds)
                    {
                        stack.Push(nextId);
                    }
                }
            }
        }

        // ایجاد دوره جدید
        public async Task<CourseResponseDto> AddAsync(CreateCourseDto courseDto)
        {
            var allCourses = await _courseRepository.GetAllAsync();

            var prerequisiteIds = courseDto.PrerequisiteCourseIds ?? new List<string>();

            if (!string.IsNullOrWhiteSpace(courseDto.CategoryId))
            {
                var category = await _categoryRepository.GetByIdAsync(courseDto.CategoryId);

                if (category == null)
                {
                    throw new NotFoundException("Category not found.");
                }
            }

            await ValidateInstructorAsync(courseDto.InstructorId);

            var newCourse = new Course
            {
                Title = courseDto.Title,
                Description = courseDto.Description,
                Price = courseDto.Price,
                DiscountPrice = courseDto.DiscountPrice,
                Slug = await GenerateUniqueSlugAsync(courseDto.Title),
                Level = courseDto.Level,
                ThumbnailId = courseDto.ThumbnailUrl,
                DurationInMinutes = courseDto.DurationInMinutes,
                SpotPlayerCourseId = courseDto.SpotPlayerCourseId,
                IsPublished = courseDto.IsPublished,
                InstructorId = courseDto.InstructorId,
                PrerequisiteCourseIds = prerequisiteIds,
                CategoryId = courseDto.CategoryId
            };

            ValidatePrerequisites(
                newCourse.Id,
                prerequisiteIds,
                allCourses);

            await _courseRepository.AddAsync(newCourse);

            return CourseMapper.ToDto(newCourse);
        }

        // ویرایش دوره
        public async Task<CourseResponseDto> UpdateAsync(string Id, UpdateCourseDto courseDto)
        {
            var course = await _courseRepository.GetByIdAsync(Id);

            if (course == null)
            {
                throw new NotFoundException("Course not found.");
            }


            if (!string.IsNullOrWhiteSpace(courseDto.CategoryId))
            {
                var category = await _categoryRepository.GetByIdAsync(courseDto.CategoryId);

                if (category == null)
                {
                    throw new NotFoundException("Category not found.");
                }
            }

            var allCourses = await _courseRepository.GetAllAsync();

            var prerequisiteIds = courseDto.PrerequisiteCourseIds ?? new List<string>();

            ValidatePrerequisites(
                Id,
                prerequisiteIds,
                allCourses);

            course.Title = courseDto.Title;
            course.Description = courseDto.Description;
            course.Price = courseDto.Price;
            course.DiscountPrice = courseDto.DiscountPrice;
            course.Slug = await GenerateUniqueSlugAsync(courseDto.Title, Id);
            course.Level = courseDto.Level;
            course.ThumbnailId = courseDto.ThumbnailUrl;
            course.DurationInMinutes = courseDto.DurationInMinutes;
            course.SpotPlayerCourseId = courseDto.SpotPlayerCourseId;
            course.IsPublished = courseDto.IsPublished;
            course.InstructorId = courseDto.InstructorId;
            course.PrerequisiteCourseIds = prerequisiteIds;
            course.CategoryId = courseDto.CategoryId;

            course.UpdatedAt = DateTime.UtcNow;

            await _courseRepository.UpdateAsync(course);

            return CourseMapper.ToDto(course);
        }

        // دریافت تمام دوره‌ها
        public async Task<IEnumerable<CourseResponseDto>> GetAllAsync()
        {
            var courses = await _courseRepository.GetAllAsync();

            return courses
                .Select(CourseMapper.ToDto)
                .ToList();
        }

        // دریافت دوره با شناسه
        public async Task<CourseResponseDto?> GetByIdAsync(string Id)
        {
            var course = await _courseRepository.GetByIdAsync(Id);

            if (course == null)
            {
                return null;
            }

            return CourseMapper.ToDto(course);
        }

        // دریافت دوره با Slug
        public async Task<CourseResponseDto?> GetBySlugAsync(string slug)
        {
            var course = await _courseRepository.GetBySlugAsync(slug);

            if (course == null)
            {
                return null;
            }

            return CourseMapper.ToDto(course);
        }

        // حذف دوره
        public async Task DeleteAsync(string Id)
        {
            var course = await _courseRepository.GetByIdAsync(Id);

            if (course == null)
            {
                throw new NotFoundException("Course not found.");
            }

            await _courseRepository.DeleteAsync(Id);
        }

        public async Task<PagedResultDto<CourseResponseDto>> GetPagedAsync(CoursePaginationRequestDto request)
        {
            // 1. تنظیم شماره صفحه
            if (request.Page < 1)
                request.Page = 1;

            // 2. تنظیم تعداد آیتم‌ها
            if (request.PageSize < 1)
                request.PageSize = 10;

            if (request.PageSize > 100)
                throw new ArgumentException(
                    "PageSize cannot be greater than 100.");

            // 3. اعتبارسنجی محدوده قیمت
            if (request.MinPrice.HasValue &&
                request.MaxPrice.HasValue &&
                request.MinPrice > request.MaxPrice)
            {
                throw new ArgumentException(
                    "MinPrice cannot be greater than MaxPrice.");
            }

            // 4. دریافت اطلاعات از Repository
            var (items, totalItems) =
                await _courseRepository.GetPagedAsync(request);

            // 5. تبدیل Entity به DTO
            var courseDtos = items
                .Select(CourseMapper.ToDto)
                .ToList();

            // 6. محاسبه تعداد صفحات
            var totalPages = (long)Math.Ceiling(
                (double)totalItems / request.PageSize
            );

            // 7. ساخت خروجی
            return new PagedResultDto<CourseResponseDto>
            {
                Items = courseDtos,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }
    }
}
