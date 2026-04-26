using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs;
public class StudentDto
{
    public int StudentID { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    [Required]
    public string Course { get; set; } = string.Empty;

    
    public int YearLevel { get; set; }
}