using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCMS.Data;
using RCMS.DTOs;
using RCMS.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.Extensions.Caching.Memory;

namespace RCMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResearchController : ControllerBase
    {
        private readonly RCMSContext _context;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        public ResearchController(RCMSContext context, IMapper mapper, IMemoryCache cache)
        {
            _context = context;
            _mapper = mapper;
            _cache = cache;
        }

        // GET api/research - Admin, Researcher, Public (view)
        [HttpGet]
        [AllowAnonymous] // Public can view
        [ResponseCache(Duration = 300)] // Cache for 5 minutes
        public async Task<IActionResult> GetAll()
        {
            const string cacheKey = "all_research";
            
            if (!_cache.TryGetValue(cacheKey, out IEnumerable<ResearchDto>? cachedResult) || cachedResult == null)
            {
                var researches = await _context.Researches
                    .Include(r => r.UploadedBy)
                    .ToListAsync();

                cachedResult = _mapper.Map<IEnumerable<ResearchDto>>(researches);
                
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(5))
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(15));
                    
                _cache.Set(cacheKey, cachedResult, cacheOptions);
            }

            return Ok(cachedResult);
        }

        // GET api/research/{id} - Admin, Researcher, Public (view)
        [HttpGet("{id}")]
        [AllowAnonymous] // Public can view
        [ResponseCache(Duration = 600, VaryByQueryKeys = new[] { "id" })] // Cache for 10 minutes
        public async Task<IActionResult> Get(int id)
        {
            string cacheKey = $"research_{id}";
            
            if (!_cache.TryGetValue(cacheKey, out ResearchDto? cachedResearch) || cachedResearch == null)
            {
                var research = await _context.Researches
                    .Include(r => r.UploadedBy)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (research == null)
                    return NotFound();

                cachedResearch = _mapper.Map<ResearchDto>(research);
                
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(10))
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(30));
                    
                _cache.Set(cacheKey, cachedResearch, cacheOptions);
            }

            return Ok(cachedResearch);
        }

        // POST api/research - Admin, Researcher
        [HttpPost]
        [Authorize(Roles = "Admin,Researcher")]
        public async Task<IActionResult> Create(CreateResearchDto dto)
        {
            var research = _mapper.Map<Research>(dto);
            research.UploadedAt = DateTime.UtcNow;

            _context.Researches.Add(research);
            await _context.SaveChangesAsync();

            // Invalidate cache when new research is added
            _cache.Remove("all_research");

            var result = _mapper.Map<ResearchDto>(research);
            return CreatedAtAction(nameof(Get), new { id = research.Id }, result);
        }

        // PUT api/research/{id} - Admin, Researcher (owner)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateResearchDto dto)
        {
            var existing = await _context.Researches
                .Include(r => r.UploadedBy)
                .FirstOrDefaultAsync(r => r.Id == id);
                
            if (existing == null)
                return NotFound();

            if (User?.Identity?.IsAuthenticated == true)
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // If authenticated and not admin, only allow updating own research
                if (!string.IsNullOrEmpty(currentUserRole) && 
                    currentUserRole != "Admin" && 
                    existing.UploadedBy?.Id.ToString() != currentUserId)
                {
                    return Forbid("You can only update your own research content");
                }
            }

            _mapper.Map(dto, existing);
            await _context.SaveChangesAsync();

            // Invalidate cache
            _cache.Remove("all_research");
            _cache.Remove($"research_{id}");

            return NoContent();
        }

        // DELETE api/research/{id} - Admin, Researcher (owner)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var research = await _context.Researches
                .Include(r => r.UploadedBy)
                .FirstOrDefaultAsync(r => r.Id == id);
                
            if (research == null)
                return NotFound();

            if (User?.Identity?.IsAuthenticated == true)
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // If authenticated and not admin, only allow deleting own research
                if (!string.IsNullOrEmpty(currentUserRole) && 
                    currentUserRole != "Admin" && 
                    research.UploadedBy?.Id.ToString() != currentUserId)
                {
                    return Forbid("You can only delete your own research content");
                }
            }

            _context.Researches.Remove(research);
            await _context.SaveChangesAsync();

            // Invalidate cach
            _cache.Remove("all_research");
            _cache.Remove($"research_{id}");

            return NoContent();
        }
    }
}
