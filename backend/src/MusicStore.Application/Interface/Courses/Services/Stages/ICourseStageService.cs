using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Application.DTOS.Courses.Stages;

namespace MusicStore.Application.Interface.Courses.Services.Stages
{
    public interface ICourseStageService
    {
        Task<CourseStageDto?> GetByIdAsync(string Id);

        Task<IEnumerable<CourseStageDto>> GetByCourseIdAsync(string courseId);

        Task<CourseStageDto> CreateAsync(CreateCourseStageDto request);

        Task<CourseStageDto?> UpdateAsync(string Id, UpdateCourseStageDto request);

        Task<bool> DeleteAsync(string Id);
    }
}
