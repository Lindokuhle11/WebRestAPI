using WebRestAPI.Application.DTOs.UsersDTOs;

namespace WebRestAPI.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();

        Task<UserResponseDto?> GetUserByIdAsync(int id);

        Task<UserResponseDto?> CreateUserAsync(CreateUserDto dto);

        Task<UserResponseDto?> UpdateUserAsync(int id, UpdateUserDto dto);

        Task<bool> DeleteUserAsync(int id);
    }
}