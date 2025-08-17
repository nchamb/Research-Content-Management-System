using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Models.Entities;
using Microsoft.AspNetCore.Authorization;

namespace RCMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TagsController : ControllerBase
    {
    private readonly RCMSContext _context;
    private readonly IMapper _mapper;

    public TagsController(RCMSContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET api/tags - Admin, Researcher, Public (view)
    [HttpGet]
    [AllowAnonymous] // Public can view
    [ResponseCache(Duration = 1800)] // Cache for 30 minutes - tags are relatively static
    public async Task<ActionResult<IEnumerable<TagReadDto>>> GetTags()
    {
        var tags = await _context.Tags
            .Include(t => t.ResearchTags)
            .ToListAsync();

        var result = _mapper.Map<IEnumerable<TagReadDto>>(tags);
        return Ok(result);
    }

    // GET api/tags/{id} - Admin, Researcher, Public (view)
    [HttpGet("{id}")]
    [AllowAnonymous] // Public can view
    [ResponseCache(Duration = 1800, VaryByQueryKeys = new[] { "id" })] // Cache for 30 minutes
    public async Task<ActionResult<TagReadDto>> GetTag(int id)
    {
        var tag = await _context.Tags
            .Include(t => t.ResearchTags)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tag == null) return NotFound(new { message = "Tag not found." });

        return Ok(_mapper.Map<TagReadDto>(tag));
    }

    // POST api/tags - Admin, Researcher
    [HttpPost]
    [Authorize(Roles = "Admin,Researcher")]
    public async Task<ActionResult<object>> PostTag([FromBody] TagCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new { message = "Tag name cannot be empty." });

        var tag = _mapper.Map<Tag>(dto);
        _context.Tags.Add(tag);
        await _context.SaveChangesAsync();

        var read = _mapper.Map<TagReadDto>(tag);
        return Ok(new { message = "Tag created successfully.", data = read });
    }

    // PUT api/tags/{id} - Admin only
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PutTag(int id, [FromBody] TagUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new { message = "Tag name cannot be empty." });

        var tag = await _context.Tags.FindAsync(id);
        if (tag == null) return NotFound(new { message = "Tag not found." });

        _mapper.Map(dto, tag);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Tag updated successfully." });
    }

    // DELETE api/tags/{id} - Admin only
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteTag(int id)
    {
        var tag = await _context.Tags.FindAsync(id);
        if (tag == null) return NotFound(new { message = "Tag not found." });

        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Tag deleted successfully." });
    }
}
}
