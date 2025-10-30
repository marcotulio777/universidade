using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Universidade.Domain.Entities
{
    public class Course
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        public string Title { get; private set; } = null!;

        public int Credits { get; private set; }

        public ICollection<Enrollment> Enrollments { get; private set; } = new List<Enrollment>();

        protected Course() { }

        public Course(string title, int credits)
        {
            ChangeTitle(title);
            ChangeCredits(credits);
        }

        public void ChangeTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title required");
            Title = title.Trim();
        }

        public void ChangeCredits(int credits)
        {
            if (credits <= 0) throw new ArgumentException("Credits must be > 0");
            Credits = credits;
        }
    }
}
