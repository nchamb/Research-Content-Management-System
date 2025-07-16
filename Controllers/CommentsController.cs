namespace RMCS.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using RMCS.Data;
    using RMCS.Models.Entities;

    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly RCMSContext _context;
        public CommentsController(RCMSContext context) => _context = context;

        // GET api/comments
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var comments = await _context.Comments
                .Include(c => c.User)
                .Include(c => c.Research)
                .ToListAsync();

            return Ok(comments);
        }

        // GET api/comments/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var comment = await _context.Comments
                .Include(c => c.User)
                .Include(c => c.Research)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null) return NotFound();
            return Ok(comment);
        }

        // POST api/comments
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Comment comment)
        {
            comment.CommentedAt = DateTime.Now;

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = comment.Id }, comment);
        }

        // PUT api/comments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Comment comment)
        {
            if (id != comment.Id) return BadRequest();

            _context.Entry(comment).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE api/comments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null) return NotFound();

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

}
