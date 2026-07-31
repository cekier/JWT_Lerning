using JWT_lern.data;
using JWT_lern.DTO.Users;
using JWT_lern.Models;
using JWT_lern.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JWT_lern.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles ="Admin")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        
        private readonly JwtLernDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
       
        public UsersController(JwtLernDbContext context, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager )
        {
            _roleManager = roleManager;
            _context = context;
            _userManager = userManager;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsers()
        {
            var users = _userManager.Users.ToList();
            var result = new List<object>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new
                {
                    id = user.Id,
                    userName = user.UserName,
                    email = user.Email,
                    role = roles.FirstOrDefault()
                });
            }

            return Ok(result);
        }
        [HttpGet("roles")]
        public IActionResult GetRoles()
        {
            var roles = _roleManager.Roles.Select(r => r.Name).ToList();
            return Ok(roles);
        }
        [HttpPost("createUser")]
        public async Task<IActionResult> createUser(CreateUserRequest request)
        {
            var roleExists = await _roleManager.RoleExistsAsync(request.Role);
            if (!roleExists)
                return BadRequest($"Rola '{request.Role}' nie istnieje");

            var user = new AppUser
            {
                UserName = request.UserName,
                Email = request.Email
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors); 

            await _userManager.AddToRoleAsync(user, request.Role);

            return Created();
        }

        [HttpPut("updateUser")]
        public async Task<IActionResult> updateUser(UpdateUserRequest request)
        {
            var user = await _userManager.FindByIdAsync(request.Id);
            if (user is null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(request.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);
                if (!passwordResult.Succeeded)
                    return BadRequest(passwordResult.Errors);
            }

            if (!string.IsNullOrWhiteSpace(request.NewUserName))
                user.UserName = request.NewUserName;

            if (!string.IsNullOrWhiteSpace(request.NewEmail))
                user.Email = request.NewEmail;

            if (!string.IsNullOrWhiteSpace(request.setRole))
            {
                var roleExists = await _roleManager.RoleExistsAsync(request.setRole);
                if (!roleExists)
                    return BadRequest($"Rola '{request.setRole}' nie istnieje");

                var currentRoles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, currentRoles); 
                await _userManager.AddToRoleAsync(user, request.setRole);    
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok();
        }
    }

}
