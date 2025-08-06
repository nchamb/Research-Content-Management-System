using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Models.Entities;

namespace RCMBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly RCMSContext _context;

        public TagsController(RCMSContext context)
        {
            _context = context;
        }

        // GET: api/Tags
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TagReadDto>>> GetTags()
        {
            var tags = await _context.Tags
                .Include(t => t.ResearchTags)
                .ToListAsync();

            var result = tags.Select(t => new TagReadDto
            {
                Id = t.Id,
                Name = t.Name,
                ResearchIds = t.ResearchTags.Select(rt => rt.ResearchId).ToList()
            });

            return Ok(result);
        }

        // GET: api/Tags/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TagReadDto>> GetTag(int id)
        {
            var tag = await _context.Tags
                .Include(t => t.ResearchTags)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tag == null)
            {
                return NotFound(new { message = "Tag not found." });
            }

            var result = new TagReadDto
            {
                Id = tag.Id,
                Name = tag.Name,
                ResearchIds = tag.ResearchTags.Select(rt => rt.ResearchId).ToList()
            };

            return Ok(result);
        }

        // POST: api/Tags
        [HttpPost]
        public async Task<ActionResult<object>> PostTag([FromBody] TagCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Tag name cannot be empty." });
            }

            var tag = new Tag
            {
                Name = dto.Name
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Tag created successfully.",
                data = new TagReadDto
                {
                    Id = tag.Id,
                    Name = tag.Name,
                    ResearchIds = new List<int>()
                }
            });
        }

        // PUT: api/Tags/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTag(int id, [FromBody] TagUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Tag name cannot be empty." });
            }

            var tag = await _context.Tags.FindAsync(id);
            if (tag == null)
            {
                return NotFound(new { message = "Tag not found." });
            }

            tag.Name = dto.Name;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tag updated successfully." });
        }

        // DELETE: api/Tags/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTag(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null)
            {
                return NotFound(new { message = "Tag not found." });
            }

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tag removed successfully." });
        }
    }
}
