namespace StudentManagementSystem.Exceptions
{
    public class StudentNotFoundException : Exception
    {
        public int StudentId { get; }

        public StudentNotFoundException(int studentId)
            : base($"Student with ID {studentId} was not found.")
        {
            StudentId = studentId;
        }

        public StudentNotFoundException(string message) : base(message) { }
    }
}
