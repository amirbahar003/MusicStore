using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Application.DTOS.User;
using MusicStore.Application.Interface.Users.Services;

namespace MusicStore.API.Controllers.Users
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();

            return Ok(users);
        }

        [HttpPut("{Id}/role")]
        public async Task<IActionResult> UpdateRole([FromRoute] string Id, [FromBody] UpdateUserRoleDto userRoleDto)
        {
            await _userService.UpdateRoleAsync(Id, userRoleDto);

            return Ok(new
            {
                message = "User role updated successfully."
            });
        }

    }
}