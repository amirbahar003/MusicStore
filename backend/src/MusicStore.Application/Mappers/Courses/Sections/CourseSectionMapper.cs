using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Application.DTOS.Courses.Sections;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Mappers.Courses.Sections
{
    public static class CourseSectionMapper
    {
        public static CourseSectionDto ToDto(CourseSection section)
        {
            return new CourseSectionDto
            {
                Id = section.Id,
                CourseStageId = section.CourseStageId,
                Title = section.Title,
                Description = section.Description,
                Order = section.Order
            };
        }
    }
}
