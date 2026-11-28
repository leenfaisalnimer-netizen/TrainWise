using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainWise.Models
{
    public class Course
    {
        [Display(Name = "Active (visible in catalog)")]
        public bool IsActive { get; set; } = true;


        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Course Title")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Range(1, 10)]
        [Display(Name = "Credit Hours")]
        public int Credits { get; set; }

        // 12M side a Course belongs to one Department
        [Required(ErrorMessage = "Please select a department.")]
        [Display(Name = "Department")]
        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        // M2M (BRIDGE)   Course - StudentProfile via Enrollment
        [Display(Name = "Enrollments")]
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        // M2M (SHADOW)   Course - InstructorProfile
        [Display(Name = "Instructors")]
        public ICollection<InstructorProfile> Instructors { get; set; } = new List<InstructorProfile>();
     
    }
}