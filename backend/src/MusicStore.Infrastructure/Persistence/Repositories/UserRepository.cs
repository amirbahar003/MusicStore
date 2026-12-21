using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MusicStore.Application.Interface.Users.Repository;
using MusicStore.Domain.Entities;

namespace MusicStore.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {

        private readonly IMongoCollection<User> _users;

        public UserRepository(MongoDbContext context)
        {
            _users = context.Database.GetCollection<User>("Users");
        }
        public async Task AddAsync(User user)
        {
            await _users.InsertOneAsync(user);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _users.Find(_ => true).ToListAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _users.Find(x => x.Email == email).FirstOrDefaultAsync();
        }

        public async Task<User?> GetByIdAsync(string Id)
        {

            return await _users.Find(x => x.Id == Id).FirstOrDefaultAsync();
        }

        public async Task<User?> GetByMobileNumberAsync(string mobileNumber)
        {
            return await _users.Find(x => x.MobileNumber == mobileNumber).FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(User user)
        {
            await _users.ReplaceOneAsync(x => x.Id == user.Id,user);
        }
    }
}
