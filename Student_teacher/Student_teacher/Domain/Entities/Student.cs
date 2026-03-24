using System;

namespace Student_teacher.Domain.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }

        // Foreign key for the Teacher
        public int TeacherId { get; set; }

        // Navigation property for the Teacher
        public Teacher Teacher { get; set; }
    }
}
