using Microsoft.Extensions.Configuration;
using Npgsql;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            const string sql = @"SELECT id, name, email, password_hash FROM users WHERE email = @email LIMIT 1";

            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@email", NpgsqlTypes.NpgsqlDbType.Varchar, email);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            var id = reader.GetFieldValue<Guid>(0);
            var name = reader.GetString(1);
            var emailDb = reader.GetString(2);
            var passwordHash = reader.GetString(3);

            return User.FromExisting(id, name, emailDb, passwordHash);
        }
    }
}
