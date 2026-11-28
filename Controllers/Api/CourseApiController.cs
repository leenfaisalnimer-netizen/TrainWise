using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainWise.Data;
using TrainWise.Models;
using TrainWise.Models.DTOs;

namespace TrainWise.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CourseApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/CourseApi  -> returns a flat collection (200 OK)
        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _context.Courses
                .Include(c => c.Department)
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.Description,
                    c.Credits,
                    DepartmentName = c.Department.Name
                })
                .ToListAsync();

            return Ok(courses);
        }

        // POST: api/CourseApi  -> create using the DTO
        [HttpPost]
        public async Task<IActionResult> CreateCourse(CreateCourseDTO dto)
        {
            // make sure the department exists (like your AuthorId check)
            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
            if (!departmentExists)
            {
                return BadRequest("Department not found");
            }

            var newCourse = new Course
            {
                Title = dto.Title,
                Description = dto.Description,
                Credits = dto.Credits,
                DepartmentId = dto.DepartmentId
            };

            _context.Courses.Add(newCourse);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                newCourse.Id,
                newCourse.Title,
                newCourse.Credits,
                newCourse.DepartmentId
            });
        }

        // PUT: api/CourseApi/5  -> update
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id, CreateCourseDTO dto)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
            if (!departmentExists)
            {
                return BadRequest("Department not found");
            }

            course.Title = dto.Title;
            course.Description = dto.Description;
            course.Credits = dto.Credits;
            course.DepartmentId = dto.DepartmentId;

            await _context.SaveChangesAsync();
            return Ok();
        }

        // DELETE: api/CourseApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var courseToDelete = await _context.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (courseToDelete == null)
            {
                return NotFound();
            }

            // Guard: prevent deleting a course that has enrolled students
            if (courseToDelete.Enrollments.Any())
            {
                return BadRequest("Cannot delete a course that has enrolled students. Remove enrollments first.");
            }

            _context.Courses.Remove(courseToDelete);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}