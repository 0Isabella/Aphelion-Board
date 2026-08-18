using Microsoft.AspNetCore.Mvc;
using AphelionBoard.Models;
using AphelionBoard.Services;
using AphelionBoard.DTOs.User;

namespace AphelionBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
    private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> ListUsers()
        {
            var users = await _userService.ListUsersAsync();
            return Ok(users);
        }

        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> CreateUser(CreateUserDto dto)
        {
            var user = await _userService.CreateUserAsync(dto);

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = user.Id },
                user
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserResponseDto>> UpdateUser(int id, CreateUserDto dto)
        {
        var updated = await _userService.UpdateUserAsync(id, dto);

        if (!updated)
            return NotFound();

        var user = await _userService.GetUserByIdAsync(id);

        return Ok(user);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchUser(int id, UpdateUserDto dto)
        {
            var updated = await _userService.PatchUserAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var success = await _userService.DeleteUserAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}