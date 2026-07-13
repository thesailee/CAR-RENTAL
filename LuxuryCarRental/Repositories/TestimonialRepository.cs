using LuxuryCarRental.Data;
using LuxuryCarRental.Models;

namespace LuxuryCarRental.Repositories
{
    public class TestimonialRepository : Repository<Testimonial>, ITestimonialRepository
    {
        public TestimonialRepository(LuxuryCarDbContext context) : base(context) { }
    }
}
