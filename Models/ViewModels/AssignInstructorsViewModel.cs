namespace TrainWise.Models.ViewModels
{
    public class AssignInstructorsViewModel
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;

        // One row per instructor with a checkbox state
        public List<InstructorCheckbox> Instructors { get; set; } = new();
    }

    public class InstructorCheckbox
    {
        public int InstructorProfileId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public bool IsAssigned { get; set; }
    }
}