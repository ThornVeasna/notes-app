using Dapper;
using NotesApi.Data;
using NotesApi.Models;

namespace NotesApi.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM dbo.Users WHERE Id = @Id";
        return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM dbo.Users WHERE Username = @Value OR Email = @Value";
        return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Value = usernameOrEmail });
    }

    public async Task<bool> ExistsAsync(string username, string email)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT COUNT(1) FROM dbo.Users WHERE Username = @Username OR Email = @Email";
        var count = await connection.ExecuteScalarAsync<int>(sql, new { Username = username, Email = email });
        return count > 0;
    }

    public async Task<int> CreateAsync(User user)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO dbo.Users (Username, Email, PasswordHash, CreatedAt)
            OUTPUT INSERTED.Id
            VALUES (@Username, @Email, @PasswordHash, @CreatedAt)";
        return await connection.ExecuteScalarAsync<int>(sql, user);
    }
}
