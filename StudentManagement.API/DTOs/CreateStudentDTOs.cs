using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class CreateStudentDto
    {
        [DefaultValue("Name")]
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2–100 characters")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name must contain letters only")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required")]
        [Range(18, 100, ErrorMessage = "Age must be between 18 and 100")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Course is required")]
        public string Course { get; set; } = string.Empty;

        [Required(ErrorMessage = "Year level is required")]
        [Range(1, 4, ErrorMessage = "Year level must be 1–4")]
        public int YearLevel { get; set; }
    }
}