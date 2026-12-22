using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Courses.Repositories.Lessons;
using MusicStore.Domain.Entities;

namespace MusicStore.Infrastructure.Persistence.Repositories.Courses
{
    public class CourseLessonRepository : ICourseLessonRepository
    {
        private readonly IMongoCollection<CourseLesson> _courseLessons;

        public CourseLessonRepository(MongoDbContext context)
        {
            _courseLessons = context.Database.GetCollection<CourseLesson>("CourseLessons");
        }

        public async Task AddAsync(CourseLesson lesson)
        {
            await _courseLessons.InsertOneAsync(lesson);
        }

        public async Task DeleteAsync(string Id)
        {
            var result = await _courseLessons.DeleteOneAsync(
                lesson => lesson.Id == Id
            );

            if (result.DeletedCount == 0)
                throw new NotFoundException("Course lesson not found.");
        }


        public async Task<CourseLesson?> GetByIdAsync(string Id)
        {
            return await _courseLessons
                .Find(lesson => lesson.Id == Id)
                .FirstOrDefaultAsync();
        }


        public async Task<IEnumerable<CourseLesson>> GetBySectionIdAsync(string sectionId)
        {
            return await _courseLessons
                .Find(lesson => lesson.CourseSectionId == sectionId)
                .SortBy(lesson => lesson.Order)
                .ToListAsync();
        }

        public async Task UpdateAsync(CourseLesson lesson)
        {
            var result = await _courseLessons.ReplaceOneAsync(
                item => item.Id == lesson.Id,
                lesson
            );

            if (result.MatchedCount == 0)
                throw new NotFoundException("Course lesson not found.");
        }

    }
}
