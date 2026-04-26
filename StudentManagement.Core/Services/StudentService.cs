using StudentManagement.Core.Models;
using StudentManagement.Core.Interfaces;

namespace StudentManagement.Core.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        // GET ALL
        public bool GetAllStudents(out List<Student> students, out string message)
        {
            students = _repo.GetAllStudents();

            if (students == null || students.Count == 0)
            {
                message = "No students found.";
                return false;
            }

            message = "Students retrieved successfully.";
            return true;
        }

        // GET BY ID
        public bool GetStudentById(int id, out Student? student, out string message)
        {
            student = null;

            if (id <= 0)
            {
                message = "Invalid student ID.";
                return false;
            }

            student = _repo.GetStudentById(id);

            if (student == null)
            {
                message = "Student not found.";
                return false;
            }

            message = "Student retrieved successfully.";
            return true;
        }

        // ADD
        public bool AddStudent(Student student, out string message)
        {
            if (student == null)
            {
                message = "Invalid student data.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(student.Name))
            {
                message = "Name is required.";
                return false;
            }

            if (student.Age <= 15)
            {
                message = "Invalid age.";
                return false;
            }

            if (student.YearLevel < 1 || student.YearLevel > 4)
            {
                message = "Invalid year level.";
                return false;
            }

            if (_repo.AddStudent(student))
            {
                message = "Student added successfully.";
                return true;
            }

            message = "Failed to add student.";
            return false;
        }

        // UPDATE
        public (bool Success, string Message) UpdateStudent(Student student)
        {
            if (student == null)
                return (false, "Invalid student data.");

            if (!_repo.StudentExists(student.StudentID))
                return (false, "Student does not exist.");

            if (_repo.UpdateStudent(student))
                return (true, "Student updated successfully.");

            return (false, "Failed to update student.");
        }

        // DELETE
        public (bool Success, string Message) DeleteStudent(int id)
        {
            if (id <= 0)
                return (false, "Invalid student ID.");

            if (!_repo.StudentExists(id))
                return (false, "Student does not exist.");

            if (_repo.DeleteStudent(id))
                return (true, $"Student ID {id} deleted successfully.");

            return (false, "Failed to delete student.");
        }

        // SEARCH
        public (bool Success, List<Student> Students, string Message)
            SearchStudentByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, new List<Student>(), "Name is required.");

            var students = _repo.SearchStudentByName(name);

            if (students.Count == 0)
                return (false, students, "No student found.");

            return (true, students, "Students found.");
        }
    }
}