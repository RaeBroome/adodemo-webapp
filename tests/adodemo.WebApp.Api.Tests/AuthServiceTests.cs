using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using adodemo.WebApp.Api.Services;
using adodemo.WebApp.Api.Models;

namespace adodemo.WebApp.Api.Tests;

public class AuthServiceTests
{
    private readonly AuthService _authService;
    private readonly Mock<ILogger<AuthService>> _loggerMock;
    
    public AuthServiceTests()
    {
        _loggerMock = new Mock<ILogger<AuthService>>();
        _authService = new AuthService(_loggerMock.Object);
    }
    
    [Fact]
    public async Task Login_WithValidCredentials_ReturnsSuccess()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "demo@adodemo.com",
            Password = "Demo123!"
        };
        
        // Act
        var result = await _authService.LoginAsync(request);
        
        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Token);
        Assert.NotNull(result.User);
        Assert.Equal("demo@adodemo.com", result.User.Email);
    }
    
    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsFailure()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "demo@adodemo.com",
            Password = "wrongpassword"
        };
        
        // Act
        var result = await _authService.LoginAsync(request);
        
        // Assert
        Assert.False(result.Success);
        Assert.Null(result.Token);
        Assert.Equal("Invalid credentials", result.Message);
    }
    
    [Theory]
    [InlineData("", "password")]
    [InlineData("email@test.com", "")]
    [InlineData("", "")]
    public async Task Login_WithMissingFields_ReturnsFailure(string email, string password)
    {
        // Arrange
        var request = new LoginRequest { Email = email, Password = password };
        
        // Act
        var result = await _authService.LoginAsync(request);
        
        // Assert
        Assert.False(result.Success);
    }
    
    [Theory]
    [InlineData("invalid-email")]
    [InlineData("@nodomain.com")]
    [InlineData("missing@domain")]
    public async Task Login_WithInvalidEmailFormat_ReturnsFailure(string email)
    {
        // Arrange
        var request = new LoginRequest { Email = email, Password = "password123" };
        
        // Act
        var result = await _authService.LoginAsync(request);
        
        // Assert
        Assert.False(result.Success);
        Assert.Equal("Invalid email format", result.Message);
    }
    
    [Fact]
    public async Task Register_WithNewUser_ReturnsSuccess()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = $"newuser{Guid.NewGuid():N}@adodemo.com",
            Password = "NewUser123!",
            DisplayName = "New User"
        };
        
        // Act
        var result = await _authService.RegisterAsync(request);
        
        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Token);
    }
    
    [Fact]
    public void ValidateToken_WithValidToken_ReturnsTrue()
    {
        // Arrange
        var token = "this_is_a_valid_token_with_more_than_20_characters";
        
        // Act
        var result = _authService.ValidateToken(token);
        
        // Assert
        Assert.True(result);
    }
    
    [Theory]
    [InlineData("")]
    [InlineData("short")]
    [InlineData(null)]
    public void ValidateToken_WithInvalidToken_ReturnsFalse(string? token)
    {
        // Act
        var result = _authService.ValidateToken(token!);
        
        // Assert
        Assert.False(result);
    }
}
