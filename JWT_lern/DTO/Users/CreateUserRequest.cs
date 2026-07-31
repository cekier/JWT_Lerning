using Microsoft.AspNetCore.Identity;

namespace JWT_lern.DTO.Users
{
    public class CreateUserRequest
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        
     
    }
}
