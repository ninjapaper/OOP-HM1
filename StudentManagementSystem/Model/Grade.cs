namespace StudentManagementSystem.Model
{
    public class Grade
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public double Value { get; set; }
        public DateTime DateAssigned { get; set; }

        public Grade(int courseId, string courseName, double value)
        {
            CourseId = courseId;
            CourseName = courseName;
            Value = value;
            DateAssigned = DateTime.Now;
        }

        public override string ToString()
        {
            return $"  Course: {CourseName,-25} Grade: {Value:F1}   ({DateAssigned:yyyy-MM-dd})";
        }
    }
}
