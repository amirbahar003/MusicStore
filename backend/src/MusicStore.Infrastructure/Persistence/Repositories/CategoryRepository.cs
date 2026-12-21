
using MongoDB.Driver;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Categories.Repositories;
using MusicStore.Domain.Entities;

namespace MusicStore.Infrastructure.Persistence.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IMongoCollection<Category> _categories;

        public CategoryRepository(MongoDbContext context)
        {
            _categories = context.Database.GetCollection<Category>("Categories");
        }

        public async Task AddAsync(Category category)
        {
            try
            {
                await _categories.InsertOneAsync(category);
            }
            catch (MongoWriteException ex)
                when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
            {
                throw new ConflictException("Category slug already exists.");
            }
        }

        public async Task DeleteAsync(string id)
        {
            var result = await _categories.DeleteOneAsync(
                category => category.Id == id
            );

            if (result.DeletedCount == 0)
                throw new NotFoundException("Category not found.");
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _categories
                .Find(_ => true)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(string id)
        {
            return await _categories
                .Find(category => category.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<Category?> GetBySlugAsync(string slug)
        {
            return await _categories
                .Find(category => category.Slug == slug)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            try
            {
                var result = await _categories.ReplaceOneAsync(
                    c => c.Id == category.Id,
                    category
                );

                if (result.MatchedCount == 0)
                    throw new NotFoundException("Category not found.");
            }
            catch (MongoWriteException ex)
                when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
            {
                throw new ConflictException("Category slug already exists.");
            }
        }
    }
}
