using TeacherService.Model;

namespace TeacherService.Repository
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly static List<Teacher> _teachers = TeacherSeed();

        public static List<Teacher> TeacherSeed()
        {
            var result = new List<Teacher>()
            {
                new Teacher
                {
                    Id = Guid.Parse("12030300-4222-4222-A422-000000000001"),
                    Name = "Michael Jackson",
                    ClassTaught = "Jss 3",
                    Subject = "Maths",
                    School = "Homat College"
                },
                new Teacher
                {
                    Id = Guid.Parse("12030300-4222-4222-A422-000000000002"),
                    Name = "Barbara Streisland",
                    ClassTaught = "Jss 1",
                    Subject = "English Language",
                    School = "LSCSMCI"
                }
            };
            return result;
        }
        public bool AddTeacher(Teacher teacher)
        {
            throw new NotImplementedException();
        }

        public List<Teacher> GetAllTeachers()
        {
            return _teachers;
        }

        public Teacher? GetTeacher(Guid teacherId)
        {
            return _teachers.FirstOrDefault(teacher => teacher.Id == teacherId);
        }
    }
}