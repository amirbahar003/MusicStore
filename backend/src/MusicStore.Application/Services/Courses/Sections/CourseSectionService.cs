using MusicStore.Application.DTOS.Courses.Sections;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Courses.Repositories.Lessons;
using MusicStore.Application.Interface.Courses.Repositories.Sections;
using MusicStore.Application.Interface.Courses.Repositories.Stages;
using MusicStore.Application.Interface.Courses.Services.Sections;
using MusicStore.Application.Mappers;
using MusicStore.Application.Mappers.Courses.Sections;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Services.Courses.Sections;

public class CourseSectionService : ICourseSectionService
{
    private readonly ICourseSectionRepository _courseSectionRepository;
    private readonly ICourseStageRepository _courseStageRepository;
    private readonly ICourseLessonRepository _courseLessonRepository;

    public CourseSectionService(
        ICourseSectionRepository courseSectionRepository,
        ICourseStageRepository courseStageRepository,
        ICourseLessonRepository courseLessonRepository)
    {
        _courseSectionRepository = courseSectionRepository;
        _courseStageRepository = courseStageRepository;
        _courseLessonRepository = courseLessonRepository;
    }

    public async Task<CourseSectionDto> CreateAsync(CreateCourseSectionDto request)
    {
        var stage = await _courseStageRepository
            .GetByIdAsync(request.CourseStageId);

        if (stage == null)
            throw new NotFoundException("Course stage not found.");

        var section = new CourseSection
        {
            CourseStageId = request.CourseStageId,
            Title = request.Title,
            Description = request.Description,
            Order = request.Order
        };

        await _courseSectionRepository.AddAsync(section);

        return CourseSectionMapper.ToDto(section);
    }

    public async Task<CourseSectionDto?> GetByIdAsync(string Id)
    {
        var section = await _courseSectionRepository.GetByIdAsync(Id);

        if (section == null)
            return null;

        return CourseSectionMapper.ToDto(section);
    }

    public async Task<IEnumerable<CourseSectionDto>> GetByStageIdAsync(
        string stageId)
    {
        var sections = await _courseSectionRepository
            .GetByStageIdAsync(stageId);

        return sections.Select(CourseSectionMapper.ToDto);
    }

    public async Task<CourseSectionDto?> UpdateAsync(
        string id,
        UpdateCourseSectionDto request)
    {
        var section = await _courseSectionRepository.GetByIdAsync(id);

        if (section == null)
            return null;

        section.Title = request.Title;
        section.Description = request.Description;
        section.Order = request.Order;

        await _courseSectionRepository.UpdateAsync(section);

        return CourseSectionMapper.ToDto(section);
    }

    public async Task<bool> DeleteAsync(string Id)
    {
        var section = await _courseSectionRepository.GetByIdAsync(Id);

        if (section == null)
            return false;

        var lessons = await _courseLessonRepository
            .GetBySectionIdAsync(Id);

        if (lessons.Any())
            throw new ConflictException(
                "Cannot delete a section that contains lessons.");

        await _courseSectionRepository.DeleteAsync(Id);

        return true;
    }
}