using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStore.Application.DTOS.Courses.Sections
{
    public class CreateCourseSectionDto
    {
        public string CourseStageId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Order { get; set; }
    }
}
