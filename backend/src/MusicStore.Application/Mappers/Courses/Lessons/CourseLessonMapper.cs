using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Application.DTOS.Courses.Lessons;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Mappers.Courses.Lessons
{
    public static class CourseLessonMapper
    {
        public static CourseLessonDto ToDto(CourseLesson lesson)
        {
            return new CourseLessonDto
            {
                Id = lesson.Id,
                CourseSectionId = lesson.CourseSectionId,
                Title = lesson.Title,
                Description = lesson.Description,
                Order = lesson.Order,
                IsFree = lesson.IsFree
            };
        }
    }
}
