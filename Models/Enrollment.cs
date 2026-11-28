using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainWise.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        // FK StudentProfile
        [Required]
        [Display(Name = "Student")]
        [ForeignKey(nameof(StudentProfile))]
        public int StudentProfileId { get; set; }
        public StudentProfile? StudentProfile { get; set; }

        // FK  Course
        [Required]
        [Display(Name = "Course")]
        [ForeignKey(nameof(Course))]
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        // Extra fields that make this a BRIDGE model 
        [Range(0, 100, ErrorMessage = "Mark must be between 0 and 100.")]
        [Display(Name = "Mark")]
        public int? Mark { get; set; }

        [StringLength(2)]
        [Display(Name = "Grade")]
        public string? Grade { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Enrollment Date")]
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

    }
}
