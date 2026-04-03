using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AcademicManagement.ViewModels;

public class CourseFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите название")]
    [StringLength(200)]
    [Display(Name = "Название курса")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Display(Name = "Преподаватель")]
    public int TeacherId { get; set; }

    /// <summary>Идентификаторы студентов, записанных на курс (из формы с чекбоксами).</summary>
    public List<int>? SelectedStudentIds { get; set; }

    public List<SelectListItem> TeacherList { get; set; } = new();
    public List<StudentCheckboxItem> StudentsForEnrollment { get; set; } = new();
}

public class StudentCheckboxItem
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}
