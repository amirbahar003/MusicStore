using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStore.Application.DTOS.Courses.Stages
{
    public class CourseStageDto
    {
        public string Id { get; set; } = string.Empty;

        public string CourseId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Order { get; set; }

    }
}
