using Microsoft.AspNetCore.Mvc;
using StudentService.Repository;

namespace StudentService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            this._studentRepository = studentRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_studentRepository.GetAllStudents());
        }

        [HttpGet("{studentId:Guid}")]
        public IActionResult GetStudent(Guid studentId)
        {
            var student = _studentRepository.GetStudent(studentId);
            if(student is null) return NotFound();

            return Ok(student);
        }
    }
}