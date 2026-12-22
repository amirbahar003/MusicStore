using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Application.DTOS.Courses.Lessons;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Courses.Repositories.Lessons;
using MusicStore.Application.Interface.Courses.Repositories.Sections;
using MusicStore.Application.Interface.Courses.Services.Lessons;
using MusicStore.Application.Interface.File;
using MusicStore.Application.Mappers.Courses.Lessons;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Services.Courses.Lessons
{
    public class CourseLessonService : ICourseLessonService
    {
        private readonly ICourseLessonRepository _courseLessonRepository;
        private readonly ICourseSectionRepository _courseSectionRepository;
        private readonly IFileStorageService _fileStorageService;

        public CourseLessonService(
            ICourseLessonRepository courseLessonRepository,
            ICourseSectionRepository courseSectionRepository,
            IFileStorageService fileStorageService)
        {
            _courseLessonRepository = courseLessonRepository;
            _courseSectionRepository = courseSectionRepository;
            _fileStorageService = fileStorageService;
        }
        public async Task<CourseLessonDto> CreateAsync(CreateCourseLessonDto request)
        {
            var section = await _courseSectionRepository
                .GetByIdAsync(request.CourseSectionId);

            if (section == null)
                throw new NotFoundException("Course section not found.");

            if (request.IsFree && request.Video == null)
                throw new ConflictException("Free lessons must have a video.");

            if (!request.IsFree && request.Video != null)
                throw new ConflictException(
                    "Paid lessons use SpotPlayer.");

            string? videoId = null;

            if (request.IsFree)
            {
                videoId = await _fileStorageService.UploadFileAsync(request.Video!);
            }

            var lesson = new CourseLesson
            {
                CourseSectionId = request.CourseSectionId,
                Title = request.Title,
                Description = request.Description,
                Order = request.Order,
                IsFree = request.IsFree,
                GridFsVideoId = videoId
            };

            try
            {
                await _courseLessonRepository.AddAsync(lesson);
            }
            catch
            {
                if (videoId != null)
                    await _fileStorageService.DeleteAsync(videoId);

                throw;
            }

            return CourseLessonMapper.ToDto(lesson);
        }

        public async Task<bool> DeleteAsync(string Id)
        {
            var lesson = await _courseLessonRepository.GetByIdAsync(Id);

            if (lesson == null)
                return false;

            await _courseLessonRepository.DeleteAsync(Id);

            if (lesson.GridFsVideoId != null)
                await _fileStorageService.DeleteAsync(lesson.GridFsVideoId);

            return true;
        }

        public async Task<CourseLessonDto?> GetByIdAsync(string Id)
        {
            var lesson = await _courseLessonRepository.GetByIdAsync(Id);

            if (lesson == null)
                return null;

            return CourseLessonMapper.ToDto(lesson);
        }

        public async Task<IEnumerable<CourseLessonDto>> GetBySectionIdAsync(string sectionId)
        {
            var lessons = await _courseLessonRepository
                .GetBySectionIdAsync(sectionId);

            return lessons.Select(CourseLessonMapper.ToDto);
        }

        public async Task<CourseLessonDto?> UpdateAsync(string Id, UpdateCourseLessonDto request)
        {
            var lesson = await _courseLessonRepository.GetByIdAsync(Id);

            if (lesson == null)
                return null;

            if (!request.IsFree && request.Video != null)
                throw new ConflictException(
                    "Paid lessons use SpotPlayer.");

            if (request.IsFree &&
                lesson.GridFsVideoId == null &&
                request.Video == null)
            {
                throw new ConflictException(
                    "Free lessons must have a video.");
            }

            var oldVideoId = lesson.GridFsVideoId;
            string? newVideoId = null;

            if (request.IsFree && request.Video != null)
            {
                newVideoId = await _fileStorageService.UploadFileAsync(
                    request.Video);
            }

            lesson.Title = request.Title;
            lesson.Description = request.Description;
            lesson.Order = request.Order;
            lesson.IsFree = request.IsFree;

            if (!request.IsFree)
                lesson.GridFsVideoId = null;
            else if (newVideoId != null)
                lesson.GridFsVideoId = newVideoId;

            try
            {
                await _courseLessonRepository.UpdateAsync(lesson);
            }
            catch
            {
                if (newVideoId != null)
                    await _fileStorageService.DeleteAsync(newVideoId);

                throw;
            }

            if (oldVideoId != null && oldVideoId != lesson.GridFsVideoId)
                await _fileStorageService.DeleteAsync(oldVideoId);

            return CourseLessonMapper.ToDto(lesson);
        }
    }
}
