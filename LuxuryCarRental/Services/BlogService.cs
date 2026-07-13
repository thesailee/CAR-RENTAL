using LuxuryCarRental.Models;
using LuxuryCarRental.Repositories;

namespace LuxuryCarRental.Services
{
    public class BlogService : IBlogService
    {
        private readonly IBlogPostRepository _posts;

        public BlogService(IBlogPostRepository posts)
        {
            _posts = posts;
        }

        public Task<List<BlogPost>> GetAllAsync() => _posts.GetAllAsync();

        public Task<BlogPost?> GetByIdAsync(int id) => _posts.GetByIdAsync(id);

        public async Task CreateAsync(BlogPost post)
        {
            await _posts.AddAsync(post);
            await _posts.SaveChangesAsync();
        }

        public async Task UpdateAsync(BlogPost post)
        {
            _posts.Update(post);
            await _posts.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var post = await _posts.GetByIdAsync(id);
            if (post == null) return;
            _posts.Remove(post);
            await _posts.SaveChangesAsync();
        }
    }
}
