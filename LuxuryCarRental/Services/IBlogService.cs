using LuxuryCarRental.Models;

namespace LuxuryCarRental.Services
{
    public interface IBlogService
    {
        Task<List<BlogPost>> GetAllAsync();
        Task<BlogPost?> GetByIdAsync(int id);
        Task CreateAsync(BlogPost post);
        Task UpdateAsync(BlogPost post);
        Task DeleteAsync(int id);
    }
}
