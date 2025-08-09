using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMBackend.Controllers;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Models.Entities;

namespace RCMS.Tests
{
    public class TagsControllerTests
    {
        private RCMSContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<RCMSContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new RCMSContext(options);
        }

        private static TagCreateDto CreateDummyTagDto() =>
            new TagCreateDto { Name = "TestTag" };

        [Fact]
        public async Task PostTag_ShouldCreateTag()
        {
            var context = GetInMemoryContext();
            var controller = new TagsController(context);
            var dto = CreateDummyTagDto();

            var result = await controller.PostTag(dto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<TagReadDto>(okResult.Value.GetType().GetProperty("data")?.GetValue(okResult.Value));
            Assert.Equal(dto.Name, response.Name);
        }

        [Fact]
        public async Task GetTag_ShouldReturnTag_WhenExists()
        {
            var context = GetInMemoryContext();
            var tag = new Tag { Name = "SampleTag" };
            context.Tags.Add(tag);
            await context.SaveChangesAsync();

            var controller = new TagsController(context);
            var result = await controller.GetTag(tag.Id);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var dto = Assert.IsType<TagReadDto>(okResult.Value);
            Assert.Equal(tag.Name, dto.Name);
        }

        [Fact]
        public async Task PutTag_ShouldUpdateTagName()
        {
            var context = GetInMemoryContext();
            var tag = new Tag { Name = "OldName" };
            context.Tags.Add(tag);
            await context.SaveChangesAsync();

            var controller = new TagsController(context);
            var updateDto = new TagUpdateDto { Name = "NewName" };

            var result = await controller.PutTag(tag.Id, updateDto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var updated = await context.Tags.FindAsync(tag.Id);
            Assert.Equal("NewName", updated.Name);
        }

        [Fact]
        public async Task DeleteTag_ShouldRemoveTag()
        {
            var context = GetInMemoryContext();
            var tag = new Tag { Name = "DeleteMe" };
            context.Tags.Add(tag);
            await context.SaveChangesAsync();

            var controller = new TagsController(context);
            var result = await controller.DeleteTag(tag.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.DoesNotContain(context.Tags, t => t.Id == tag.Id);
        }
    }
}
