using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Controllers;
using RCMS.Data;
using RCMS.Models.Entities;
using Xunit;

namespace RCMS.Tests
{
    public class UsersControllerTests
    {
        private RCMSContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<RCMSContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new RCMSContext(options);
        }

        private async Task GenerateUserData(RCMSContext context)
        {
            var users = new List<User>
            {
                new User
                {
                    Id = 1,
                    FullName = "Test User",
                    Email = "user@test.com",
                    PasswordHash = "usertestpassword",
                    Role = "User"
                },
                new User
                {
                    Id = 2,
                    FullName = "Test Admin",
                    Email = "admin@test.com",
                    PasswordHash = "admintestpassword",
                    Role = "Admin"
                }
            };

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetAll_ReturnsAllUsers()
        {
            // Arrange
            using var context = GetInMemoryContext();
            await GenerateUserData(context);
            var controller = new UsersController(context);

            // Act
            var result = await controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var users = Assert.IsAssignableFrom<IEnumerable<User>>(okResult.Value);
            Assert.Equal(2, users.Count());
        }

        [Fact]
        public async Task GetByID_ReturnsUserByID()
        {
            // Arrange
            using var context = GetInMemoryContext();
            await GenerateUserData(context);
            var controller = new UsersController(context);

            // Act
            var result = await controller.Get(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var user = Assert.IsType<User>(okResult.Value);
            Assert.Equal(1, user.Id);
            Assert.Equal("Test User", user.FullName);
        }

        [Fact]
        public async Task PutUser_UpdatesExistingUser()
        {
            // Arrange
            using var context = GetInMemoryContext();

            var existingUser = new User
            {
                Id = 3,
                FullName = "Test Update",
                Email = "update@test.com",
                PasswordHash = "updatehashedpassword",
                Role = "User"
            };
            context.Users.Add(existingUser);
            await context.SaveChangesAsync();

            context.Entry(existingUser).State = EntityState.Detached;

            var controller = new UsersController(context);

            var updatedUser = new User
            {
                Id = 3,
                FullName = "Test Update Updated",
                Email = "updated@test.com",
                PasswordHash = "updatehashedpassword",
                Role = "Admin"
            };

            // Act
            var result = await controller.Update(3, updatedUser);

            // Assert
            Assert.IsType<NoContentResult>(result);

            var userInDb = await context.Users.FindAsync(3);
            Assert.NotNull(userInDb);
            Assert.Equal("Test Update Updated", userInDb!.FullName);
            Assert.Equal("updated@test.com", userInDb.Email);
            Assert.Equal("Admin", userInDb.Role);
        }

        [Fact]
        public async Task PutUser_ReturnsBadRequest_WhenIdMismatch()
        {
            // Arrange
            using var context = GetInMemoryContext();
            var controller = new UsersController(context);

            var user = new User { Id = 2, FullName = "Missing User" };

            // Act
            var result = await controller.Update(1, user); // ID mismatch

            // Assert
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task DeleteUser_TestAfterDelete()
        {
            // Arrange
            using var context = GetInMemoryContext();
            await GenerateUserData(context);
            var controller = new UsersController(context);

            // Act
            var result = await controller.Delete(1);

            // Assert
            Assert.IsType<NoContentResult>(result);

            var deletedUser = await context.Users.FindAsync(1);
            Assert.Null(deletedUser);
        }
    }
}