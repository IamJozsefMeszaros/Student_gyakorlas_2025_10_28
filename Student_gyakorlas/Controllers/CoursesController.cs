using Microsoft.AspNetCore.Mvc;
using Student_gyakorlas_2025_10_28_C_.Models;

namespace Student_gyakorlas_2025_10_28_C_.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        private CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet("/api/courses")]
        public ActionResult<List<Course>> GetCourses()
        {
            List<Course> courses = _courseService.GetCources();
            return Ok(courses);
        }

        [HttpGet("/api/courses/{id}")]
        public ActionResult GetCourse(int id)
        {
            var course = _courseService.GetCourseById(id);
            return Ok(course);
        }

        [HttpPost("/api/courses")]
        public void AddCourse(Course course)
        {
            _courseService.AddCourse(course);
        }

        [HttpPut("/api/courses/{id}")]
        public void UpdateCourse(Course course)
        {
            _courseService.UpdateCourse(course);
        }

        [HttpDelete("/api/courses/{id}")]
        public void DeleteCourse(int id)
        {
            _courseService.DeleteCourse(id);
        }
    }
}
