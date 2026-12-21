using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Enums;

namespace MusicStore.Application.DTOS.Courses
{
    public class CreateCourseDto
    {

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }

        public CourseLevel Level { get; set; }

        public string? ThumbnailUrl { get; set; }

        public int DurationInMinutes { get; set; }

        public string? SpotPlayerCourseId { get; set; }

        public bool IsPublished { get; set; }

        public string InstructorId { get; set; } = string.Empty;

        public List<string> PrerequisiteCourseIds { get; set; } = new();

        public string? CategoryId { get; set; }
    }
}
