using System.ComponentModel.DataAnnotations;

namespace TrainWise.Models.ViewModels
{
    public class RecordMarkViewModel
    {
        public int EnrollmentId { get; set; }

        public string StudentName { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public int CourseId { get; set; }

        [Range(0, 100, ErrorMessage = "Mark must be between 0 and 100.")]
        [Display(Name = "Mark")]
        public int? Mark { get; set; }
    }
}