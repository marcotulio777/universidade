using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Universidade.Application.DTOs;

namespace Universidade.Application.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<StudentDto?> GetByIdAsync(Guid id);
        Task<StudentDto> CreateAsync(StudentDto dto);
        Task UpdateAsync(StudentDto dto);
        Task DeleteAsync(Guid id);
    }
}
