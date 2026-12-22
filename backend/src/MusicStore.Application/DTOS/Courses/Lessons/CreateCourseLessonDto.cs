using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace MusicStore.Application.DTOS.Courses.Lessons
{
    public class CreateCourseLessonDto
    {
        public string CourseSectionId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Order { get; set; }

        public bool IsFree { get; set; }

        public IFormFile? Video { get; set; }
    }
}
