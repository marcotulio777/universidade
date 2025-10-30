using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces;
using Universidade.Infrastructure.Data;

namespace Universidade.Infrastructure.Repositories
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        private readonly UniversityDbContext _ctx;
        public CourseRepository(UniversityDbContext ctx) : base(ctx) { _ctx = ctx; }
    }
}
