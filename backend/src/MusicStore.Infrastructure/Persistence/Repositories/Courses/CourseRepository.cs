using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MusicStore.Application.DTOS.Courses;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Courses.Repositories;
using MusicStore.Domain.Entities;

namespace MusicStore.Infrastructure.Persistence.Repositories.Courses
{
    public class CourseRepository : ICourseRepository
    {

        private readonly IMongoCollection<Course> _courses;

        public CourseRepository(MongoDbContext context)
        {
            _courses = context.Database.GetCollection<Course>("Courses");

        }
        public async Task AddAsync(Course course)
        {
            try
            {
                await _courses.InsertOneAsync(course);
            }
            catch (MongoWriteException ex)
                when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
            {
                throw new ConflictException("Slug already exists.");
            }
        }

        public async Task DeleteAsync(string id)
        {
            var result = await _courses.DeleteOneAsync(
                course => course.Id == id
            );

            if (result.DeletedCount == 0)
                throw new NotFoundException("Course not found.");
        }

        public async Task<bool> ExistsByCategoryIdAsync(string categoryId)
        {
            var count = await _courses.CountDocumentsAsync(
                course => course.CategoryId == categoryId
            );

            return count > 0;
        }

        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _courses.Find(_ => true).ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(string id)
        {
            return await _courses
                .Find(course => course.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<Course?> GetBySlugAsync(string slug)
        {
            return await _courses.Find(course => course.Slug == slug).FirstOrDefaultAsync();
        }

        public async Task<(IEnumerable<Course> Items, long TotalItems)> GetPagedAsync(CoursePaginationRequestDto request)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

            if (pageSize > 100)
                pageSize = 100;

            var skip = (page - 1) * pageSize;

            var filter = Builders<Course>.Filter.Empty;

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = System.Text.RegularExpressions.Regex.Escape(
                    request.Search.Trim()
                );

                var searchFilter = Builders<Course>.Filter.Or(
                    Builders<Course>.Filter.Regex(
                        course => course.Title,
                        new MongoDB.Bson.BsonRegularExpression(search, "i")
                    ),
                    Builders<Course>.Filter.Regex(
                        course => course.Slug,
                        new MongoDB.Bson.BsonRegularExpression(search, "i")
                    )
                );

                filter &= searchFilter;
            }


            var sortBuilder = Builders<Course>.Sort;

            var sortBy = request.SortBy?.Trim().ToLowerInvariant();
            var sortOrder = request.SortOrder?.Trim().ToLowerInvariant();

            var descending = sortOrder == "desc";

            SortDefinition<Course> sort;

            switch (sortBy)
            {
                case "price":
                    sort = descending
                        ? sortBuilder.Descending(course => course.Price)
                        : sortBuilder.Ascending(course => course.Price);
                    break;

                case "slug":
                    sort = descending
                        ? sortBuilder.Descending(course => course.Slug)
                        : sortBuilder.Ascending(course => course.Slug);
                    break;

                case "createdat":
                    sort = descending
                        ? sortBuilder.Descending(course => course.CreatedAt)
                        : sortBuilder.Ascending(course => course.CreatedAt);
                    break;

                default:
                    sort = sortBuilder.Descending(course => course.CreatedAt);
                    break;
            }




            if (request.MinPrice.HasValue)
            {
                filter &= Builders<Course>.Filter.Gte(
                    course => course.Price,
                    request.MinPrice.Value
                );
            }

            if (request.MaxPrice.HasValue)
            {
                filter &= Builders<Course>.Filter.Lte(
                    course => course.Price,
                    request.MaxPrice.Value
                );
            }

            var totalItems = await _courses.CountDocumentsAsync(filter);

            var items = await _courses
           .Find(filter)
           .Sort(sort)
           .Skip(skip)
           .Limit(pageSize)
           .ToListAsync();

            return (items, totalItems);
        }

        public async Task UpdateAsync(Course course)
        {
            try
            {
                var result = await _courses.ReplaceOneAsync(c => c.Id == course.Id, course);

                if (result.MatchedCount == 0)
                    throw new NotFoundException("Course not found.");
            }
            catch (MongoWriteException ex)
                when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
            {
                throw new ConflictException("Slug already exists.");
            }
        }
    }
}
