using JWT_lern.Models;
using Microsoft.AspNetCore.Identity;

namespace JWT_lern.Services
{
    public interface ITokenService
    {

        Task<string> GenerateToken(AppUser user);
        string GenerateRefreshToken();

    }
}
