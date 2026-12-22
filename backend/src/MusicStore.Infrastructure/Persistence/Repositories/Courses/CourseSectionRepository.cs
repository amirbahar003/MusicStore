using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Courses.Repositories.Sections;
using MusicStore.Domain.Entities;

namespace MusicStore.Infrastructure.Persistence.Repositories.Courses
{
    public class CourseSectionRepository : ICourseSectionRepository
    {
        private readonly IMongoCollection<CourseSection> _courseSections;

        public CourseSectionRepository(MongoDbContext context)
        {
            _courseSections = context.Database
                .GetCollection<CourseSection>("CourseSections");
        }

        public async Task AddAsync(CourseSection section)
        {
            await _courseSections.InsertOneAsync(section);
        }


        public async Task DeleteAsync(string Id)
        {
            var result = await _courseSections.DeleteOneAsync(
                section => section.Id == Id
            );

            if (result.DeletedCount == 0)
                throw new NotFoundException("Course section not found.");
        }

        public async Task<CourseSection?> GetByIdAsync(string Id)
        {
            return await _courseSections
                .Find(section => section.Id == Id)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<CourseSection>> GetByStageIdAsync(string stageId)
        {
            return await _courseSections
                .Find(section => section.CourseStageId == stageId)
                .SortBy(section => section.Order)
                .ToListAsync();
        }

        public async Task UpdateAsync(CourseSection section)
        {
            var result = await _courseSections.ReplaceOneAsync(
                item => item.Id == section.Id,
                section
            );

            if (result.MatchedCount == 0)
                throw new NotFoundException("Course section not found.");
        }
    }
}
