namespace StudentService.Model
{
    public class Student
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SchoolClass { get; set; } = string.Empty;
        public string School { get; set; } = string.Empty;
    }
}