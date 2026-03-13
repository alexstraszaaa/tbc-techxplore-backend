using Declaration.Application.DTOs;
using Declaration.Application.Exceptions;
using Declaration.Application.Interfaces;
using Declaration.Domain.Entity.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        UserManager<AppUser> userManager,
        IJwtTokenService jwtTokenService)
        {
            var user = await userManager.FindByNameAsync(request.Email)
                       ?? await userManager.FindByEmailAsync(request.Email);

            if (user is null || !user.IsActive)
            {
                throw new NotFoundException("User not found");
            }

            var valid = await userManager.CheckPasswordAsync(user, request.Password);
            if (!valid)
            {
                throw new UnauthorizedAppException("Incorrect email or password.");
            }

            var roles = await userManager.GetRolesAsync(user);
            var token = jwtTokenService.CreateToken(user, roles);

            return Ok(new { accessToken = token });
        }
    }
}
