using System;
using System.Collections.Generic;

namespace Student_teacher.Domain.Entities
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation property for the one-to-many relationship
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
