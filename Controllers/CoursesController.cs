using AcademicManagement.Data;
using AcademicManagement.Models;
using AcademicManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AcademicManagement.Controllers;

public class CoursesController : Controller
{
    private readonly AcademicDbContext _context;

    public CoursesController(AcademicDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var list = await _context.Courses
            .AsNoTracking()
            .Include(c => c.Teacher)
            .Include(c => c.StudentCourses)
            .OrderBy(c => c.Title)
            .ToListAsync();

        return View(list);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var course = await _context.Courses
            .AsNoTracking()
            .Include(c => c.Teacher)
            .Include(c => c.StudentCourses)
            .ThenInclude(sc => sc.Student)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (course == null)
            return NotFound();

        return View(course);
    }

    public async Task<IActionResult> Create()
    {
        var vm = await BuildCourseFormViewModelAsync(new CourseFormViewModel());
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseFormViewModel vm)
    {
        if (!await _context.Teachers.AnyAsync(t => t.Id == vm.TeacherId))
            ModelState.AddModelError(nameof(vm.TeacherId), "Выберите преподавателя.");

        if (ModelState.IsValid)
        {
            var course = new Course
            {
                Title = vm.Title,
                Description = vm.Description,
                TeacherId = vm.TeacherId
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            await SyncStudentEnrollmentsAsync(course.Id, vm.SelectedStudentIds ?? new List<int>());
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await PopulateListsAsync(vm, null);
        return View(vm);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var course = await _context.Courses
            .Include(c => c.StudentCourses)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
            return NotFound();

        var enrolledIds = course.StudentCourses.Select(sc => sc.StudentId).ToHashSet();
        var vm = new CourseFormViewModel
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            TeacherId = course.TeacherId,
            SelectedStudentIds = enrolledIds.ToList()
        };

        await PopulateListsAsync(vm, enrolledIds);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CourseFormViewModel vm)
    {
        if (id != vm.Id)
            return NotFound();

        if (!await _context.Teachers.AnyAsync(t => t.Id == vm.TeacherId))
            ModelState.AddModelError(nameof(vm.TeacherId), "Выберите преподавателя.");

        if (ModelState.IsValid)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (course == null)
                return NotFound();

            course.Title = vm.Title;
            course.Description = vm.Description;
            course.TeacherId = vm.TeacherId;

            await SyncStudentEnrollmentsAsync(course.Id, vm.SelectedStudentIds ?? new List<int>());
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await PopulateListsAsync(vm, (vm.SelectedStudentIds ?? new List<int>()).ToHashSet());
        return View(vm);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var course = await _context.Courses
            .AsNoTracking()
            .Include(c => c.Teacher)
            .Include(c => c.StudentCourses)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (course == null)
            return NotFound();

        return View(course);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course != null)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<CourseFormViewModel> BuildCourseFormViewModelAsync(CourseFormViewModel vm)
    {
        await PopulateListsAsync(vm, null);
        return vm;
    }

    private async Task PopulateListsAsync(CourseFormViewModel vm, HashSet<int>? enrolledIds)
    {
        vm.TeacherList = await _context.Teachers
            .AsNoTracking()
            .OrderBy(t => t.FullName)
            .Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.FullName,
                Selected = t.Id == vm.TeacherId
            })
            .ToListAsync();

        var students = await _context.Students
            .AsNoTracking()
            .OrderBy(s => s.FullName)
            .ToListAsync();

        vm.StudentsForEnrollment = students.Select(s => new StudentCheckboxItem
        {
            Id = s.Id,
            DisplayName = string.IsNullOrEmpty(s.StudentNumber)
                ? s.FullName
                : $"{s.FullName} ({s.StudentNumber})",
            IsSelected = enrolledIds?.Contains(s.Id) == true || (vm.SelectedStudentIds ?? new List<int>()).Contains(s.Id)
        }).ToList();
    }

    private async Task SyncStudentEnrollmentsAsync(int courseId, List<int> selectedStudentIds)
    {
        var desired = selectedStudentIds.Distinct().ToHashSet();
        var existing = await _context.StudentCourses
            .Where(sc => sc.CourseId == courseId)
            .ToListAsync();

        foreach (var row in existing.Where(sc => !desired.Contains(sc.StudentId)))
            _context.StudentCourses.Remove(row);

        var currentIds = existing.Select(sc => sc.StudentId).ToHashSet();
        foreach (var sid in desired.Where(sid => !currentIds.Contains(sid)))
        {
            if (await _context.Students.AnyAsync(s => s.Id == sid))
                _context.StudentCourses.Add(new StudentCourse { StudentId = sid, CourseId = courseId });
        }
    }
}
