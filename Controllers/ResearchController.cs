using Microsoft.AspNetCore.Mvc;
//using RCMS.Models.Entities;
using RMCS.Models.Entities;

namespace RMCS.Controllers
{
    using Microsoft.EntityFrameworkCore;
    using RMCS.Data;
    using RMCS.Models.Entities;

    [ApiController]
    [Route("api/[controller]")]
    public class ResearchController : ControllerBase
    {
        private readonly RCMSContext _context;
        public ResearchController(RCMSContext context) => _context = context;

        public ResearchController(DbContext @object)
        {
        }

        // GET api/research
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var research = await _context.Researches
                .Include(r => r.UploadedBy)
                .Include(r => r.ResearchTags).ThenInclude(rt => rt.Tag)
                .ToListAsync();

            return Ok(research);
        }

        // GET api/research/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var research = await _context.Researches
                .Include(r => r.UploadedBy)
                .Include(r => r.ResearchTags).ThenInclude(rt => rt.Tag)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (research == null) return NotFound();
            return Ok(research);
        }

        // POST api/research
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Research research)
        {
            research.UploadedAt = DateTime.Now;

            _context.Researches.Add(research);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = research.Id }, research);
        }

        // PUT api/research/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Research updatedResearch)
        {
            if (id != updatedResearch.Id) return BadRequest();

            _context.Entry(updatedResearch).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE api/research/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var research = await _context.Researches.FindAsync(id);
            if (research == null) return NotFound();

            _context.Researches.Remove(research);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

}
