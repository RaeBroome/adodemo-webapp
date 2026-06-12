using adodemo.WebApp.Api.Models;

namespace adodemo.WebApp.Api.Services;

public interface IUserService
{
    Task<UserInfo?> GetUserByIdAsync(string id);
    Task<IEnumerable<UserInfo>> GetAllUsersAsync();
}

public class UserService : IUserService
{
    private readonly ILogger<UserService> _logger;
    
    public UserService(ILogger<UserService> logger)
    {
        _logger = logger;
    }
    
    public async Task<UserInfo?> GetUserByIdAsync(string id)
    {
        await Task.Delay(50);
        _logger.LogInformation("Getting user by ID: {Id}", id);
        
        return new UserInfo
        {
            Id = id,
            Email = "demo@adodemo.com",
            DisplayName = "Demo User"
        };
    }
    
    public async Task<IEnumerable<UserInfo>> GetAllUsersAsync()
    {
        await Task.Delay(50);
        return new[]
        {
            new UserInfo { Id = "1", Email = "demo@adodemo.com", DisplayName = "Demo User" },
            new UserInfo { Id = "2", Email = "admin@adodemo.com", DisplayName = "Admin User" }
        };
    }
}
