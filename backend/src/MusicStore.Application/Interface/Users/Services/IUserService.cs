using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Application.DTOS.User;


namespace MusicStore.Application.Interface.Users.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseDto>> GetAllAsync();
        Task UpdateRoleAsync(string Id, UpdateUserRoleDto userRoleDto);
    }
}
