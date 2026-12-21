using TeacherService.Model;

namespace TeacherService.Repository
{
    public interface ITeacherRepository
    {
        List<Teacher> GetAllTeachers();
        Teacher? GetTeacher(Guid teacherId);
        Boolean AddTeacher(Teacher teacher);
    }
}