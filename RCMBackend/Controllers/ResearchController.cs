//using AutoMapper;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using RCMS.Data;
//using RCMS.DTOs;

//using RCMS.Models.Entities;

//namespace RCMS.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class ResearchController : ControllerBase
//    {
//        private readonly RCMSContext _context;
//        private readonly IMapper _mapper;

//        public ResearchController(RCMSContext context, IMapper mapper)
//        {
//            _context = context;
//            _mapper = mapper;
//        }

//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<ResearchDto>>> GetAll()
//        {
//            var researchList = await _context.Researches
//                .Include(r => r.UploadedBy)
//                .ToListAsync();

//            return Ok(_mapper.Map<List<ResearchDto>>(researchList));
//        }

//        [HttpGet("{id}")]
//        public async Task<ActionResult<ResearchDto>> GetById(int id)
//        {
//            var research = await _context.Researches
//                .Include(r => r.UploadedBy)
//                .FirstOrDefaultAsync(r => r.Id == id);

//            if (research == null)
//                return NotFound();

//            return Ok(_mapper.Map<ResearchDto>(research));
//        }

//        [HttpPost]
//        public async Task<ActionResult<ResearchDto>> Create(CreateResearchDto dto)
//        {
//            var research = _mapper.Map<Research>(dto);
//            research.UploadedAt = DateTime.UtcNow;

//            _context.Researches.Add(research);
//            await _context.SaveChangesAsync();

//            // Reload with navigation property
//            await _context.Entry(research).Reference(r => r.UploadedBy).LoadAsync();

//            return CreatedAtAction(nameof(GetById), new { id = research.Id }, _mapper.Map<ResearchDto>(research));
//        }

//        [HttpPut("{id}")]
//        public async Task<IActionResult> Update(int id, UpdateResearchDto dto)
//        {
//            var research = await _context.Researches.FindAsync(id);
//            if (research == null)
//                return NotFound();

//            _mapper.Map(dto, research);
//            await _context.SaveChangesAsync();

//            return NoContent();
//        }

//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var research = await _context.Researches.FindAsync(id);
//            if (research == null)
//                return NotFound();

//            _context.Researches.Remove(research);
//            await _context.SaveChangesAsync();

//            return NoContent();
//        }
//    }
//}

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
    public class ResearchController : ControllerBase
    {
        private readonly RCMSContext _context;
        private readonly IMapper _mapper;

        public ResearchController(RCMSContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var researches = await _context.Researches
                .Include(r => r.UploadedBy)
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<ResearchDto>>(researches);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var research = await _context.Researches
                .Include(r => r.UploadedBy)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (research == null)
                return NotFound();

            var dto = _mapper.Map<ResearchDto>(research);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateResearchDto dto)
        {
            var research = _mapper.Map<Research>(dto);
            research.UploadedAt = DateTime.UtcNow;

            _context.Researches.Add(research);
            await _context.SaveChangesAsync();

            var result = _mapper.Map<ResearchDto>(research);
            return CreatedAtAction(nameof(Get), new { id = research.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateResearchDto dto)
        {
            var existing = await _context.Researches.FindAsync(id);
            if (existing == null)
                return NotFound();

            _mapper.Map(dto, existing);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var research = await _context.Researches.FindAsync(id);
            if (research == null)
                return NotFound();

            _context.Researches.Remove(research);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
