using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainWise.Data;
using TrainWise.Helpers;
using TrainWise.Models;
using TrainWise.Models.ViewModels;

namespace TrainWise.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StudentController(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Helper: get the StudentProfile for the logged-in user
        private async Task<StudentProfile?> GetCurrentStudentAsync()
        {
            var userId = _userManager.GetUserId(User);
            return await _context.StudentProfiles
                .FirstOrDefaultAsync(s => s.ApplicationUserId == userId);
        }

        // GET: Student/MyCourses - the student's enrolled courses + grades
        public async Task<IActionResult> MyCourses()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return Forbid();

            var enrollments = await _context.Enrollments
                .Include(e => e.Course)
                    .ThenInclude(c => c!.Department)
                .Where(e => e.StudentProfileId == student.Id)
                .ToListAsync();

            ViewData["StudentName"] = student.FullName;
            return View(enrollments);
        }

        // GET: Student/Performance - GPA and standing
        public async Task<IActionResult> Performance()
        {
            var student = await GetCurrentStudentAsync();
            if (student == null) return Forbid();

            var enrollments = await _context.Enrollments
                .Include(e => e.Course)
                .Where(e => e.StudentProfileId == student.Id)
                .ToListAsync();

            // Only graded courses count toward GPA
            var graded = enrollments.Where(e => e.Mark != null).ToList();

            double gpa = 0;
            if (graded.Any())
            {
                gpa = graded
                    .Select(e => GradeHelper.ToGpaPoints(e.Grade))
                    .Average();
                gpa = Math.Round(gpa, 2);
            }

            var vm = new StudentDashboardViewModel
            {
                StudentName = student.FullName,
                Enrollments = enrollments,
                TotalCourses = enrollments.Count,
                GradedCourses = graded.Count,
                Gpa = gpa,
                Standing = GetStanding(gpa, graded.Count)
            };

            return View(vm);
        }

        // Simple performance label based on GPA
        private static string GetStanding(double gpa, int gradedCount)
        {
            if (gradedCount == 0) return "No grades yet";

            return gpa switch
            {
                >= 3.5 => "Excellent",
                >= 2.5 => "Good",
                >= 1.0 => "Needs Improvement",
                _ => "At Risk"
            };
        }
    }
}