using JWT_lern.data;
using JWT_lern.DTO.Auth;
using JWT_lern.Models;
using JWT_lern.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JWT_lern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly JwtLernDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        public AuthController(JwtLernDbContext context, UserManager<AppUser> userManager,ITokenService tokenService)
        {
            _tokenService = tokenService;
            _context = context;
            _userManager = userManager;
        }
        [Authorize]
        [HttpGet("me")]
        
        public async Task<IActionResult> Me()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return Unauthorized();


            var roles = await _userManager.GetRolesAsync(user);


            return Ok(new
            {
                username = user.UserName,
                email = user.Email,
                role = roles.FirstOrDefault()
            });
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var user = new AppUser
            {   
                UserName = request.UserName,
                Email = request.Email,
                
                

            };
            
            var result = await _userManager.CreateAsync(user, request.Password);
          
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            await _userManager.AddToRoleAsync(user, "User");
            return Created();
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                return Unauthorized("invalid email or password");

            }
            var passwordCheck = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!passwordCheck)
            {
                
                return Unauthorized("invalid email or password");
            }
            var refreshToken = _tokenService.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                return BadRequest(updateResult.Errors);
            }

            var accessToken = await _tokenService.GenerateToken(user);
            Response.Cookies.Append("access_token", accessToken,new CookieOptions
            {
                HttpOnly =true,
                Secure =false,
                SameSite= SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddMinutes(15)

            });
            Response.Cookies.Append("refresh_token", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(7)
            });
            var roles = await _userManager.GetRolesAsync(user);
            return Ok(new
            {
                loggedIn = "true"


            });
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken = Request.Cookies["refresh_token"];
            if (string.IsNullOrEmpty(refreshToken))
                return Unauthorized();

            var user = _userManager.Users.FirstOrDefault(x =>
                x.RefreshToken == refreshToken ||
                (x.PreviousRefreshToken == refreshToken && x.PreviousRefreshTokenExpiryTime > DateTime.UtcNow));

            if (user is null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                return Unauthorized();

            var accessToken = await _tokenService.GenerateToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken();

            user.PreviousRefreshToken = user.RefreshToken;
            user.PreviousRefreshTokenExpiryTime = DateTime.UtcNow.AddSeconds(10);

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _userManager.UpdateAsync(user);

            Response.Cookies.Append("access_token", accessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddMinutes(15)
            });
            Response.Cookies.Append("refresh_token", newRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            return Ok(new { loggedIn = "true" });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> logout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user =await _userManager.FindByIdAsync(userId);
            

            if(user is null)
            {
                return Unauthorized();
            }
            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = DateTime.MinValue;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            Response.Cookies.Delete("access_token");
            Response.Cookies.Delete("refresh_token");

            return Ok();


        }
        [HttpPost("changePassword")]
        public async Task<IActionResult> changePassword(ChangePasswordRequest request)
        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            
            if (user is null)
            {
                return Unauthorized();

            }
            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok();

        }
        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> forgotPassword(ForgotPasswordRequest request)
        {

            
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
            {
                return NotFound();

            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
           
            return Ok(new
            {
                token=token
            });

        }
        [HttpPost("resetPassword")]
        public async Task<IActionResult> ResetPassword(
    ResetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                return BadRequest();
            }


            var result = await _userManager.ResetPasswordAsync(
                user,
                request.Token,
                request.NewPassword
            );


            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }


            return Ok();
        }

    }
    
}
