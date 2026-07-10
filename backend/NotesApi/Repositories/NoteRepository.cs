using Dapper;
using NotesApi.Data;
using NotesApi.Models;

namespace NotesApi.Repositories;

public class NoteRepository : INoteRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    // Whitelist to prevent SQL injection via sort column
    private static readonly Dictionary<string, string> SortColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Title"] = "Title",
        ["CreatedAt"] = "CreatedAt",
        ["UpdatedAt"] = "UpdatedAt"
    };

    public NoteRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Note>> GetAllForUserAsync(int userId, NoteQueryOptions options)
    {
        using var connection = _connectionFactory.CreateConnection();

        var column = SortColumns.TryGetValue(options.SortBy, out var mapped) ? mapped : "UpdatedAt";
        var direction = options.Descending ? "DESC" : "ASC";

        var sql = $@"
            SELECT * FROM dbo.Notes
            WHERE UserId = @UserId
              AND (@Search IS NULL OR Title LIKE '%' + @Search + '%' OR Content LIKE '%' + @Search + '%')
            ORDER BY {column} {direction}";

        return await connection.QueryAsync<Note>(sql, new { UserId = userId, Search = options.Search });
    }

    public async Task<Note?> GetByIdAsync(int id, int userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM dbo.Notes WHERE Id = @Id AND UserId = @UserId";
        return await connection.QuerySingleOrDefaultAsync<Note>(sql, new { Id = id, UserId = userId });
    }

    public async Task<int> CreateAsync(Note note)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO dbo.Notes (UserId, Title, Content, CreatedAt, UpdatedAt)
            OUTPUT INSERTED.Id
            VALUES (@UserId, @Title, @Content, @CreatedAt, @UpdatedAt)";
        return await connection.ExecuteScalarAsync<int>(sql, note);
    }

    public async Task<bool> UpdateAsync(Note note)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            UPDATE dbo.Notes
            SET Title = @Title, Content = @Content, UpdatedAt = @UpdatedAt
            WHERE Id = @Id AND UserId = @UserId";
        var rows = await connection.ExecuteAsync(sql, note);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "DELETE FROM dbo.Notes WHERE Id = @Id AND UserId = @UserId";
        var rows = await connection.ExecuteAsync(sql, new { Id = id, UserId = userId });
        return rows > 0;
    }
}
