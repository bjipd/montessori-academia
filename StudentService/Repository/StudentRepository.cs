using StudentService.Model;

namespace StudentService.Repository
{
    public class StudentRepository : IStudentRepository
    {
        //PRS
        private readonly static List<Student> _students = StudentSeed();

        public static List<Student> StudentSeed()
        {
            var result = new List<Student>()
            {
                new Student
                {
                    Id = Guid.Parse("12030300-4222-4222-A422-000000000001"),
                    Name = "John Doe",
                    SchoolClass = "JSS 1",
                    School = "Homat College"

                },
                new Student
                {
                    Id = Guid.Parse("12030300-4222-4222-A422-000000000002"),
                    Name = "Jane Streets",
                    SchoolClass = "JSS 3",
                    School = "LSCSMCI"

                }
            };
            return result;
        }
        public List<Student> GetAllStudents()
        {
            return _students;   
        }

        public Student? GetStudent(Guid studentId)
        {
            return _students.FirstOrDefault(student => student.Id == studentId);
        }

        public void UpdateStudent(Guid studentId)
        {
            throw new NotImplementedException();
        }
    }
}