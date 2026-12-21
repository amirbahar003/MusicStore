using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Application.DTOS.User;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Users.Repository;
using MusicStore.Application.Interface.Users.Services;
using MusicStore.Domain.Enums;

namespace MusicStore.Application.Services.Users
{
    public class UserServices : IUserService
    {

        private readonly IUserRepository _userRepository;

        public UserServices(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();

            return users.Select(user => new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                MobileNumber = user.MobileNumber,
                Role = user.Role,
                IsActive = user.IsActive
            }).ToList();
        }

        public async Task UpdateRoleAsync(string Id,UpdateUserRoleDto userRoleDto)
        {
            var user = await _userRepository.GetByIdAsync(Id);

            if (user == null)
                throw new NotFoundException("User not found.");

            if (userRoleDto.Role != UserRole.Student &&userRoleDto.Role != UserRole.Instructor)
            {
                throw new ArgumentException("Invalid user role.");
            }

            user.Role = userRoleDto.Role;

            await _userRepository.UpdateAsync(user);
        }
    }
}
