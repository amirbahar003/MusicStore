using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Interface.Users.Repository
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByMobileNumberAsync(string mobileNumber);

        Task<User?> GetByEmailAsync(string email);

        Task<User?> GetByIdAsync(string Id);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
    }
}
