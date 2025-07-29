using RCMS.Models.Entities;

namespace RCMS.Services
{
    public interface IResearchService
    {
        Task<IEnumerable<Research>> GetAllResearchAsync();
        Task<Research> GetResearchByIdAsync(int id);
        Task<Research> UploadResearchAsync(Research research);
        Task UpdateResearchAsync(Research research);
        Task DeleteResearchAsync(int id);
    }

}
