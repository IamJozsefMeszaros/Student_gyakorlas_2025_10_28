using Microsoft.AspNetCore.Mvc;
using Student_gyakorlas_2025_10_28_C_.Models;

namespace Student_gyakorlas_2025_10_28_C_
{
    public interface IStudentService
    {
        List<Student> GetStudents();
        Student GetStudentById(int id);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void DeleteStudent(int id);
    }
}
