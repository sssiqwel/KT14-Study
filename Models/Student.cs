using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademicManagement.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите ФИО")]
    [StringLength(150)]
    [Display(Name = "ФИО")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Номер зачётной книжки")]
    public string? StudentNumber { get; set; }

    [InverseProperty(nameof(StudentCourse.Student))]
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
}
