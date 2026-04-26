using Microsoft.AspNetCore.Mvc;
using StudentManagement.Core.Models;
using StudentManagement.API.DTOs;
using StudentManagement.Core.Interfaces;

namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(
            IStudentService service,
            ILogger<StudentsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        private static StudentDto Map(Student s)    
        {
            return new StudentDto
            {
                StudentID = s.StudentID,
                Name = s.Name,
                Age = s.Age,
                Course = s.Course,
                YearLevel = s.YearLevel
            };
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var success = _service.GetAllStudents(out var students, out var message);

            if (!success)
            {
                return NotFound(new
                {
                    success,
                    message,
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success,
                message,
                data = students.Select(Map)
            });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var success = _service.GetStudentById(id, out var student, out var message);

            if (!success || student == null)
            {
                return NotFound(new
                {
                    success,
                    message,
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success,
                message,
                data = Map(student)
            });
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateStudentDto dto)
        {
            var student = new Student
            {
                Name = dto.Name?.Trim() ?? string.Empty,
                Age = dto.Age,
                Course = dto.Course?.Trim() ?? string.Empty,
                YearLevel = dto.YearLevel
            };

            var success = _service.AddStudent(student, out var message);

            if (!success)
            {
                return BadRequest(new
                {
                    success,
                    message,
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success,
                message,
                data = (object?)null
            });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CreateStudentDto dto)
        {
            var student = new Student
            {
                StudentID = id,
                Name = dto.Name?.Trim() ?? string.Empty,
                Age = dto.Age,
                Course = dto.Course?.Trim() ?? string.Empty,
                YearLevel = dto.YearLevel
            };

            var result = _service.UpdateStudent(student);

            if (!result.Success)
            {
                return NotFound(new
                {
                    success = result.Success,
                    message = result.Message,
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success = result.Success,
                message = result.Message,
                data = (object?)null
            });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _service.DeleteStudent(id);

            if (!result.Success)
            {
                return NotFound(new
                {
                    success = result.Success,
                    message = result.Message,
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success = result.Success,
                message = result.Message,
                data = (object?)null
            });
        }

        [HttpGet("search")]
        public IActionResult Search(string name)
        {
            var searchName = name?.Trim() ?? string.Empty;

            var result = _service.SearchStudentByName(searchName);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = result.Success,
                    message = result.Message,
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success = result.Success,
                message = result.Message,
                data = result.Students.Select(Map)
            });
        }
    }
}