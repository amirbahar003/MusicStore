
using MongoDB.Bson;
using MongoDB.Driver;
using MusicStore.Domain.Entities;

namespace MusicStore.Infrastructure.Persistence
{
    public class MongoDbContext
    {
        public IMongoDatabase Database { get; }

        public MongoDbContext(MongoDbSetting settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            Database = client.GetDatabase(settings.DatabaseName);
        }

        // دسترسی یکدست به کالکشن‌ها
        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return Database.GetCollection<T>(name);
        }

        // بررسی اتصال به دیتابیس
        public async Task<bool> PingAsync()
        {
            var result = await Database.RunCommandAsync<BsonDocument>(
                new BsonDocument("ping", 1));

            return result["ok"].ToDouble() == 1;
        }

        // ساخت Indexهای دیتابیس
        public async Task EnsureIndexesAsync()
        {
            // Category Index
            var categories = GetCollection<Category>("Categories");

            var categorySlugIndex = new CreateIndexModel<Category>(
                Builders<Category>.IndexKeys.Ascending(c => c.Slug),
                new CreateIndexOptions
                {
                    Unique = true,
                    Name = "ux_categories_slug"
                }
            );

            await categories.Indexes.CreateOneAsync(categorySlugIndex);

            // Course Index
            var courses = GetCollection<Course>("Courses");

            var courseSlugIndex = new CreateIndexModel<Course>(
                Builders<Course>.IndexKeys.Ascending(c => c.Slug),
                new CreateIndexOptions
                {
                    Unique = true,
                    Name = "ux_courses_slug"
                }
            );

            await courses.Indexes.CreateOneAsync(courseSlugIndex);



            // Product Index
            var products = GetCollection<Product>("Products");

            var productSlugIndex = new CreateIndexModel<Product>(
                Builders<Product>.IndexKeys.Ascending(p => p.Slug),
                new CreateIndexOptions
                {
                    Unique = true,
                    Name = "ux_products_slug"
                }
            );

            await products.Indexes.CreateOneAsync(productSlugIndex);
        }
    }
}
