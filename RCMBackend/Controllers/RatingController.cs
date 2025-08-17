using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace RCMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RatingController : ControllerBase
    {
        private readonly RCMSContext _context;
        private readonly IMapper _mapper;

        public RatingController(RCMSContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET api/rating - Admin, Researcher, Public (view)
        [HttpGet]
        [AllowAnonymous] // Public can view
        public async Task<IActionResult> GetAll()
        {
            var ratings = await _context.Ratings
                .Include(r => r.Research)
                .Include(r => r.User)
                .ToListAsync();

            var ratingsDto = _mapper.Map<IEnumerable<RatingDto>>(ratings);
            return Ok(ratingsDto);
        }

        // GET api/rating/{id} - Admin, Researcher, Public (view)
        [HttpGet("{id}")]
        [AllowAnonymous] // Public can view
        public async Task<IActionResult> Get(int id)
        {
            var rating = await _context.Ratings
                .Include(r => r.Research)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rating == null)
                return NotFound();

            return Ok(_mapper.Map<RatingDto>(rating));
        }

        // POST api/rating - Admin, Researcher, Registered User
        [HttpPost]
        [Authorize] // Any authenticated user can create ratings
        public async Task<IActionResult> Create(RatingCreateDto ratingDto)
        {
            var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;
            
            // Only authenticated users can create ratings
            if (string.IsNullOrEmpty(currentUserRole))
            {
                return Forbid("Authentication required to create ratings");
            }

            if (ratingDto.Value < 1 || ratingDto.Value > 5)
                return BadRequest("Rating must be between 1 and 5.");

            var rating = _mapper.Map<Rating>(ratingDto);
            rating.RatedAt = DateTime.UtcNow;

            _context.Ratings.Add(rating);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = rating.Id }, _mapper.Map<RatingDto>(rating));
        }

        // PUT api/rating/{id} - Admin, Rating Owner
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, RatingCreateDto ratingDto)
        {
            var rating = await _context.Ratings
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
                
            if (rating == null)
                return NotFound();

            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // Admin can update any rating, users can only update their own
            if (currentUserRole != "Admin" && rating.User.Id.ToString() != currentUserId)
            {
                return Forbid("You can only update your own ratings");
            }

            if (ratingDto.Value < 1 || ratingDto.Value > 5)
                return BadRequest("Rating must be between 1 and 5.");

            _mapper.Map(ratingDto, rating);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE api/rating/{id} - Admin, Rating Owner
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var rating = await _context.Ratings
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
                
            if (rating == null)
                return NotFound();

            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // Admin can delete any rating and users can only delete their own
            if (currentUserRole != "Admin" && rating.User.Id.ToString() != currentUserId)
            {
                return Forbid("You can only delete your own ratings");
            }

            _context.Ratings.Remove(rating);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
