using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Data;
using RCMS.Models.Entities;
using RCMS.DTOs;

namespace RCMS.Controllers;


[Route("api/[controller]")]
[ApiController]
public class ResearchTagsController : ControllerBase
{
    private readonly RCMSContext _context;

    public ResearchTagsController(RCMSContext context)
    {
        _context = context;
    }

    // 1. Assign tag to research
    [HttpPost]
    public async Task<IActionResult> AssignTag([FromBody] ResearchTagDto dto)
    {
        var research = await _context.Researches.FindAsync(dto.ResearchId);
        var tag = await _context.Tags.FindAsync(dto.TagId);
        if (research == null || tag == null)
            return NotFound("Research or Tag not found");

        _context.ResearchTags.Add(new ResearchTag { ResearchId = dto.ResearchId, TagId = dto.TagId });
        await _context.SaveChangesAsync();
        return Ok(new { message = "Tag assigned successfully" });
    }

    // 2. Get tags by research id
    [HttpGet("{researchId}")]
    public async Task<IActionResult> GetTagsByResearch(int researchId)
    {
        var research = await _context.Researches.FindAsync(researchId);
        if (research == null)
            return NotFound("Research not found");

        var tags = await (from rt in _context.ResearchTags
                          join t in _context.Tags on rt.TagId equals t.Id
                          where rt.ResearchId == researchId
                          select new { t.Id, t.Name }).ToListAsync();

        return Ok(new { ResearchId = research.Id, ResearchTitle = research.Title, Tags = tags });
    }

    // 3. Update tag for research (replace with new TagId)
    [HttpPut]
    public async Task<IActionResult> UpdateResearchTag([FromBody] ResearchTagDto dto)
    {
        var researchTag = await _context.ResearchTags
            .FirstOrDefaultAsync(rt => rt.ResearchId == dto.ResearchId);

        if (researchTag == null)
            return NotFound("ResearchTag mapping not found");

        researchTag.TagId = dto.TagId;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Tag updated successfully" });
    }

    // 4. Delete tag assignment
    [HttpDelete("{researchId}/{tagId}")]
    public async Task<IActionResult> DeleteTag(int researchId, int tagId)
    {
        var researchTag = await _context.ResearchTags
            .FirstOrDefaultAsync(rt => rt.ResearchId == researchId && rt.TagId == tagId);

        if (researchTag == null)
            return NotFound("ResearchTag mapping not found");

        _context.ResearchTags.Remove(researchTag);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Tag removed successfully" });
    }
}

