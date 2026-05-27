using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _connectionString;

        public TaskRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<Domain.Entities.Task> CreateAsync(Domain.Entities.Task task)
        {
            const string sql = @"INSERT INTO tasks (id, user_id, title, description, due_date)
VALUES (@id, @user_id, @title, @description, @due_date)";

            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Uuid, task.Id == Guid.Empty ? Guid.NewGuid() : task.Id);
            cmd.Parameters.AddWithValue("@user_id", NpgsqlDbType.Uuid, task.UserId);
            cmd.Parameters.AddWithValue("@title", NpgsqlDbType.Varchar, task.Title ?? string.Empty);
            cmd.Parameters.AddWithValue("@description", NpgsqlDbType.Text, (object?)task.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@due_date", NpgsqlDbType.Timestamp, task.DueDate);

            await cmd.ExecuteNonQueryAsync();

            return task;
        }

        public async Task<Domain.Entities.Task?> GetByIdAsync(Guid id)
        {
            const string sql = @"SELECT id, user_id, title, description, due_date FROM tasks WHERE id = @id LIMIT 1";

            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Uuid, id);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            var task = new Domain.Entities.Task
            {
                Id = reader.GetFieldValue<Guid>(0),
                UserId = reader.GetFieldValue<Guid>(1),
                Title = reader.IsDBNull(2) ? null : reader.GetString(2),
                Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                DueDate = reader.GetFieldValue<DateTime>(4)
            };

            return task;
        }

        public async Task<List<Domain.Entities.Task>> GetByUserIdAsync(Guid userId)
        {
            const string sql = @"SELECT id, user_id, title, description, due_date FROM tasks WHERE user_id = @user_id";

            var result = new List<Domain.Entities.Task>();

            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user_id", NpgsqlDbType.Uuid, userId);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var task = new Domain.Entities.Task
                {
                    Id = reader.GetFieldValue<Guid>(0),
                    UserId = reader.GetFieldValue<Guid>(1),
                    Title = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                    DueDate = reader.GetFieldValue<DateTime>(4)
                };
                result.Add(task);
            }

            return result;
        }

        public async Task<bool> UpdateAsync(Domain.Entities.Task task)
        {
            const string sql = @"UPDATE tasks SET title = @title, description = @description, due_date = @due_date WHERE id = @id";

            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Uuid, task.Id);
            cmd.Parameters.AddWithValue("@title", NpgsqlDbType.Varchar, task.Title ?? string.Empty);
            cmd.Parameters.AddWithValue("@description", NpgsqlDbType.Text, (object?)task.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@due_date", NpgsqlDbType.Timestamp, task.DueDate);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            const string sql = @"DELETE FROM tasks WHERE id = @id";

            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Uuid, id);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }
    }
}
