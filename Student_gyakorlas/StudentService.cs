using Student_gyakorlas_2025_10_28_C_.Models;

namespace Student_gyakorlas_2025_10_28_C_
{
    public class StudentService : IStudentService
    {
        private readonly List<Student> _students = new List<Student>();
        private readonly ILogger<StudentService> _logger;
        public StudentService(ILogger<StudentService> logger)
        {
            _students = [];
            _logger = logger;
        }
        public List<Student> GetStudents()
        {
            return _students;
        }

        public Student GetStudentById(int id)
        {
            var student = _students.Find(s =>  s.Id == id);
            return student;
        }

        public void AddStudent(Student student)
        {
            if (student is not null)
            {
                _students.Add(student);
            }

            _logger.LogInformation("Student added: {@Student}", student);
        }

        public void UpdateStudent(Student student)
        {
            var oldItem = GetStudentById(student.Id);

            if (oldItem != null)
            {
                oldItem.Name = student.Name;
                oldItem.Email = student.Email;
                oldItem.Age = student.Age;
            }

            _logger.LogInformation("Student updated");
        }

        public void DeleteStudent(int id)
        {
            _students.RemoveAll(p => p.Id == id);
            _logger.LogInformation("Student deleted");
        }
    }
}
