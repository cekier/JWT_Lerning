using Microsoft.AspNetCore.Identity;

namespace JWT_lern.Models
{
    public class AppUser : IdentityUser
    {
        public string ?RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public string? PreviousRefreshToken { get; set; }
        public DateTime? PreviousRefreshTokenExpiryTime { get; set; }
    }
}
