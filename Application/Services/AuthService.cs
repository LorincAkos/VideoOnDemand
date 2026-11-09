using Application.DTOs.Auth;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;


namespace Application.Services
{
    public class AuthService(IAuthRepository authRepository, IPasswordHasher<UserEntity> passwordHasher) : IAuthService
    {
        public async Task<AuthUserDto?> RegisterAsync(RegisterDto dto, CancellationToken ct)
        {
            string displayName = dto.DisplayName.Trim();
            string email = dto.Email.Trim();
            string normalizedEmail = email.ToUpperInvariant();

            UserEntity? existingUser = await authRepository.GetByNormalizedEmailAsync(normalizedEmail, ct);

            if (existingUser is not null)
            {
                return null;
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

            if (!await authRepository.TryAddUserAsync(user, ct))
            {
                return null;
            }

            return new AuthUserDto
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                Role = user.Role.ToString()
            };
        }

        public async Task<AuthUserDto?> LoginAsync(LoginDto dto, CancellationToken ct)
        {
            string normalizedEmail = dto.Email.Trim().ToUpperInvariant();

            UserEntity? user = await authRepository.GetByNormalizedEmailAsync(
                normalizedEmail,
                ct);

            if (user is null
                || string.IsNullOrEmpty(user.PasswordHash)
                || !Enum.IsDefined(typeof(UserRole), user.Role))
            {
                return null;
            }

            PasswordVerificationResult verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

            if (verification == PasswordVerificationResult.Failed)
            {
                return null;
            }

            if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            {
                string passwordHash = passwordHasher.HashPassword(user, dto.Password);

                await authRepository.UpdatePasswordHashAsync(user.Id, passwordHash, ct);
            }

            return new AuthUserDto
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                Role = user.Role.ToString()
            };
        }

        public async Task<AuthUserDto?> GetCurrentUserAsync(int userId, CancellationToken ct)
        {
            UserEntity? user = await authRepository.GetByIdAsync(userId, ct);

            return user is null
                ? null
                : new AuthUserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    DisplayName = user.DisplayName,
                    Role = user.Role.ToString()
                };
        }
    }
}
