using Application.DTOs.Auth;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(
    IAuthService authService,
    AppDbContext context,
    IPasswordHasher<UserEntity> passwordHasher) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet("Csrf")]
        public IActionResult Csrf([FromServices] IAntiforgery antiforgery)
        {
            AntiforgeryTokenSet tokens = antiforgery.GetAndStoreTokens(HttpContext);

            Response.Headers.CacheControl = "no-store";

            return Ok(new
            {
                token = tokens.RequestToken
            });
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("Register")]
        public async Task<ActionResult> Register(RegisterDto dto, CancellationToken ct)
        {
            AuthUserDto? user = await authService.RegisterAsync(dto, ct);

            if (user is null)
            {
                return Conflict(new
                {
                    message = "An account with this email already exists."
                });
            }

            await SignInUserAsync(user);

            return Ok(user);
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("Login")]
        public async Task<ActionResult> Login(LoginDto dto, CancellationToken ct)
        {
            AuthUserDto? user = await authService.LoginAsync(dto, ct);

            if (user is null)
            {
                return Unauthorized(new
                {
                    message = "Incorrect email or password."
                });
            }

            await SignInUserAsync(user);

            return Ok(user);
        }

        [Authorize]
        [HttpGet("Me")]
        public async Task<ActionResult<AuthUserDto>> Me(
            CancellationToken ct)
        {
            Response.Headers.CacheControl = "no-store";

            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int userId))
            {
                return Unauthorized();
            }

            AuthUserDto? user = await authService.GetCurrentUserAsync(userId, ct);

            if (user is null)
            {
                return Unauthorized();
            }

            return Ok(user);
        }

        [Authorize]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return NoContent();
        }

        private async Task SignInUserAsync(AuthUserDto user)
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.DisplayName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

            ClaimsIdentity identity = new(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    IsPersistent = false,
                    AllowRefresh = true
                });
        }

        private static AuthUserDto ToDto(UserEntity user)
        {
            return new AuthUserDto
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                Role = user.Role.ToString()
            };
        }
    }
}
