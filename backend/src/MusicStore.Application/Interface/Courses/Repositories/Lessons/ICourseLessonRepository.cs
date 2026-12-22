using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Interface.Courses.Repositories.Lessons
{
    public interface ICourseLessonRepository
    {
        Task<CourseLesson?> GetByIdAsync(string Id);

        Task<IEnumerable<CourseLesson>> GetBySectionIdAsync(string sectionId);

        Task AddAsync(CourseLesson lesson);

        Task UpdateAsync(CourseLesson lesson);

        Task DeleteAsync(string Id);
    }
}
