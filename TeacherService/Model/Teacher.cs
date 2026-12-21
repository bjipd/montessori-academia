namespace TeacherService.Model
{
    public class Teacher
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ClassTaught { get; set; } = string.Empty;
        public string? Subject { get; set; }
        public string School { get; set; } = string.Empty;
    }
}