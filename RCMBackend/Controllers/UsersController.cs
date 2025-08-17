using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Models.Entities;
using RCMS.Data;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace RCMS.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UsersController(RCMSContext context) : ControllerBase
    {
        private readonly RCMSContext _context = context;

        // GET api/users - Admin only
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        // GET api/users/5 - Admin or User (self)
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // If authenticated and not admi only allow access to own profile
                if (!string.IsNullOrEmpty(currentUserRole) && 
                    currentUserRole != "Admin" && 
                    currentUserId != id.ToString())
                {
                    return Forbid("You can only access your own profile");
                }
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        // POST api/users - Admin or Public (registration)
        [HttpPost]
        [AllowAnonymous] // for public registration
        public async Task<IActionResult> Create([FromBody] User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
        }

        // PUT api/users/5 - Admin or User (self)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] User user)
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // If authenticated and not admin only allow updating own profile
                if (!string.IsNullOrEmpty(currentUserRole) && 
                    currentUserRole != "Admin" && 
                    currentUserId != id.ToString())
                {
                    return Forbid("You can only update your own profile");
                }
            }

            if (id != user.Id) return BadRequest();
            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE api/users/5 - Admin only
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

}
