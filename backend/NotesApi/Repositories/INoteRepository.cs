using NotesApi.Models;

namespace NotesApi.Repositories;

public class NoteQueryOptions
{
    public string? Search { get; set; }
    public string SortBy { get; set; } = "UpdatedAt"; // Title | CreatedAt | UpdatedAt
    public bool Descending { get; set; } = true;
}

public interface INoteRepository
{
    Task<IEnumerable<Note>> GetAllForUserAsync(int userId, NoteQueryOptions options);
    Task<Note?> GetByIdAsync(int id, int userId);
    Task<int> CreateAsync(Note note);
    Task<bool> UpdateAsync(Note note);
    Task<bool> DeleteAsync(int id, int userId);
}
