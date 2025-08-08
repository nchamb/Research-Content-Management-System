using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Controllers;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Mappings;
using RCMS.Models.DTOs;
using RCMS.Models.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace RCMS.Tests.Controllers
{
    public class ResearchControllerTests
    {
        private readonly IMapper _mapper;
        private readonly RCMSContext _context;

        public ResearchControllerTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile(new MappingProfile()));
            _mapper = config.CreateMapper();

            var options = new DbContextOptionsBuilder<RCMSContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new RCMSContext(options);

            // Seed a user and research
            var user = new User { Id = 1, FullName = "Test User" };
            _context.Users.Add(user);
            _context.Researches.Add(new Research
            {
                Title = "Test Research",
                Abstract = "Testing Abstract",
                Authors = "Test Author",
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
    }
}
