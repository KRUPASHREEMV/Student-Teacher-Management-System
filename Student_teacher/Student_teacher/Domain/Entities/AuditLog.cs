using System;

namespace Student_teacher.Domain.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string Action { get; set; }
        public string EntityName { get; set; }
        public string Data { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
