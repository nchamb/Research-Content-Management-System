using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RCMS.Controllers;
using RCMS.Data;
using RCMS.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Xunit;

namespace RCMS.Tests
{
    public class CommentsControllerTests
    {
        private RCMSContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<RCMSContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new RCMSContext(options);
        }

        private ILogger<CommentsController> GetMockLogger()
        {
            return new Mock<ILogger<CommentsController>>().Object;
        }

        private async Task GenerateCommentData(RCMSContext context)
        {
            var comments = new List<Comment>
            {
                new Comment
                {
                    Id = 1,
                    Content = "Test comment 1",
                    CommentedAt = DateTime.Now,
                    User = new User { Id = 1, FullName = "User 1" },
                    Research = new Research { Id = 1, Title = "Research 1" }
                },
                new Comment
                {
                    Id = 2,
                    Content = "Test comment 2",
                    CommentedAt = DateTime.Now,
                    User = new User { Id = 2, FullName = "User 2" },
                    Research = new Research { Id = 2, Title = "Research 2" }
                }
            };

            await context.Comments.AddRangeAsync(comments);
            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetAll_ReturnsAllComments()
        {
            // Arrange
            using var context = GetInMemoryContext();
            await GenerateCommentData(context);
            var controller = new CommentsController(context, GetMockLogger());

            // Act
            var result = await controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var comments = Assert.IsAssignableFrom<IEnumerable<Comment>>(okResult.Value);
            Assert.Equal(2, comments.Count());
        }

        [Fact]
        public async Task GetByID_ReturnsCommentByID()
        {
            // Arrange
            using var context = GetInMemoryContext();
            await GenerateCommentData(context);
            var controller = new CommentsController(context, GetMockLogger());

            // Act
            var result = await controller.Get(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var comment = Assert.IsType<Comment>(okResult.Value);
            Assert.Equal(1, comment.Id);
        }

        [Fact]
        public async Task PostComment_ReturnsCommentByID()
        {
            // Arrange
            using var context = GetInMemoryContext();
            var controller = new CommentsController(context, GetMockLogger());

            var comment = new Comment
            {
                Id = 3,
                Content = "Test comment 3",
                CommentedAt = DateTime.Now,
                User = new User { Id = 3, FullName = "User 3" },
                Research = new Research { Id = 3, Title = "User 3" }
            };

            // Act
            var result = await controller.Create(comment);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var createdComment = Assert.IsType<Comment>(createdResult.Value);

            Assert.Equal("Test comment 3", createdComment.Content);
            Assert.True(createdComment.Id > 0);

            var savedComment = await context.Comments.FindAsync(createdComment.Id);
            Assert.NotNull(savedComment);
            Assert.Equal("Test comment 3", savedComment!.Content);
        }

        [Fact]
        public async Task PutEditComment_EditCommentByIDAndReturn204()
        {
            // Arrange
            using var context = GetInMemoryContext();

            // Prepare comment for editing
            var existingComment = new Comment
            {
                Id = 4,
                Content = "This is an example existing comment.",
                CommentedAt = DateTime.Now,
                User = new User { Id = 4, FullName = "User 4" },
                Research = new Research { Id = 4, Title = "Research 4" }
            };
            context.Comments.Add(existingComment);
            await context.SaveChangesAsync();

            context.Entry(existingComment).State = EntityState.Detached; // Need to detach otherwise test throws error for duplicate Id tracking.

            var controller = new CommentsController(context, GetMockLogger());

            // Prepare replacement comment
            var updatedComment = new Comment
            {
                Id = 4,
                Content = "This is an updated comment.",
                CommentedAt = DateTime.Now,
                User = new User { Id = 4, FullName = "User 4" },
                Research = new Research { Id = 4, Title = "Research 4" }
            };

            // Act
            var result = await controller.Update(4, updatedComment);

            // Assert
            Assert.IsType<NoContentResult>(result);

            var commentInDb = await context.Comments.FindAsync(4);
            Assert.NotNull(commentInDb);
            Assert.Equal("This is an updated comment.", commentInDb!.Content);
        }

        [Fact]
        public async Task DeleteComment_RemoveCommentFromDBByID()
        {
            // Arrange
            using var context = GetInMemoryContext();
            await GenerateCommentData(context);
            var controller = new CommentsController(context, GetMockLogger());

            // Act
            var result = await controller.Delete(1);

            // Assert
            Assert.IsType<NoContentResult>(result);

            var deletedComment = await context.Comments.FindAsync(1);
            Assert.Null(deletedComment);
        }
    }
}
