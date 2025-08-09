using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Controllers;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Models.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using RCMS.Profiles;

namespace RCMS.Tests
{
    public class ResearchControllerTests
    {
        private readonly IMapper _mapper;

        public ResearchControllerTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ResearchProfile>();
            });
            _mapper = config.CreateMapper();
        }

        private RCMSContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<RCMSContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new RCMSContext(options);
        }

        private static Research CreateDummyResearch()
        {
            return new Research
            {
                Id = 1,
                Title = "AI in Healthcare",
                Abstract = "Exploring AI in medical diagnosis.",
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
            var context = GetInMemoryContext();
            context.Researches.Add(CreateDummyResearch());
            await context.SaveChangesAsync();

            var controller = new ResearchController(context, _mapper);

            var result = await controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var items = Assert.IsAssignableFrom<IEnumerable<ResearchDto>>(okResult.Value);
            Assert.Single(items);
        }

        [Fact]
        public async Task Get_ReturnsResearchById()
        {
            var context = GetInMemoryContext();
            context.Researches.Add(CreateDummyResearch());
            await context.SaveChangesAsync();

            var controller = new ResearchController(context, _mapper);

            var result = await controller.Get(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var research = Assert.IsType<ResearchDto>(okResult.Value);
            Assert.Equal(1, research.Id);
        }

        [Fact]
        public async Task Create_AddsResearchAndReturnsCreated()
        {
            var context = GetInMemoryContext();
            var controller = new ResearchController(context, _mapper);

            var dto = new CreateResearchDto
            {
                Title = "New Research",
                Abstract = "New abstract",
                Authors = "John Doe",
                UploadedById = 1
            };

            var result = await controller.Create(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var returnedResearch = Assert.IsType<ResearchDto>(created.Value);
            Assert.NotEqual(0, returnedResearch.Id);
        }

        [Fact]
        public async Task Update_UpdatesResearch_ReturnsNoContent()
        {
            var context = GetInMemoryContext();
            context.Researches.Add(CreateDummyResearch());
            await context.SaveChangesAsync();

            var controller = new ResearchController(context, _mapper);

            var dto = new CreateResearchDto
            {
                Title = "Updated Title",
                Abstract = "Updated abstract",
                Authors = "Updated Author",
                UploadedById = 1
            };

            var result = await controller.Update(1, dto);

            Assert.IsType<NoContentResult>(result);
            var updated = await context.Researches.FindAsync(1);
            Assert.Equal("Updated Title", updated.Title);
        }

        [Fact]
        public async Task Delete_RemovesResearch_ReturnsNoContent()
        {
            var context = GetInMemoryContext();
            context.Researches.Add(CreateDummyResearch());
            await context.SaveChangesAsync();

            var controller = new ResearchController(context, _mapper);

            var result = await controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
            Assert.Empty(context.Researches);
        }
    }
}
