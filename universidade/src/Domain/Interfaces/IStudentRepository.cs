using System.Threading.Tasks;
using Universidade.Domain.Entities;

namespace Universidade.Domain.Interfaces
{
    public interface IStudentRepository : IRepository<Student>
    {
        Task<Student?> GetByEmailAsync(string email);
    }
}
