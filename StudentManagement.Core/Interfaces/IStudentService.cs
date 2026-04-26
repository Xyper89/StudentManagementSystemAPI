using StudentManagement.Core.Models;

namespace StudentManagement.Core.Interfaces
{
    public interface IStudentService
    {
        bool AddStudent(Student student, out string message);

        (bool Success, string Message)
            UpdateStudent(Student student);

        (bool Success, string Message)
            DeleteStudent(int id);

        (bool Success, List<Student> Students, string Message)
            SearchStudentByName(string name);

        bool GetAllStudents(out List<Student> students, out string message);

        bool GetStudentById(int id, out Student? student, out string message);
    }
}