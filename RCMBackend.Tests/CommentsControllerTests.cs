using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Controllers;
using RCMS.Data;
using RCMS.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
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
            using var context = GetInMemoryContext();
            await GenerateCommentData(context);
            var controller = new CommentsController(context);

            var result = await controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var comments = Assert.IsAssignableFrom<IEnumerable<Comment>>(okResult.Value);
            Assert.Equal(2, comments.Count());
        }
    }
}
