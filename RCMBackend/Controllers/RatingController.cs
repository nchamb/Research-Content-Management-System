using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Models.Entities;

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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ratings = await _context.Ratings
                .Include(r => r.Research)
                .Include(r => r.User)
                .ToListAsync();

            var ratingsDto = _mapper.Map<IEnumerable<RatingDto>>(ratings);
            return Ok(ratingsDto);
        }

        [HttpGet("{id}")]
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

        [HttpPost]
        public async Task<IActionResult> Create(RatingCreateDto ratingDto)
        {
            if (ratingDto.Value < 1 || ratingDto.Value > 5)
                return BadRequest("Rating must be between 1 and 5.");

            var rating = _mapper.Map<Rating>(ratingDto);
            rating.RatedAt = DateTime.UtcNow;

            _context.Ratings.Add(rating);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = rating.Id }, _mapper.Map<RatingDto>(rating));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, RatingCreateDto ratingDto)
        {
            var rating = await _context.Ratings.FindAsync(id);
            if (rating == null)
                return NotFound();

            if (ratingDto.Value < 1 || ratingDto.Value > 5)
                return BadRequest("Rating must be between 1 and 5.");

            _mapper.Map(ratingDto, rating);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var rating = await _context.Ratings.FindAsync(id);
            if (rating == null)
                return NotFound();

            _context.Ratings.Remove(rating);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
