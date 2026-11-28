using System.ComponentModel.DataAnnotations;

namespace TrainWise.Models.ViewModels
{
    public class AddStudentViewModel
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a student.")]
        [Display(Name = "Student")]
        public int StudentProfileId { get; set; }
    }
}