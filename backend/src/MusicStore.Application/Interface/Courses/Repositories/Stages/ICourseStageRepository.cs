using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Interface.Courses.Repositories.Stages
{
    public interface ICourseStageRepository
    {
        Task<CourseStage?> GetByIdAsync(string Id);

        Task<IEnumerable<CourseStage>> GetByCourseIdAsync(string courseId);

        Task AddAsync(CourseStage stage);

        Task UpdateAsync(CourseStage stage);

        Task DeleteAsync(string Id);
    }
}
