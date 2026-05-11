namespace StudentManagementSystem.Exceptions
{
    public class InvalidGradeException : Exception
    {
        public double AttemptedValue { get; }

        public InvalidGradeException(double attemptedValue)
            : base($"Grade value '{attemptedValue}' is invalid. Grades must be between 0 and 100.")
        {
            AttemptedValue = attemptedValue;
        }

        public InvalidGradeException(string message) : base(message) { }
    }
}
