using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Controllers;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Models.Entities;
using RCMS.Mappings;

namespace RCMS.Tests
{
    public class ResearchTagsControllerTests
    {
        private readonly IMapper _mapper;

        public ResearchTagsControllerTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
                cfg.AddProfile<ResearchTagProfile>();
            });
            _mapper = config.CreateMapper();
        }

        private RCMSContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<RCMSContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new RCMSContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        private async Task SeedTestData(RCMSContext context)
        {
            var user = new User { FullName = "Admin", Email = "admin@test.com", PasswordHash = "x", Role = "Admin" };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var research1 = new Research { Title = "R1", Abstract = "A1", Authors = "Auth1", PdfFilePath = "/r1.pdf", UploadedAt = DateTime.UtcNow, UploadedBy = user };
            var research2 = new Research { Title = "R2", Abstract = "A2", Authors = "Auth2", PdfFilePath = "/r2.pdf", UploadedAt = DateTime.UtcNow, UploadedBy = user };
            var research3 = new Research { Title = "R3", Abstract = "A3", Authors = "Auth3", PdfFilePath = "/r3.pdf", UploadedAt = DateTime.UtcNow, UploadedBy = user };

            context.Researches.AddRange(research1, research2, research3);

            var tags = new List<Tag>
            {
                new Tag { Name = "T1" },
                new Tag { Name = "T2" },
                new Tag { Name = "T3" },
                new Tag { Name = "T4" },
                new Tag { Name = "T5" },
                new Tag { Name = "T6" },
                new Tag { Name = "T7" },
            };
            context.Tags.AddRange(tags);
            await context.SaveChangesAsync();

            context.ResearchTags.AddRange(
                new ResearchTag { ResearchId = research1.Id, TagId = tags[0].Id },
                new ResearchTag { ResearchId = research1.Id, TagId = tags[1].Id },
                new ResearchTag { ResearchId = research1.Id, TagId = tags[3].Id },
                new ResearchTag { ResearchId = research2.Id, TagId = tags[2].Id },
                new ResearchTag { ResearchId = research2.Id, TagId = tags[6].Id },
                new ResearchTag { ResearchId = research3.Id, TagId = tags[4].Id },
                new ResearchTag { ResearchId = research3.Id, TagId = tags[5].Id }
            );

            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetTagsByResearch_ShouldReturnCorrectTagIds()
        {
            var context = GetInMemoryContext();
            await SeedTestData(context);
            var controller = new ResearchTagsController(context, _mapper);

            var result = await controller.GetTagsByResearch(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsType<ResearchTagReadDto>(okResult.Value);
            Assert.Equal(3, data.TagIds.Count); // Research 1 has 3 tags
        }

        [Fact]
        public async Task AssignTag_ShouldAddNewTagMapping()
        {
            var context = GetInMemoryContext();
            await SeedTestData(context);
            var controller = new ResearchTagsController(context, _mapper);

            var research = await context.Researches.FirstAsync();
            var newTag = new Tag { Name = "ExtraTag" };
            context.Tags.Add(newTag);
            await context.SaveChangesAsync();

            var result = await controller.AssignTag(new ResearchTagDto
            {
                ResearchId = research.Id,
                TagId = newTag.Id
            });

            var okResult = Assert.IsType<OkObjectResult>(result);
            //Assert.Equal("{ message = Tag assigned successfully. }", okResult.Value.ToString());
        }

        [Fact]
        public async Task UpdateTags_ShouldReplaceExistingTags()
        {
            var context = GetInMemoryContext();
            await SeedTestData(context);
            var controller = new ResearchTagsController(context, _mapper);

            var research = await context.Researches.FirstAsync();
            var tagIds = context.Tags.OrderBy(t => t.Id).Take(2).Select(t => t.Id).ToList();

            var result = await controller.UpdateTags(research.Id, new ResearchTagBulkDto
            {
                ResearchId = research.Id,
                TagIds = tagIds
            });

            var okResult = Assert.IsType<OkObjectResult>(result);
            //Assert.Equal("{ message = Tags updated successfully. }", okResult.Value.ToString());

            var updatedTags = context.ResearchTags.Where(rt => rt.ResearchId == research.Id).ToList();
            Assert.Equal(2, updatedTags.Count);
        }

        [Fact]
        public async Task DeleteTag_ShouldRemoveCorrectMapping()
        {
            var context = GetInMemoryContext();
            await SeedTestData(context);
            var controller = new ResearchTagsController(context, _mapper);

            var mapping = await context.ResearchTags.FirstAsync();

            var result = await controller.DeleteTag(mapping.ResearchId, mapping.TagId);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value?.ToString());

            var exists = await context.ResearchTags.AnyAsync(rt => rt.ResearchId == mapping.ResearchId && rt.TagId == mapping.TagId);
            Assert.False(exists);
        }
    }
}
