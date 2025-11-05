using System;
using System.Threading.Tasks;
using AutoMapper;
using BCrypt.Net;
using static BCrypt.Net.BCrypt;
using Test_Calendar.DTOs;
using Test_Calendar.Models;
using Test_Calendar.Repositories;
using Test_Calendar.Services;

namespace Test_Calendar.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IAuthService _authService;

        public UserService(IUserRepository userRepository, IMapper mapper, IAuthService authService)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _authService = authService;
        }

        public async Task<UserResponseDto> RegisterAsync(UserCreateDto userCreateDto)
        {
            if (await _userRepository.EmailExistsAsync(userCreateDto.Email))
                throw new InvalidOperationException("Email already exists");

            var user = _mapper.Map<User>(userCreateDto);
            user.PasswordHash = HashPassword(userCreateDto.Password);
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.AddAsync(user);

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<TokenResponseDto> LoginAsync(UserLoginDto userLoginDto)
        {
            var user = await _userRepository.GetByEmailAsync(userLoginDto.Email);
            if (user == null)
                throw new UnauthorizedAccessException("Invalid credentials");

            if (!Verify(userLoginDto.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid credentials");

            // Generate JWT token and refresh token
            var accessToken = await _authService.GenerateJwtTokenAsync(user.Email, user.Id.ToString());
            var refreshToken = await _authService.GenerateRefreshTokenAsync();

            return new TokenResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(30)
            };
        }

        public async Task<TokenResponseDto> RefreshTokenAsync(string refreshToken)
        {
            // In a real implementation, validate the refresh token from storage
            // For now, we'll generate a new token pair
            var newAccessToken = await _authService.RefreshTokenAsync("", refreshToken);
            var newRefreshToken = await _authService.GenerateRefreshTokenAsync();

            return new TokenResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(30)
            };
        }

        public async Task<UserResponseDto> GetByIdAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> UpdateAsync(Guid id, UserCreateDto userUpdateDto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            _mapper.Map(userUpdateDto, user);
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            return _mapper.Map<UserResponseDto>(user);
        }
    }
}