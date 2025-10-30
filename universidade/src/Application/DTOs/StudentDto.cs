using System;
using System.ComponentModel.DataAnnotations;

namespace Universidade.Application.DTOs
{
    public class StudentDto
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [DataType(DataType.Date)]
        public DateTime EnrollmentDate { get; set; }
    }
}
