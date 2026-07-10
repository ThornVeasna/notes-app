using NotesApi.Models;

namespace NotesApi.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail);
    Task<bool> ExistsAsync(string username, string email);
    Task<int> CreateAsync(User user);
}
