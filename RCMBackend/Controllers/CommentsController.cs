using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Data;
using RCMS.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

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

        // GET api/comments - Admin, Researcher, Public (view)
        [HttpGet]
        [AllowAnonymous] // Public can view
        [ResponseCache(Duration = 180)] // Cache for 3 minutes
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
        
        // GET api/comments/5 - Admin, Researcher, Public (view)
        [HttpGet("{id}")]
        [AllowAnonymous] // Public can view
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

        // POST api/comments - Admin, Researcher, Registered User
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Comment comment)
        {
            try 
            {
                if (User?.Identity?.IsAuthenticated == true)
                {
                    var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;
                    
                    // If authenticated check role
                    if (string.IsNullOrEmpty(currentUserRole))
                    {
                        return Forbid("Authentication required to create comments");
                    }
                }

                comment.CommentedAt = DateTime.Now;

                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new comment with ID {Id}.", comment.Id);
                return CreatedAtAction(nameof(Get), new { id = comment.Id }, comment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating a new comment.");
                return StatusCode(500, "An error occurred while creating the comment.");
            }
        }

        // PUT api/comments/5 - Admin, Comment Owner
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
                var existingComment = await _context.Comments
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(c => c.Id == id);
                    
                if (existingComment == null) 
                {
                    _logger.LogWarning("Update failed: Comment with ID {Id} not found.", id);
                    return NotFound();
                }

                if (User?.Identity?.IsAuthenticated == true)
                {
                    var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                    // If authenticated and not admin only allow updating own comments
                    if (!string.IsNullOrEmpty(currentUserRole) && 
                        currentUserRole != "Admin" && 
                        existingComment.User?.Id.ToString() != currentUserId)
                    {
                        return Forbid("You can only update your own comments");
                    }
                }

                // Update the existing comment properties
                existingComment.Content = comment.Content;
                existingComment.CommentedAt = comment.CommentedAt;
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

        // DELETE api/comments/5 - Admin, Comment Owner
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var comment = await _context.Comments
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(c => c.Id == id);
                    
                if (comment == null) 
                {
                    _logger.LogWarning("Delete failed: Comment with ID {Id} not found.", id);
                    return NotFound();
                }

                if (User?.Identity?.IsAuthenticated == true)
                {
                    var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                    // If authenticated and not admin only allow deleting own comments
                    if (!string.IsNullOrEmpty(currentUserRole) && 
                        currentUserRole != "Admin" && 
                        comment.User?.Id.ToString() != currentUserId)
                    {
                        return Forbid("You can only delete your own comments");
                    }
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
