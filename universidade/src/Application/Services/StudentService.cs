using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Universidade.Application.DTOs;
using Universidade.Application.Interfaces;
using Universidade.Domain.Interfaces;
using Universidade.Domain.Entities;

namespace Universidade.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _uow;

        public StudentService(IUnitOfWork uow) => _uow = uow;

        public async Task<StudentDto> CreateAsync(StudentDto dto)
        {
            var exists = await _uow.Students.GetByEmailAsync(dto.Email);
            if (exists != null) throw new InvalidOperationException("Email já cadastrado");

            var entity = new Student(dto.Name, dto.Email, dto.EnrollmentDate);
            await _uow.Students.AddAsync(entity);
            await _uow.CommitAsync();

            dto.Id = entity.Id;
            return dto;
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _uow.Students.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Aluno não encontrado");
            _uow.Students.Remove(entity);
            await _uow.CommitAsync();
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            var list = await _uow.Students.GetAllAsync();
            return list.Select(s => new StudentDto { Id = s.Id, Name = s.Name, Email = s.Email, EnrollmentDate = s.EnrollmentDate });
        }

        public async Task<StudentDto?> GetByIdAsync(Guid id)
        {
            var s = await _uow.Students.GetByIdAsync(id);
            if (s == null) return null;
            return new StudentDto { Id = s.Id, Name = s.Name, Email = s.Email, EnrollmentDate = s.EnrollmentDate };
        }

        public async Task UpdateAsync(StudentDto dto)
        {
            var entity = await _uow.Students.GetByIdAsync(dto.Id);
            if (entity == null) throw new KeyNotFoundException("Aluno não encontrado");
            entity.ChangeName(dto.Name);
            entity.ChangeEmail(dto.Email);
            await _uow.CommitAsync();
        }
    }
}
