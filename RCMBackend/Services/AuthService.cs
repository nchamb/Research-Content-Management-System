using Microsoft.EntityFrameworkCore;
using AutoMapper;
using RCMS.Data;
using RCMS.Models.Entities;
using RCMS.DTOs;

namespace RCMS.Services
{
    public class AuthService : IAuthService
    {
        private readonly RCMSContext _context;
        private readonly IJwtService _jwtService;
        private readonly IMapper _mapper;

        public AuthService(RCMSContext context, IJwtService jwtService, IMapper mapper)
        {
            _context = context;
            _jwtService = jwtService;
            _mapper = mapper;
        }

        // user login servce with JWT token generation
        // automapper is used to map user and dto properties
        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

            var token = _jwtService.GenerateToken(user);
            var response = _mapper.Map<AuthResponseDto>(user);
            response.Token = token;

            return response;
        }

        // user registration service with JWT token generation
        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return null;

            var user = _mapper.Map<User>(dto);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user);
            var response = _mapper.Map<AuthResponseDto>(user);
            response.Token = token;

            return response;
        }
    }
}