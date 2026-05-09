using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shopping.DTOs.User;
using Shopping.Models;
using Shopping.Services;

namespace Shopping.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController(UserManager<AppUser> userManager, IConfiguration config, ITokenService tokenService) : Controller
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.Fullname,
            };

            var result = await userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("User created");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto model)
        {
            var user = await userManager.FindByEmailAsync(model.Email);

            if (user == null)
                return Unauthorized();

            var validPassword = await userManager.CheckPasswordAsync(user, model.Password);

            if (!validPassword)
                return Unauthorized();

            var token = tokenService.GenerateToken(user);

            return Ok(new { token });
        }

    }
}
