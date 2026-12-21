using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Interface.Categories.Repositories
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(string id);

        Task<Category?> GetBySlugAsync(string slug);

        Task<IEnumerable<Category>> GetAllAsync();

        Task AddAsync(Category category);

        Task UpdateAsync(Category category);

        Task DeleteAsync(string id);
    }
}
