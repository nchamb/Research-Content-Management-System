using Microsoft.AspNetCore.Mvc;
using Moq;
using RCMS.Controllers;
using RCMS.DTOs;
using RCMS.Services;
using Xunit;

namespace RCMS.Tests
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _mockAuthService;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _mockAuthService = new Mock<IAuthService>();
            _controller = new AuthController(_mockAuthService.Object);
        }

        [Fact]
        public async Task Login_ReturnsOK_WhenValidCredentials()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "test@email.com",
                Password = "testpassword"
            };

            var authResponse = new AuthResponseDto
            {
                Token = "test-token",
                Email = "test@email.com",
                FullName = "Test User",
                Role = "User"
            };

            _mockAuthService.Setup(x => x.LoginAsync(loginDto))
                           .ReturnsAsync(authResponse);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AuthResponseDto>(okResult.Value);
            Assert.Equal("test-token", response.Token);
            Assert.Equal("test@email.com", response.Email);
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenInvalidCredentials()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "wrong@email.com",
                Password = "wrongpassword"
            };

            _mockAuthService.Setup(x => x.LoginAsync(loginDto))
                           .ReturnsAsync((AuthResponseDto?)null);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            Assert.IsType<UnauthorizedResult>(result);
        }
    }
}