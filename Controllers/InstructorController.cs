using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainWise.Data;
using TrainWise.Helpers;
using TrainWise.Models;
using TrainWise.Models.ViewModels;

namespace TrainWise.Controllers
{
    [Authorize(Roles = "Instructor")]
    public class InstructorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public InstructorController(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Helper: get the InstructorProfile for the logged-in user
        private async Task<InstructorProfile?> GetCurrentInstructorAsync()
        {
            var userId = _userManager.GetUserId(User);
            return await _context.InstructorProfiles
                .FirstOrDefaultAsync(i => i.ApplicationUserId == userId);
        }

        // GET: Instructor/MyCourses - courses assigned via the shadow join
        public async Task<IActionResult> MyCourses()
        {
            var instructor = await GetCurrentInstructorAsync();
            if (instructor == null) return Forbid();

            var courses = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Instructors)
                .Where(c => c.Instructors.Any(i => i.Id == instructor.Id))
                .ToListAsync();

            return View(courses);
        }

        // GET: Instructor/CourseStudents/5 - enrolled students for one course
        public async Task<IActionResult> CourseStudents(int? courseId)
        {
            if (courseId == null) return NotFound();

            var instructor = await GetCurrentInstructorAsync();
            if (instructor == null) return Forbid();

            var course = await _context.Courses
                .Include(c => c.Instructors)
                .Include(c => c.Enrollments)
                    .ThenInclude(e => e.StudentProfile)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null) return NotFound();

            // security: instructor can only open their own courses
            if (!course.Instructors.Any(i => i.Id == instructor.Id))
                return Forbid();

            ViewData["CourseTitle"] = course.Title;
            ViewData["CourseId"] = course.Id;
            return View(course.Enrollments.ToList());
        }

        // GET: Instructor/AddStudent?courseId=5
        public async Task<IActionResult> AddStudent(int? courseId)
        {
            if (courseId == null) return NotFound();

            var instructor = await GetCurrentInstructorAsync();
            if (instructor == null) return Forbid();

            var course = await _context.Courses
                .Include(c => c.Instructors)
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null) return NotFound();
            if (!course.Instructors.Any(i => i.Id == instructor.Id)) return Forbid();

            await PopulateAvailableStudents(course);

            var vm = new AddStudentViewModel
            {
                CourseId = course.Id,
                CourseTitle = course.Title
            };
            return View(vm);
        }

        // POST: Instructor/AddStudent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStudent(AddStudentViewModel model)
        {
            var instructor = await GetCurrentInstructorAsync();
            if (instructor == null) return Forbid();

            var course = await _context.Courses
                .Include(c => c.Instructors)
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == model.CourseId);

            if (course == null) return NotFound();
            if (!course.Instructors.Any(i => i.Id == instructor.Id)) return Forbid();

            // prevent duplicate enrollment
            bool alreadyEnrolled = course.Enrollments
                .Any(e => e.StudentProfileId == model.StudentProfileId);

            if (alreadyEnrolled)
                ModelState.AddModelError(string.Empty, "This student is already enrolled in the course.");

            if (!ModelState.IsValid)
            {
                await PopulateAvailableStudents(course);
                return View(model);
            }

            _context.Enrollments.Add(new Enrollment
            {
                CourseId = model.CourseId,
                StudentProfileId = model.StudentProfileId,
                EnrollmentDate = DateTime.Now
            });
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(CourseStudents), new { courseId = model.CourseId });
        }

        // GET: Instructor/RecordMark/5  (5 = EnrollmentId)
        public async Task<IActionResult> RecordMark(int? id)
        {
            if (id == null) return NotFound();

            var instructor = await GetCurrentInstructorAsync();
            if (instructor == null) return Forbid();

            var enrollment = await _context.Enrollments
                .Include(e => e.StudentProfile)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Instructors)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null) return NotFound();
            if (!enrollment.Course!.Instructors.Any(i => i.Id == instructor.Id)) return Forbid();

            var vm = new RecordMarkViewModel
            {
                EnrollmentId = enrollment.Id,
                StudentName = enrollment.StudentProfile!.FullName,
                CourseTitle = enrollment.Course!.Title,
                CourseId = enrollment.CourseId,
                Mark = enrollment.Mark
            };
            return View(vm);
        }

        // POST: Instructor/RecordMark
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordMark(RecordMarkViewModel model)
        {
            var instructor = await GetCurrentInstructorAsync();
            if (instructor == null) return Forbid();

            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                    .ThenInclude(c => c.Instructors)
                .FirstOrDefaultAsync(e => e.Id == model.EnrollmentId);

            if (enrollment == null) return NotFound();
            if (!enrollment.Course!.Instructors.Any(i => i.Id == instructor.Id)) return Forbid();

            if (!ModelState.IsValid) return View(model);

            // write to the bridge model: mark + auto letter grade
            enrollment.Mark = model.Mark;
            enrollment.Grade = GradeHelper.ToLetterGrade(model.Mark);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(CourseStudents), new { courseId = enrollment.CourseId });
        }

        // Helper: students who are NOT yet enrolled in this course
        private async Task PopulateAvailableStudents(Course course)
        {
            var enrolledIds = course.Enrollments.Select(e => e.StudentProfileId).ToHashSet();

            var available = await _context.StudentProfiles
                .Where(s => !enrolledIds.Contains(s.Id))
                .OrderBy(s => s.FullName)
                .ToListAsync();

            ViewBag.Students = new SelectList(available, "Id", "FullName");
        }
    }
}