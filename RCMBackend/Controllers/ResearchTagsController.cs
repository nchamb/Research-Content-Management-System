using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Models.Entities;

namespace RCMBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResearchTagsController : ControllerBase
    {
        private readonly RCMSContext _context;

        public ResearchTagsController(RCMSContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all tag IDs for a research entry
        /// </summary>
        [HttpGet("{researchId}")]
        public async Task<ActionResult<ResearchTagReadDto>> GetTagsByResearch(int researchId)
        {
            var research = await _context.Researches
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == researchId);

            if (research == null)
                return NotFound($"Research with ID {researchId} not found.");

            var tagIds = await _context.ResearchTags
                .Where(rt => rt.ResearchId == researchId)
                .Select(rt => rt.TagId)
                .ToListAsync();

            var result = new ResearchTagReadDto
            {
                ResearchId = researchId,
                ResearchTitle = research.Title,
                TagIds = tagIds
            };

            return Ok(result);
        }

        /// <summary>
        /// Assign a single tag to research
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AssignTag([FromBody] ResearchTagDto dto)
        {
            var researchExists = await _context.Researches.AnyAsync(r => r.Id == dto.ResearchId);
            var tagExists = await _context.Tags.AnyAsync(t => t.Id == dto.TagId);

            if (!researchExists || !tagExists)
                return NotFound("Research or Tag not found.");

            bool alreadyExists = await _context.ResearchTags
                .AnyAsync(rt => rt.ResearchId == dto.ResearchId && rt.TagId == dto.TagId);

            if (alreadyExists)
                return Conflict("This research already has the specified tag assigned.");

            _context.ResearchTags.Add(new ResearchTag
            {
                ResearchId = dto.ResearchId,
                TagId = dto.TagId
            });

            await _context.SaveChangesAsync();
            return Ok(new { message = "Tag assigned successfully." });
        }

        /// <summary>
        /// Bulk update tags for a research entry (replace all tags)
        /// </summary>
        [HttpPut("{researchId}")]
        public async Task<IActionResult> UpdateTags(int researchId, [FromBody] ResearchTagBulkDto dto)
        {
            if (researchId != dto.ResearchId)
                return BadRequest("ResearchId mismatch.");

            var researchExists = await _context.Researches.AnyAsync(r => r.Id == researchId);
            if (!researchExists)
                return NotFound("Research not found.");

            var existingTags = await _context.ResearchTags
                .Where(rt => rt.ResearchId == researchId)
                .ToListAsync();

            _context.ResearchTags.RemoveRange(existingTags);

            foreach (var tagId in dto.TagIds.Distinct())
            {
                var tagExists = await _context.Tags.AnyAsync(t => t.Id == tagId);
                if (tagExists)
                {
                    _context.ResearchTags.Add(new ResearchTag
                    {
                        ResearchId = researchId,
                        TagId = tagId
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Tags updated successfully." });
        }

        /// <summary>
        /// Delete a specific tag from research
        /// </summary>
        [HttpDelete("{researchId}/{tagId}")]
        public async Task<IActionResult> DeleteTag(int researchId, int tagId)
        {
            var mapping = await _context.ResearchTags
                .FirstOrDefaultAsync(rt => rt.ResearchId == researchId && rt.TagId == tagId);

            if (mapping == null)
                return NotFound("Tag assignment not found.");

            _context.ResearchTags.Remove(mapping);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tag removed successfully." });
        }
    }
}
