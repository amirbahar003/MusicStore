using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Enums;

namespace MusicStore.Application.DTOS.Courses
{
    public class CourseResponseDto
    {

        public string Id { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }

        public string Slug { get; set; } = string.Empty;

        public CourseLevel Level { get; set; }

        public string? ThumbnailUrl { get; set; }

        public int DurationInMinutes { get; set; }

        public string? SpotPlayerCourseId { get; set; }

        public bool IsPublished { get; set; }

        public string InstructorId { get; set; } = string.Empty;

        public List<string> PrerequisiteCourseIds { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CategoryId { get; set; }
    }
}
