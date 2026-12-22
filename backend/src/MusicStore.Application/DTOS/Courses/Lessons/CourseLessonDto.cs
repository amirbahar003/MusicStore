using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStore.Application.DTOS.Courses.Lessons
{
    public class CourseLessonDto
    {
        public string Id { get; set; } = string.Empty;

        public string CourseSectionId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Order { get; set; }

        public bool IsFree { get; set; }

        public string? VideoUrl { get; set; }

    }
}
