using RCMS.Models.Entities;

namespace RCMS.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}