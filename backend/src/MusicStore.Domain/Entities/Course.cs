using MusicStore.Domain.Common;
using MusicStore.Domain.Enums;

namespace MusicStore.Domain.Entities;

public class Course : BaseEntity
{
    // اطلاعات اصلی دوره
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    // اطلاعات مالی
    public decimal Price { get; set; }

    public decimal? DiscountPrice { get; set; }

    public string Slug { get; set; } = string.Empty;

    // سطح دوره
    public CourseLevel Level { get; set; }

    // اطلاعات نمایشی
    public string? ThumbnailUrl { get; set; }

    public int DurationInMinutes { get; set; }

    // اطلاعات اتصال به SpotPlayer
    public string? SpotPlayerCourseId { get; set; }

    // وضعیت انتشار دوره
    public bool IsPublished { get; set; }

    // شناسه مدرس
    public string InstructorId { get; set; } = string.Empty;

    public List<string> PrerequisiteCourseIds { get; set; } = new();

    public string? CategoryId { get; set; }
}