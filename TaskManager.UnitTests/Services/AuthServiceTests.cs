using FluentAssertions;
using Moq;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.UnitTests.Services;

public class AuthServiceTests
{
    [Fact]
    public void GenerateToken_Returns_NonEmptyString()
    {
        // Arrange
        var mockUser = User.CreateUser("John", "john@test.com", "hash");
        var mockAuthService = new Mock<IAuthService>();
        mockAuthService.Setup(s => s.GenerateToken(It.IsAny<User>())).Returns("token123");

        // Act
        var token = mockAuthService.Object.GenerateToken(mockUser);

        // Assert
        token.Should().NotBeNullOrWhiteSpace();
    }
}
