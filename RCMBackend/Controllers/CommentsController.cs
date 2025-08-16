using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Data;
using RCMS.Models.Entities;

namespace RCMS.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly RCMSContext _context;
        private readonly ILogger<CommentsController> _logger;

        public CommentsController(RCMSContext context, ILogger<CommentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET api/comments
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var comments = await _context.Comments
                    .Include(c => c.User)
                    .Include(c => c.Research)
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} comments.", comments.Count);
                return Ok(comments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving all comments.");
                return StatusCode(500, "An error occurred while retrieving comments.");
            }
        }

        // GET api/comments/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var comment = await _context.Comments
                    .Include(c => c.User)
                    .Include(c => c.Research)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (comment == null)
                {
                    _logger.LogWarning("Comment with ID {Id} not found.", id);
                    return NotFound();
                }

                _logger.LogInformation("Retrieved comment with ID {Id}.", id);
                return Ok(comment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving comment with ID {Id}.", id);
                return StatusCode(500, "An error occurred while retrieving the comment.");
            }
        }

        // POST api/comments
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Comment comment)
        {
            try 
            {
            comment.CommentedAt = DateTime.Now;

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = comment.Id }, comment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating a new comment.");
                return StatusCode(500, "An error occurred while creating the comment.");
            }
        }

        // PUT api/comments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Comment comment)
        {
            if (id != comment.Id)
            {
                _logger.LogWarning("Update failed: ID mismatch. Route ID = {Id}, Comment ID = {CommentId}", id, comment.Id);
                return BadRequest();
            }

            try
            {
                _context.Entry(comment).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated comment with ID {Id}.", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating comment with ID {Id}.", id);
                return StatusCode(500, "An error occurred while updating the comment.");
            }
        }

        // DELETE api/comments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var comment = await _context.Comments.FindAsync(id);
                if (comment == null)
                {
                    _logger.LogWarning("Delete failed: Comment with ID {Id} not found.", id);
                    return NotFound();
                }

                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted comment with ID {Id}.", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting comment with ID {Id}.", id);
                return StatusCode(500, "An error occurred while deleting the comment.");
            }
        }
    }
}
