using NotesApi.Models;
using NotesApi.Repositories;

namespace NotesApi.Data;

public static class DbSeeder
{
    private const string SampleUsername = "veasna";
    private const string SampleEmail = "veasna@gmail.com";
    private const string SamplePassword = "Pa$$0rd#";

    public static async Task SeedAsync(IServiceProvider services, ILogger logger)
    {
        using var scope = services.CreateScope();
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        try
        {
            if (await userRepository.ExistsAsync(SampleUsername, SampleEmail))
            {
                return;
            }

            var user = new User
            {
                Username = SampleUsername,
                Email = SampleEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(SamplePassword),
                CreatedAt = DateTime.UtcNow
            };

            await userRepository.CreateAsync(user);
            logger.LogInformation("Seeded sample user '{Username}'.", SampleUsername);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not seed sample user.");
        }
    }
}
