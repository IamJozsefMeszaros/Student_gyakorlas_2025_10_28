using Student_gyakorlas_2025_10_28_C_.Models;

namespace Student_gyakorlas_2025_10_28_C_
{
    public class CourseService : ICourseService
    {
        private readonly List<Course> _courses = new List<Course>();
        private readonly ILogger<CourseService> _logger;
        public CourseService(ILogger<CourseService> logger) {
            _courses = [];
            _logger = logger;
        }
        public void AddCourse(Course course)
        {
            if (course == null) throw new ArgumentNullException(nameof(course));
            else _courses.Add(course); 
        }

        public void DeleteCourse(int id)
        {
            _courses.RemoveAll(x => x.Id == id);
            _logger.LogInformation("Course deleted");
        }

        public Course GetCourseById(int id)
        {
            var course = _courses.Find(x => x.Id == id);
#pragma warning disable CS8603 // Possible null reference return.
            return course;
#pragma warning restore CS8603 // Possible null reference return.
        }

        public List<Course> GetCources()
        {
            return _courses;
        }

        public void UpdateCourse(Course course)
        {
            var oldItem = GetCourseById(course.Id);

            if (oldItem != null)
            {
                oldItem.Title = course.Title;
                oldItem.Credits = course.Credits;
            }

            _logger.LogInformation("Course updated");
        }
    }
}
