using Application.DTOs.Auth;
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
    AppDbContext context,
    IPasswordHasher<UserEntity> passwordHasher) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet("Csrf")]
        public IActionResult Csrf([FromServices] IAntiforgery antiforgery)
        {
            var tokens = antiforgery.GetAndStoreTokens(HttpContext);

            Response.Headers.CacheControl = "no-store";

            return Ok(new
            {
                token = tokens.RequestToken
            });
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("Register")]
        public async Task<ActionResult<AuthUserDto>> Register(
            RegisterDto dto,
            CancellationToken cancellationToken)
        {
            string displayName = dto.DisplayName.Trim();
            string email = dto.Email.Trim();
            string normalizedEmail = email.ToUpperInvariant();


            if (await context.Users.AnyAsync(
                user => user.NormalizedEmail == normalizedEmail,
                cancellationToken))
            {
                return Conflict(new
                {
                    message = "An account with this email already exists."
                });
            }

            UserEntity user = new()
            {
                Email = email,
                DisplayName = displayName,
                NormalizedEmail = normalizedEmail,
                Role = UserRole.User
            };

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                dto.Password);

            context.Users.Add(user);

            try
            {
                await context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Handle simultaneous registrations with the same email.
                context.ChangeTracker.Clear();

                if (await context.Users.AnyAsync(
                    existing => existing.NormalizedEmail == normalizedEmail,
                    cancellationToken))
                {
                    return Conflict(new
                    {
                        message = "An account with this email already exists."
                    });
                }

                throw;
            }

            await SignInUserAsync(user);

            return Ok(ToDto(user));
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("Login")]
        public async Task<ActionResult<AuthUserDto>> Login(
            LoginDto dto,
            CancellationToken cancellationToken)
        {
            string normalizedEmail = dto.Email.Trim().ToUpperInvariant();

            UserEntity? user = await context.Users.SingleOrDefaultAsync(
                user => user.NormalizedEmail == normalizedEmail,
                cancellationToken);

            if (
                user is null ||
                string.IsNullOrEmpty(user.PasswordHash) ||
                !Enum.IsDefined(typeof(UserRole), user.Role))
            {
                return Unauthorized(new
                {
                    message = "Incorrect email or password."
                });
            }

            PasswordVerificationResult verification = passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password);

            if (verification == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    message = "Incorrect email or password."
                });
            }

            if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = passwordHasher.HashPassword(
                    user,
                    dto.Password);

                await context.SaveChangesAsync(cancellationToken);
            }

            await SignInUserAsync(user);

            return Ok(ToDto(user));
        }

        [Authorize]
        [HttpGet("Me")]
        public async Task<ActionResult<AuthUserDto>> Me(
            CancellationToken cancellationToken)
        {
            Response.Headers.CacheControl = "no-store";

            int userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            UserEntity? user = await context.Users
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    user => user.Id == userId,
                    cancellationToken);

            if (user is null)
            {
                return Unauthorized();
            }

            return Ok(ToDto(user));
        }

        [Authorize]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return NoContent();
        }

        private async Task SignInUserAsync(UserEntity user)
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
