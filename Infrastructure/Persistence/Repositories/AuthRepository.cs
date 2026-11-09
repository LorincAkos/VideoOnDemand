using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class AuthRepository(AppDbContext context) : IAuthRepository
    {
        public Task<UserEntity?> GetByIdAsync(int userId, CancellationToken ct)
        {
            return context.Users
                .AsNoTracking()
                .SingleOrDefaultAsync(user =>
                    user.Id == userId, ct);
        }

        public async Task<UserEntity?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken ct)
        {
            return await context.Users
                .AsNoTracking()
                .SingleOrDefaultAsync(user =>
                    user.NormalizedEmail == normalizedEmail, ct);
        }

        public async Task<bool> TryAddUserAsync(UserEntity user, CancellationToken ct)
        {
            context.Users.Add(user);

            try
            {
                await context.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException exception)
                when (exception.InnerException is SqliteException
                {
                    SqliteExtendedErrorCode: 2067
                })
            {
                context.Entry(user).State = EntityState.Detached;

                UserEntity? existingUser = await GetByNormalizedEmailAsync(user.NormalizedEmail, ct);

                if (existingUser is not null)
                {
                    return false;
                }

                throw;
            }
        }

        public async Task UpdatePasswordHashAsync(int userId, string passwordHash, CancellationToken ct)
        {
            await context.Users
                .Where(user => user.Id == userId)
                .ExecuteUpdateAsync(setters => 
                    setters.SetProperty(user => user.PasswordHash, passwordHash), ct);
        }
    }
}
