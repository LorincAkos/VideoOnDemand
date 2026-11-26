using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace VideoOnDemand.Authentication
{
    public class DatabaseCookieEvents(AppDbContext context) : CookieAuthenticationEvents
    {
        public override async Task ValidatePrincipal(
        CookieValidatePrincipalContext cookieContext)
        {
            string? idClaim = cookieContext.Principal?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idClaim, out var userId))
            {
                await RejectAsync(cookieContext);
                return;
            }

            UserEntity? user = await context.Users
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    user => user.Id == userId,
                    cookieContext.HttpContext.RequestAborted);

            string? cookieRole = cookieContext.Principal?
                .FindFirstValue(ClaimTypes.Role);

            if (
                user is null ||
                !Enum.IsDefined(user.Role) ||
                cookieRole != user.Role.ToString())
            {
                await RejectAsync(cookieContext);
            }
        }

        public override Task RedirectToLogin(
            RedirectContext<CookieAuthenticationOptions> context)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        public override Task RedirectToAccessDenied(
            RedirectContext<CookieAuthenticationOptions> context)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }

        private static async Task RejectAsync(
            CookieValidatePrincipalContext context)
        {
            context.RejectPrincipal();

            await context.HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
