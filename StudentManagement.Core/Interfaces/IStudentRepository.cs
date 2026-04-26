using StudentManagement.Core.Models;

namespace StudentManagement.Core.Interfaces;

public interface IStudentRepository
{
	bool AddStudent(Student student);
	bool StudentExists(int id);
	bool DeleteStudent(int id);
	bool UpdateStudent(Student student);
	List<Student> SearchStudentByName(string name);
    List<Student> GetAllStudents();
    Student? GetStudentById(int id);
}