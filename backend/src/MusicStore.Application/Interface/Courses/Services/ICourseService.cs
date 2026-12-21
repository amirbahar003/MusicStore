using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Application.DTOS.Common;
using MusicStore.Application.DTOS.Courses;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Interface.Courses.Services
{
    public interface ICourseService
    {

        Task<CourseResponseDto?> GetByIdAsync(string Id);

        Task<CourseResponseDto?> GetBySlugAsync(string slug);

        Task<IEnumerable<CourseResponseDto>> GetAllAsync();
        Task<PagedResultDto<CourseResponseDto>> GetPagedAsync(CoursePaginationRequestDto request);

        Task<CourseResponseDto> AddAsync(CreateCourseDto courseDto);

        Task<CourseResponseDto> UpdateAsync(string Id,UpdateCourseDto courseDto);

        Task DeleteAsync(string Id);
    }
}
