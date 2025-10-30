using System;

namespace Universidade.Domain.Entities
{
    public enum EnrollmentStatus { Active = 0, Cancelled = 1 }

    public class Enrollment
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid StudentId { get; private set; }
        public Student? Student { get; private set; }
        public Guid CourseId { get; private set; }
        public Course? Course { get; private set; }
        public EnrollmentStatus Status { get; private set; }

        protected Enrollment() { }

        public Enrollment(Guid studentId, Guid courseId)
        {
            StudentId = studentId;
            CourseId = courseId;
            Status = EnrollmentStatus.Active;
        }

        public void Cancel() => Status = EnrollmentStatus.Cancelled;
    }
}
