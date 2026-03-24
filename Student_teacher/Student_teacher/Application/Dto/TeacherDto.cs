namespace Student_teacher.Application.Dto
{
    public class TeacherDto
    {
        public int ? Id { get; set; }      // Added Id property
        public string Name { get; set; }
        public List<StudentDto>? Student { get; set; }
    }
}
