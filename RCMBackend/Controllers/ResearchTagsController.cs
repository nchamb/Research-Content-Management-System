using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Models.Entities;
using System.Linq;

namespace RCMBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResearchTagsController : ControllerBase
    {
        private readonly RCMSContext _context;
        private readonly IMapper _mapper;

        public ResearchTagsController(RCMSContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all tag IDs for a research entry (plus research title).
        /// </summary>
        [HttpGet("{researchId}")]
        public async Task<ActionResult<ResearchTagReadDto>> GetTagsByResearch(int researchId)
        {
            var research = await _context.Researches
                .Include(r => r.ResearchTags)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == researchId);

            if (research == null)
                return NotFound(new { message = $"Research with ID {researchId} not found." });

            var dto = _mapper.Map<ResearchTagReadDto>(research);
            return Ok(dto);
        }

        /// <summary>
        /// Assign a single tag to research.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AssignTag([FromBody] ResearchTagDto dto)
        {
            var researchExists = await _context.Researches.AnyAsync(r => r.Id == dto.ResearchId);
            var tagExists = await _context.Tags.AnyAsync(t => t.Id == dto.TagId);

            if (!researchExists || !tagExists)
                return NotFound(new { message = "Research or Tag not found." });

            var alreadyExists = await _context.ResearchTags
                .AnyAsync(rt => rt.ResearchId == dto.ResearchId && rt.TagId == dto.TagId);

            if (alreadyExists)
                return Conflict(new { message = "This research already has the specified tag assigned." });

            // You can use AutoMapper here, but it's trivial
            _context.ResearchTags.Add(new ResearchTag
            {
                ResearchId = dto.ResearchId,
                TagId = dto.TagId
            });

            await _context.SaveChangesAsync();
            return Ok(new { message = "Tag assigned successfully." });
        }

        /// <summary>
        /// Bulk update tags for a research entry (replace all tags).
        /// </summary>
        [HttpPut("{researchId}")]
        public async Task<IActionResult> UpdateTags(int researchId, [FromBody] ResearchTagBulkDto dto)
        {
            if (researchId != dto.ResearchId)
                return BadRequest(new { message = "ResearchId mismatch." });

            var researchExists = await _context.Researches.AnyAsync(r => r.Id == researchId);
            if (!researchExists)
                return NotFound(new { message = "Research not found." });

            // Remove existing mappings
            var existing = await _context.ResearchTags
                .Where(rt => rt.ResearchId == researchId)
                .ToListAsync();
            _context.ResearchTags.RemoveRange(existing);

            // Add new (deduped) mappings; ignore invalid tagIds silently
            var validTagIds = await _context.Tags
                .Where(t => dto.TagIds.Distinct().Contains(t.Id))
                .Select(t => t.Id)
                .ToListAsync();

            foreach (var tagId in validTagIds)
            {
                _context.ResearchTags.Add(new ResearchTag
                {
                    ResearchId = researchId,
                    TagId = tagId
                });
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Tags updated successfully." });
        }

        /// <summary>
        /// Delete a specific tag from research.
        /// </summary>
        [HttpDelete("{researchId}/{tagId}")]
        public async Task<IActionResult> DeleteTag(int researchId, int tagId)
        {
            var mapping = await _context.ResearchTags
                .FirstOrDefaultAsync(rt => rt.ResearchId == researchId && rt.TagId == tagId);

            if (mapping == null)
                return NotFound(new { message = "Tag assignment not found." });

            _context.ResearchTags.Remove(mapping);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tag removed successfully." });
        }
    }
}
