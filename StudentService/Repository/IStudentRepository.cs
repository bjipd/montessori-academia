using StudentService.Model;

namespace StudentService.Repository
{
    public interface IStudentRepository
    {
        List<Student> GetAllStudents();
        Student? GetStudent(Guid studentId);
        void UpdateStudent(Guid studentId);
    }
}