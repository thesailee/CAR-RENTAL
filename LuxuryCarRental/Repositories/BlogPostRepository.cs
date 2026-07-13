using LuxuryCarRental.Data;
using LuxuryCarRental.Models;

namespace LuxuryCarRental.Repositories
{
    public class BlogPostRepository : Repository<BlogPost>, IBlogPostRepository
    {
        public BlogPostRepository(LuxuryCarDbContext context) : base(context) { }
    }
}
