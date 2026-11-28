namespace TrainWise.Models.ViewModels
{
    public class StudentDashboardViewModel
    {
        public string StudentName { get; set; } = string.Empty;

        public List<Enrollment> Enrollments { get; set; } = new();

        // Performance summary
        public int TotalCourses { get; set; }
        public int GradedCourses { get; set; }
        public double Gpa { get; set; }
        public string Standing { get; set; } = string.Empty;
    }
}