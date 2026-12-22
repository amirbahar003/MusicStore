using MusicStore.Application.DTOS.Courses.Sections;

namespace MusicStore.Application.Interface.Courses.Services.Sections
{
    public interface ICourseSectionService
    {
        Task<CourseSectionDto?> GetByIdAsync(string Id);

        Task<IEnumerable<CourseSectionDto>> GetByStageIdAsync(string stageId);

        Task<CourseSectionDto> CreateAsync(CreateCourseSectionDto request);

        Task<CourseSectionDto?> UpdateAsync(string Id,UpdateCourseSectionDto request);

        Task<bool> DeleteAsync(string Id);
    }
}
