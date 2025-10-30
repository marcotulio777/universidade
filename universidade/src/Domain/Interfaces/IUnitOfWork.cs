using System.Threading.Tasks;

namespace Universidade.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        IStudentRepository Students { get; }
        ICourseRepository Courses { get; }
        Task<int> CommitAsync();
    }
}
