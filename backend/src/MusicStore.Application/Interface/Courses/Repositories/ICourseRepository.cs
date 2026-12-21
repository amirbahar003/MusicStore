using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Application.DTOS.Courses;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Interface.Courses.Repositories
{
    public interface ICourseRepository
    {
        Task<Course?> GetByIdAsync(string id);

        Task<Course?> GetBySlugAsync(string slug);
        Task<bool> ExistsByCategoryIdAsync(string categoryId);
        Task<IEnumerable<Course>> GetAllAsync();
        Task<(IEnumerable<Course> Items, long TotalItems)> GetPagedAsync(CoursePaginationRequestDto request);
        Task AddAsync(Course course);

        Task UpdateAsync(Course course);

        Task DeleteAsync(string id);
    }
}
