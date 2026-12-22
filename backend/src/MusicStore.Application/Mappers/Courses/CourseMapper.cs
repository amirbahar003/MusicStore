using MusicStore.Application.DTOS.Courses;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Mappers.Courses
{
    public static class CourseMapper
    {
        public static CourseResponseDto ToDto(Course course)
        {
            return new CourseResponseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                DiscountPrice = course.DiscountPrice,
                Slug = course.Slug,
                Level = course.Level,
                CategoryId = course.CategoryId,
                ThumbnailUrl = course.ThumbnailId,
                DurationInMinutes = course.DurationInMinutes,
                SpotPlayerCourseId = course.SpotPlayerCourseId,
                IsPublished = course.IsPublished,
                InstructorId = course.InstructorId,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt,
                PrerequisiteCourseIds = course.PrerequisiteCourseIds
            };
        }
    }
}
