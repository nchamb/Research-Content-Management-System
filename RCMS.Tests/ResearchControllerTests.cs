using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Models.Entities;
using RMCS.Controllers;
using RMCS.Data;
using RMCS.Models.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace RMCS.Tests.Controllers
{
    public class ResearchControllerTests
    {
        private RCMSContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<RCMSContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new RCMSContext(options);
        }

        private Research CreateDummyResearch()
        {
            return new Research
            {
                Id = 1,
                Title = "AI in Healthcare",
                Abstract = "Exploring the use of AI in medical diagnosis.",
                Authors = "Philip Ogungbenro",
                PdfFilePath = "/uploads/ai-healthcare.pdf",
                UploadedAt = DateTime.Now,
                UploadedById = 1,
                UploadedBy = new User
                {
                    Id = 1,
                    FullName = "Philip Ogungbenro",
                    Email = "philip@example.com",
                    PasswordHash = "hashed",
                    Role = "Author"
                }
            };
        }

        [Fact]
        public async Task GetAll_ReturnsAllResearches()
        {
            // Arrange
            var context = GetInMemoryContext();
            var dummyResearch = CreateDummyResearch();
            context.Researches.Add(dummyResearch);
            context.SaveChanges();

            var controller = new ResearchController(context);

            // Act
            var result = await controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var items = Assert.IsAssignableFrom<IEnumerable<Research>>(okResult.Value);
            Assert.Single(items);
        }

        [Fact]
        public async Task Get_ReturnsResearchById()
        {
            var context = GetInMemoryContext();
            var dummyResearch = CreateDummyResearch();
            context.Researches.Add(dummyResearch);
            context.SaveChanges();

            var controller = new ResearchController(context);

            var result = await controller.Get(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var research = Assert.IsType<Research>(okResult.Value);
            Assert.Equal(1, research.Id);
        }

        [Fact]
        public async Task Get_ReturnsNotFound_WhenResearchNotExists()
        {
            var context = GetInMemoryContext();
            var controller = new ResearchController(context);

            var result = await controller.Get(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_AddsResearchAndReturnsCreated()
        {
            var context = GetInMemoryContext();
            var controller = new ResearchController(context);

            var research = CreateDummyResearch();
            research.Id = 0; // ensure it's treated as new

            var result = await controller.Create(research);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var returnedResearch = Assert.IsType<Research>(created.Value);
            Assert.NotEqual(0, returnedResearch.Id);
        }

        [Fact]
        public async Task Update_UpdatesResearch_ReturnsNoContent()
        {
            var context = GetInMemoryContext();
            var dummyResearch = CreateDummyResearch();
            context.Researches.Add(dummyResearch);
            context.SaveChanges();

            var controller = new ResearchController(context);

            dummyResearch.Title = "Updated Title";

            var result = await controller.Update(dummyResearch.Id, dummyResearch);

            Assert.IsType<NoContentResult>(result);

            var updated = await context.Researches.FindAsync(dummyResearch.Id);
            Assert.Equal("Updated Title", updated.Title);
        }

        [Fact]
        public async Task Update_ReturnsBadRequest_WhenIdMismatch()
        {
            var context = GetInMemoryContext();
            var controller = new ResearchController(context);
            var dummyResearch = CreateDummyResearch();

            var result = await controller.Update(2, dummyResearch);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Delete_RemovesResearch_ReturnsNoContent()
        {
            var context = GetInMemoryContext();
            var dummyResearch = CreateDummyResearch();
            context.Researches.Add(dummyResearch);
            context.SaveChanges();

            var controller = new ResearchController(context);

            var result = await controller.Delete(dummyResearch.Id);

            Assert.IsType<NoContentResult>(result);
            Assert.Empty(context.Researches);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenIdInvalid()
        {
            var context = GetInMemoryContext();
            var controller = new ResearchController(context);

            var result = await controller.Delete(99);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
