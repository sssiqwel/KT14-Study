using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademicManagement.Models;

public class Teacher
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите ФИО")]
    [StringLength(150)]
    [Display(Name = "ФИО")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(150)]
    [EmailAddress]
    [Display(Name = "Электронная почта")]
    public string? Email { get; set; }

    [StringLength(100)]
    [Display(Name = "Кафедра")]
    public string? Department { get; set; }

    [InverseProperty(nameof(Course.Teacher))]
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
