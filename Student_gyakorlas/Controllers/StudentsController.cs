using Microsoft.AspNetCore.Mvc;
using Student_gyakorlas_2025_10_28_C_.Models;

namespace Student_gyakorlas_2025_10_28_C_.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        private StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("/api/students")]
        public ActionResult<List<Student>> GetStudents()
        {
            List<Student> students = _studentService.GetStudents();
            return Ok(students); ;
        }

        [HttpGet("/api/students/{id}")]
        public ActionResult GetStudent(int id)
        {
            var student = _studentService.GetStudentById(id);
            return Ok(student);
        }

        [HttpPost("/api/students")]
        public void AddStudent(Student student)
        {
            _studentService.AddStudent(student);
        }

        [HttpPut("/api/students/{id}")]
        public void UpdateStudent(Student student)
        {
            _studentService.UpdateStudent(student);
        }

        [HttpDelete("/api/students/{id}")]
        public void DeleteStudent(int id)
        {
            _studentService.DeleteStudent(id);
        }
    }
}
