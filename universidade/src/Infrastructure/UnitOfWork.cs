using System.Threading.Tasks;
using Universidade.Domain.Interfaces;
using Universidade.Infrastructure.Data;
using Universidade.Infrastructure.Repositories;

namespace Universidade.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly UniversityDbContext _context;
        public IStudentRepository Students { get; }
        public ICourseRepository Courses { get; }

        public UnitOfWork(UniversityDbContext context)
        {
            _context = context;
            Students = new StudentRepository(context);
            Courses = new CourseRepository(context);
        }

        public async Task<int> CommitAsync() => await _context.SaveChangesAsync();
    }
}
