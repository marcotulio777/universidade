using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces;
using Universidade.Infrastructure.Data;

namespace Universidade.Infrastructure.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        private readonly UniversityDbContext _ctx;
        public StudentRepository(UniversityDbContext ctx) : base(ctx) { _ctx = ctx; }

        public async Task<Student?> GetByEmailAsync(string email)
        {
            return await _ctx.Students.FirstOrDefaultAsync(s => s.Email == email);
        }
    }
}
