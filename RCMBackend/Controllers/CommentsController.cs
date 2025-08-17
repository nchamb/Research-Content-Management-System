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
    public class CommentsController(RCMSContext context) : ControllerBase
    {
        private readonly RCMSContext _context = context;

        // GET api/comments - Admin, Researcher, Public (view)
        [HttpGet]
        [AllowAnonymous] // Public can view
        [ResponseCache(Duration = 180)] // Cache for 3 minutes
        public async Task<IActionResult> GetAll()
        {
            var comments = await _context.Comments
                .Include(c => c.User)
                .Include(c => c.Research)
                .ToListAsync();

            return Ok(comments);
        }
        
        // GET api/comments/5 - Admin, Researcher, Public (view)
        [HttpGet("{id}")]
        [AllowAnonymous] // Public can view
        public async Task<IActionResult> Get(int id)
        {
            var comment = await _context.Comments
                .Include(c => c.User)
                .Include(c => c.Research)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null) return NotFound();
            return Ok(comment);
        }

        // POST api/comments - Admin, Researcher, Registered User
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Comment comment)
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

            return CreatedAtAction(nameof(Get), new { id = comment.Id }, comment);
        }

        // PUT api/comments/5 - Admin, Comment Owner
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Comment comment)
        {
            if (id != comment.Id) return BadRequest();

            var existingComment = await _context.Comments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);
                
            if (existingComment == null) return NotFound();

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

            return NoContent();
        }

        // DELETE api/comments/5 - Admin, Comment Owner
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.Comments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);
                
            if (comment == null) return NotFound();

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

            return NoContent();
        }
    }

}
