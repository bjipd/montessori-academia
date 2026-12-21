using Microsoft.AspNetCore.Mvc;
using TeacherService.Repository;

namespace TeacherService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherRepository _teacherRepository;
        public TeacherController(ITeacherRepository teacherRepository)
        {
            this._teacherRepository = teacherRepository;
        }

        [HttpGet]
        public IActionResult GetAllTeachers()
        {
            var teachers = _teacherRepository.GetAllTeachers();
            return Ok(teachers);
        }

        [HttpGet("{teacherId:Guid}")]
        public IActionResult GetTeacher(Guid teacherId)
        {
            var teacher = _teacherRepository.GetTeacher(teacherId);
            if(teacher is null) return NotFound();
            return Ok(teacher);
        }
    }
}