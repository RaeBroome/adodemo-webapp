using adodemo.WebApp.Api.Models;
using System.Text.RegularExpressions;

namespace adodemo.WebApp.Api.Services;

public class AuthService : IAuthService
{
    private readonly ILogger<AuthService> _logger;
    private static readonly Dictionary<string, (string Password, string DisplayName)> _users = new()
    {
        ["demo@adodemo.com"] = ("Demo123!", "Demo User")
    };
    
    public AuthService(ILogger<AuthService> logger)
    {
        _logger = logger;
    }
    
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        await Task.Delay(100); // Simulate async operation
        
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return new LoginResponse { Success = false, Message = "Email and password are required" };
        }
        
        if (!IsValidEmail(request.Email))
        {
            return new LoginResponse { Success = false, Message = "Invalid email format" };
        }
        
        if (_users.TryGetValue(request.Email.ToLower(), out var userData) && userData.Password == request.Password)
        {
            _logger.LogInformation("User {Email} logged in successfully", request.Email);
            return new LoginResponse
            {
                Success = true,
                Token = GenerateToken(),
                User = new UserInfo
                {
                    Id = Guid.NewGuid().ToString(),
                    Email = request.Email,
                    DisplayName = userData.DisplayName
                }
            };
        }
        
        _logger.LogWarning("Failed login attempt for {Email}", request.Email);
        return new LoginResponse { Success = false, Message = "Invalid credentials" };
    }
    
    public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
    {
        await Task.Delay(100);
        
        if (!IsValidEmail(request.Email))
        {
            return new LoginResponse { Success = false, Message = "Invalid email format" };
        }
        
        if (_users.ContainsKey(request.Email.ToLower()))
        {
            return new LoginResponse { Success = false, Message = "User already exists" };
        }
        
        _users[request.Email.ToLower()] = (request.Password, request.DisplayName);
        _logger.LogInformation("New user registered: {Email}", request.Email);
        
        return new LoginResponse
        {
            Success = true,
            Token = GenerateToken(),
            User = new UserInfo
            {
                Id = Guid.NewGuid().ToString(),
                Email = request.Email,
                DisplayName = request.DisplayName
            }
        };
    }
    
    public async Task<bool> RequestPasswordResetAsync(string email)
    {
        await Task.Delay(100);
        
        if (_users.ContainsKey(email.ToLower()))
        {
            _logger.LogInformation("Password reset requested for {Email}", email);
            // In production, send email with reset link
            return true;
        }
        
        return false;
    }
    
    public async Task<bool> ResetPasswordAsync(string token, string newPassword)
    {
        await Task.Delay(100);
        // In production, validate token and update password
        _logger.LogInformation("Password reset completed");
        return true;
    }
    
    public bool ValidateToken(string token)
    {
        // Simplified validation - in production use JWT validation
        return !string.IsNullOrEmpty(token) && token.Length > 20;
    }
    
    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
    
    private static string GenerateToken()
    {
        return Convert.ToBase64String(Guid.NewGuid().ToByteArray()) + 
               Convert.ToBase64String(Guid.NewGuid().ToByteArray());
    }
}
