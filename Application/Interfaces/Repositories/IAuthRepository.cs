using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IAuthRepository
    {
        Task<UserEntity?> GetByIdAsync(int userId, CancellationToken ct);
        Task<UserEntity?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken ct);
        Task<bool> TryAddUserAsync(UserEntity user, CancellationToken ct);
        Task UpdatePasswordHashAsync(int userId, string passwordHash, CancellationToken ct);
    }
}
