namespace RMCS.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using RMCS.Data;
    using RMCS.Models.Entities;

    [ApiController]
    [Route("api/[controller]")]
    public class TagsController : ControllerBase
    {
        private readonly RCMSContext _context;
        public TagsController(RCMSContext context) => _context = context;

        // GET api/tags
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tags = await _context.Tags.ToListAsync();
            return Ok(tags);
        }

        // GET api/tags/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null) return NotFound();
            return Ok(tag);
        }

        // POST api/tags
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Tag tag)
        {
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = tag.Id }, tag);
        }

        // PUT api/tags/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Tag tag)
        {
            if (id != tag.Id) return BadRequest();

            _context.Entry(tag).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE api/tags/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null) return NotFound();

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

}
