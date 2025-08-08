using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Controllers;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Mappings;
using RCMS.Models.Entities;
using Xunit;

namespace RCMS.Tests
{
    public class ResearchControllerTests
    {
        private readonly IMapper _mapper;
        private readonly RCMSContext _context;

        public ResearchControllerTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new MappingProfile());
            });
            _mapper = config.CreateMapper();

            var options = new DbContextOptionsBuilder<RCMSContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new RCMSContext(options);

            // Seed user
            var user = new User { Id = 1, FullName = "Test User" };
            _context.Users.Add(user);

            _context.Researches.Add(new Research
            {
                Title = "AI in Healthcare",
                Abstract = "About AI",
                Authors = "John Doe",
                PdfFilePath = "/files/ai.pdf",
                UploadedAt = DateTime.UtcNow,
                UploadedBy = user
            });
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetAll_ReturnsResearchList()
        {
            var controller = new ResearchController(_context, _mapper);
            var result = await controller.GetAll();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsAssignableFrom<IEnumerable<ResearchDto>>(ok.Value);
            Assert.Single(list);
        }

        [Fact]
        public async Task Create_AddsResearch()
        {
            var controller = new ResearchController(_context, _mapper);

            var dto = new CreateResearchDto
            {
                Title = "Quantum Research",
                Abstract = "Quantum Tech",
                Authors = "Jane Doe",
                UploadedById = 1
            };

            var result = await controller.Create(dto);
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var value = Assert.IsType<ResearchDto>(created.Value);

            Assert.Equal("Quantum Research", value.Title);
            Assert.Equal("Test User", value.UploadedByName);
        }
    }
}
