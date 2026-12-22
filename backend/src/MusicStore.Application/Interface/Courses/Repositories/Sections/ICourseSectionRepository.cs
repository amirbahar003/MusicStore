using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Interface.Courses.Repositories.Sections
{
    public interface ICourseSectionRepository
    {
        Task<CourseSection?> GetByIdAsync(string Id);

        Task<IEnumerable<CourseSection>> GetByStageIdAsync(string stageId);

        Task AddAsync(CourseSection section);

        Task UpdateAsync(CourseSection section);

        Task DeleteAsync(string Id);
    }
}
