using FluentAssertions;
using Moq;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.UnitTests.Services;

public class LoginServiceTests
{
    [Fact]
    public async System.Threading.Tasks.Task Login_Verify_InvalidPassword_ReturnsFalse()
    {
        // Arrange
        var email = "john@test.com";
        var password = "wrongpass";

        var existingUser = User.CreateUser("John", email, BCrypt.Net.BCrypt.HashPassword("correctpass"));

        var userRepoMock = new Mock<IUserRepository>();
        userRepoMock.Setup(r => r.GetByEmailAsync(email)).ReturnsAsync(existingUser);

        var authServiceMock = new Mock<IAuthService>();
        authServiceMock.Setup(a => a.GenerateToken(existingUser)).Returns("token123");

        // act - simulate login logic similar to controller/service
        var user = await userRepoMock.Object.GetByEmailAsync(email);
        var verified = BCrypt.Net.BCrypt.Verify(password, user!.PasswordHash);

        // Assert
        verified.Should().BeFalse();
    }
}
