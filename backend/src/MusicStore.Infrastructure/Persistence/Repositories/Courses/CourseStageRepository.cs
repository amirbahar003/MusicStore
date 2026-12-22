using System;
using System.Collections.Generic;
using System.Linq;

using MongoDB.Driver;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Courses.Repositories.Stages;
using MusicStore.Domain.Entities;

namespace MusicStore.Infrastructure.Persistence.Repositories.Courses
{
    public class CourseStageRepository : ICourseStageRepository
    {
        private readonly IMongoCollection<CourseStage> _courseStages;

        public CourseStageRepository(MongoDbContext context)
        {
            _courseStages = context.Database
                .GetCollection<CourseStage>("CourseStages");
        }
        public async Task AddAsync(CourseStage stage)
        {
            await _courseStages.InsertOneAsync(stage);
        }


        public async Task DeleteAsync(string id)
        {
            var result = await _courseStages.DeleteOneAsync(
                stage => stage.Id == id
            );

            if (result.DeletedCount == 0)
                throw new NotFoundException("Course stage not found.");
        }
        public async Task<IEnumerable<CourseStage>> GetByCourseIdAsync(string courseId)
        {
            return await _courseStages
                .Find(stage => stage.CourseId == courseId)
                .SortBy(stage => stage.Order)
                .ToListAsync();
        }

        public async Task<CourseStage?> GetByIdAsync(string Id)
        {
            return await _courseStages
                .Find(stage => stage.Id == Id)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(CourseStage stage)
        {
            var result = await _courseStages.ReplaceOneAsync(
                item => item.Id == stage.Id,
                stage
            );

            if (result.MatchedCount == 0)
                throw new NotFoundException("Course stage not found.");
        }
    }
}
