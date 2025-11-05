using System.Security.Claims;
using System.Threading.Tasks;

namespace Test_Calendar.Services
{
    public interface IAuthService
    {
        Task<string> GenerateJwtTokenAsync(string email, string userId);
        Task<string> GenerateRefreshTokenAsync();
        Task<ClaimsPrincipal> GetPrincipalFromExpiredTokenAsync(string token);
        Task<bool> ValidateTokenAsync(string token);
        Task<string> RefreshTokenAsync(string expiredToken, string refreshToken);
    }
}