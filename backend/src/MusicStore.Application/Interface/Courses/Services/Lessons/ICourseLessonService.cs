using MusicStore.Application.DTOS.Courses.Lessons;

namespace MusicStore.Application.Interface.Courses.Services.Lessons
{
    public interface ICourseLessonService
    {
        Task<CourseLessonDto?> GetByIdAsync(string Id);

        Task<IEnumerable<CourseLessonDto>> GetBySectionIdAsync(string sectionId);

        Task<CourseLessonDto> CreateAsync(CreateCourseLessonDto request);

        Task<CourseLessonDto?> UpdateAsync(string Id,UpdateCourseLessonDto request);

        Task<bool> DeleteAsync(string Id);
    }
}
