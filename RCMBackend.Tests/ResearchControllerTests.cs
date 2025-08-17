using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using RCMS.Controllers;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using RCMS.Mappings;

namespace RCMS.Tests
{
    public class ResearchControllerTests
    {
        private readonly IMapper _mapper;

        public ResearchControllerTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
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

        private IMemoryCache GetMemoryCache()
        {
            var services = new ServiceCollection();
            services.AddMemoryCache();
            var serviceProvider = services.BuildServiceProvider();
            return serviceProvider.GetRequiredService<IMemoryCache>();
        }

        private async Task GenerateResearchData(RCMSContext context)
        {
            var researches = new List<Research>
            {
                new Research
                {
                    Id = 1,
                    Title = "Research 1",
                    Abstract = "Abstract 1",
                    Authors = "Author 1",
                    UploadedAt = DateTime.UtcNow,
                    UploadedBy = new User { Id = 1, FullName = "User 1" }
                },
                new Research
                {
                    Id = 2,
                    Title = "Research 2",
                    Abstract = "Abstract 2",
                    Authors = "Author 2",
                    UploadedAt = DateTime.UtcNow,
                    UploadedBy = new User { Id = 2, FullName = "User 2" }
                }
            };

            await context.Researches.AddRangeAsync(researches);
            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetAll_ReturnsAllResearches()
        {
            using var context = GetInMemoryContext();
            await GenerateResearchData(context);

            var mockMapper = new Mock<IMapper>();
            mockMapper
                .Setup(m => m.Map<IEnumerable<ResearchDto>>(It.IsAny<IEnumerable<Research>>()))
                .Returns((IEnumerable<Research> src) => src.Select(r => new ResearchDto
                {
                    Id = r.Id,
                    Title = r.Title,
                    Abstract = r.Abstract,
                    Authors = r.Authors,
                    UploadedAt = r.UploadedAt,
                    UploadedById = r.UploadedBy.Id,
                    UploadedByName = r.UploadedBy.FullName
                }));

            var controller = new ResearchController(context, mockMapper.Object, GetMemoryCache());

            var result = await controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var researches = Assert.IsAssignableFrom<IEnumerable<ResearchDto>>(okResult.Value);
            Assert.Equal(2, researches.Count());
        }

        [Fact]
        public async Task GetById_ReturnsResearch_WhenFound()
        {
            using var context = GetInMemoryContext();
            await GenerateResearchData(context);

            var mockMapper = new Mock<IMapper>();
            mockMapper
                .Setup(m => m.Map<ResearchDto>(It.IsAny<Research>()))
                .Returns((Research r) => new ResearchDto
                {
                    Id = r.Id,
                    Title = r.Title,
                    Abstract = r.Abstract,
                    Authors = r.Authors,
                    UploadedAt = r.UploadedAt,
                    UploadedById = r.UploadedBy.Id,
                    UploadedByName = r.UploadedBy.FullName
                });

            var controller = new ResearchController(context, mockMapper.Object, GetMemoryCache());

            var result = await controller.Get(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var dto = Assert.IsType<ResearchDto>(okResult.Value);
            Assert.Equal(1, dto.Id);
        }

        [Fact]
        public async Task Create_AddsResearch_AndReturnsCreated()
        {
            using var context = GetInMemoryContext();

            var mockMapper = new Mock<IMapper>();
            mockMapper
                .Setup(m => m.Map<Research>(It.IsAny<CreateResearchDto>()))
                .Returns((CreateResearchDto dto) => new Research
                {
                    Title = dto.Title,
                    Abstract = dto.Abstract,
                    Authors = dto.Authors,
                    UploadedBy = new User { Id = dto.UploadedById }
                });
            mockMapper
                .Setup(m => m.Map<ResearchDto>(It.IsAny<Research>()))
                .Returns((Research r) => new ResearchDto
                {
                    Id = r.Id,
                    Title = r.Title,
                    Abstract = r.Abstract,
                    Authors = r.Authors,
                    UploadedAt = r.UploadedAt
                });

            var controller = new ResearchController(context, mockMapper.Object, GetMemoryCache());

            var dtoToCreate = new CreateResearchDto
            {
                Title = "New Research",
                Abstract = "New Abstract",
                Authors = "New Author",
                UploadedById = 1
            };

            var result = await controller.Create(dtoToCreate);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var researchDto = Assert.IsType<ResearchDto>(createdResult.Value);

            Assert.Equal("New Research", researchDto.Title);
            Assert.True(researchDto.Id > 0);
        }

        [Fact]
        public async Task Update_ModifiesResearch_WhenExists()
        {
            using var context = GetInMemoryContext();
            await GenerateResearchData(context);

            var mockMapper = new Mock<IMapper>();
            mockMapper
                .Setup(m => m.Map(It.IsAny<CreateResearchDto>(), It.IsAny<Research>()))
                .Callback((CreateResearchDto dto, Research r) =>
                {
                    r.Title = dto.Title;
                    r.Abstract = dto.Abstract;
                    r.Authors = dto.Authors;
                });

            var controller = new ResearchController(context, mockMapper.Object, GetMemoryCache());

            var dtoUpdate = new CreateResearchDto
            {
                Title = "Updated Title",
                Abstract = "Updated Abstract",
                Authors = "Updated Author",
                UploadedById = 1
            };

            var result = await controller.Update(1, dtoUpdate);

            Assert.IsType<NoContentResult>(result);

            var updated = await context.Researches.FindAsync(1);
            Assert.Equal("Updated Title", updated?.Title);
        }

        [Fact]
        public async Task Delete_RemovesResearch_WhenExists()
        {
            using var context = GetInMemoryContext();
            await GenerateResearchData(context);

            var mockMapper = new Mock<IMapper>();
            var controller = new ResearchController(context, mockMapper.Object, GetMemoryCache());

            var result = await controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
            var deleted = await context.Researches.FindAsync(1);
            Assert.Null(deleted);
        }
    }
}
