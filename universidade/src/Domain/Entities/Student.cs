using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Universidade.Domain.Entities
{
    public class Student
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        public string Name { get; private set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; private set; } = null!;

        public DateTime EnrollmentDate { get; private set; }

        public ICollection<Enrollment> Enrollments { get; private set; } = new List<Enrollment>();

        protected Student() { }

        public Student(string name, string email, DateTime enrollmentDate)
        {
            ChangeName(name);
            ChangeEmail(email);
            EnrollmentDate = enrollmentDate;
        }

        public void ChangeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required");
            Name = name.Trim();
        }

        public void ChangeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email required");
            Email = email.Trim();
        }
    }
}
