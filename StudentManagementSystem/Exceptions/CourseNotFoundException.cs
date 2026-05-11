namespace StudentManagementSystem.Exceptions
{
    public class CourseNotFoundException : Exception
    {
        public int CourseId { get; }

        public CourseNotFoundException(int courseId)
            : base($"Course with ID {courseId} was not found.")
        {
            CourseId = courseId;
        }

        public CourseNotFoundException(string message) : base(message) { }
    }
}
