using MusicStore.Application.DTOS.Courses.Stages;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Courses.Repositories;
using MusicStore.Application.Interface.Courses.Repositories.Sections;
using MusicStore.Application.Interface.Courses.Repositories.Stages;
using MusicStore.Application.Interface.Courses.Services.Stages;
using MusicStore.Application.Mappers;
using MusicStore.Application.Mappers.Courses.Stages;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Services.Courses.Stages;

public class CourseStageService : ICourseStageService
{
    private readonly ICourseStageRepository _courseStageRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseSectionRepository _courseSectionRepository;

    public CourseStageService(
        ICourseStageRepository courseStageRepository,
        ICourseRepository courseRepository,
        ICourseSectionRepository courseSectionRepository)
    {
        _courseStageRepository = courseStageRepository;
        _courseRepository = courseRepository;
        _courseSectionRepository = courseSectionRepository;
    }

    public async Task<CourseStageDto> CreateAsync(CreateCourseStageDto request)
    {
        var course = await _courseRepository.GetByIdAsync(request.CourseId);

        if (course == null)
            throw new NotFoundException("Course not found.");

        var stage = new CourseStage
        {
            CourseId = request.CourseId,
            Title = request.Title,
            Description = request.Description,
            Order = request.Order
        };

        await _courseStageRepository.AddAsync(stage);

        return CourseStageMapper.ToDto(stage);
    }

    public async Task<CourseStageDto?> GetByIdAsync(string Id)
    {
        var stage = await _courseStageRepository.GetByIdAsync(Id);

        if (stage == null)
            return null;

        return CourseStageMapper.ToDto(stage);
    }

    public async Task<IEnumerable<CourseStageDto>> GetByCourseIdAsync(string courseId)
    {
        var stages = await _courseStageRepository.GetByCourseIdAsync(courseId);

        return stages.Select(CourseStageMapper.ToDto);
    }

    public async Task<CourseStageDto?> UpdateAsync(
        string Id,
        UpdateCourseStageDto request)
    {
        var stage = await _courseStageRepository.GetByIdAsync(Id);

        if (stage == null)
            return null;

        stage.Title = request.Title;
        stage.Description = request.Description;
        stage.Order = request.Order;

        await _courseStageRepository.UpdateAsync(stage);

        return CourseStageMapper.ToDto(stage);
    }

    public async Task<bool> DeleteAsync(string Id)
    {
        var stage = await _courseStageRepository.GetByIdAsync(Id);

        if (stage == null)
            return false;

        var sections = await _courseSectionRepository.GetByStageIdAsync(Id);

        if (sections.Any())
            throw new ConflictException(
                "Cannot delete a stage that contains sections.");

        await _courseStageRepository.DeleteAsync(Id);

        return true;
    }
}