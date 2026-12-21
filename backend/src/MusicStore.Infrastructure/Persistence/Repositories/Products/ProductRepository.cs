using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MusicStore.Application.Interface.Products.Repositories;
using MusicStore.Domain.Entities;

namespace MusicStore.Infrastructure.Persistence.Repositories.Products
{
    public class ProductRepository : IProductRepository
    {

        private readonly IMongoCollection<Product> _products;

        public ProductRepository(MongoDbContext context)
        {
            _products = context.Database.GetCollection<Product>("Products");
        }
        public async Task CreateAsync(Product product)
        {
            await _products.InsertOneAsync(product);
        }

        public async Task<bool> DecreaseStockAsync(string productId, int quantity)
        {
            var filter = Builders<Product>.Filter.And(
                Builders<Product>.Filter.Eq(p => p.Id, productId),
                Builders<Product>.Filter.Gte(p => p.Stock, quantity)
            );

            var update = Builders<Product>.Update.Inc(
                p => p.Stock,
                -quantity
            );

            var result = await _products.UpdateOneAsync(filter, update);

            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(string Id)
        {
            var result = await _products.DeleteOneAsync(p => p.Id == Id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _products.Find(Builders<Product>.Filter.Empty).ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(string Id)
        {
            return await _products.Find(p => p.Id == Id).FirstOrDefaultAsync();
        }

        public async Task<Product?> GetBySlugAsync(string slug)
        {
            return await _products.Find(p => p.Slug == slug).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(Product product)
        {
            var result = await _products.ReplaceOneAsync(p => p.Id == product.Id,product);

            return result.IsAcknowledged && result.MatchedCount > 0;
        }
    }
}
