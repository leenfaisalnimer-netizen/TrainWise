namespace TrainWise.Helpers
{
    public static class GradeHelper
    {
        // Converts a numeric mark (0-100) into a letter grade.
        public static string ToLetterGrade(int? mark)
        {
            if (mark == null) return "-";

            return mark switch
            {
                >= 90 => "A",
                >= 80 => "B",
                >= 70 => "C",
                >= 60 => "D",
                _ => "F"
            };
        }

        // Converts a letter grade into GPA points (4.0 scale). Used in Segment 6.
        public static double ToGpaPoints(string? grade)
        {
            return grade switch
            {
                "A" => 4.0,
                "B" => 3.0,
                "C" => 2.0,
                "D" => 1.0,
                "F" => 0.0,
                _ => 0.0
            };
        }
    }
}