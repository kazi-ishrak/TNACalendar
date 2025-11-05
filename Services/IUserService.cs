using System;
using System.Threading.Tasks;
using Test_Calendar.DTOs;

namespace Test_Calendar.Services
{
    public interface IUserService
    {
        Task<UserResponseDto> RegisterAsync(UserCreateDto userCreateDto);
        Task<TokenResponseDto> LoginAsync(UserLoginDto userLoginDto);
        Task<TokenResponseDto> RefreshTokenAsync(string refreshToken);
        Task<UserResponseDto> GetByIdAsync(Guid id);
        Task<UserResponseDto> UpdateAsync(Guid id, UserCreateDto userUpdateDto);
    }
}