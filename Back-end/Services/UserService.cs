using AphelionBoard.DTOs.User;
using AphelionBoard.Repository;
using Microsoft.AspNetCore.Identity;

namespace AphelionBoard.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<Models.User> _passwordHasher;

        public UserService(IUserRepository userRepository, IPasswordHasher<Models.User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
                return null;

            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<IEnumerable<UserResponseDto>> ListUsersAsync()
        {
            var users = await _userRepository.ListUsersAsync();

            return users.Select(user => new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            });
        }

        public async Task<UserResponseDto> CreateUserAsync(CreateUserDto dto)
        {
            var emailExists = await _userRepository.ExistsByEmailAsync(dto.Email);

            if (emailExists)
                throw new InvalidOperationException("Email already registered.");

            var user = new Models.User
            {
                Name = dto.Name,
                Email = dto.Email,
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            await _userRepository.AddUserAsync(user);

            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<bool> UpdateUserAsync(int id, CreateUserDto dto)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
                return false;

            user.Name = dto.Name;
            user.Email = dto.Email;
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            await _userRepository.UpdateUserAsync(user);

            return true;
        }

        public async Task<bool> UpdateUserAsync(int id, UpdateUserDto dto)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
                return false;

            user.Name = dto.Name!;
            user.Email = dto.Email!;
            user.PasswordHash = dto.Password!;

            await _userRepository.UpdateUserAsync(user);

            return true;
        }

        public async Task<bool> PatchUserAsync(int id, UpdateUserDto dto)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
                return false;

            if (dto.Name != null)
                user.Name = dto.Name;

            if (dto.Email != null)
                user.Email = dto.Email;

            if (dto.Password != null)
                user.PasswordHash =_passwordHasher.HashPassword(user, dto.Password);

            await _userRepository.UpdateUserAsync(user);

            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
                return false;

            await _userRepository.DeleteUserAsync(user);

            return true;
        }
    }
}