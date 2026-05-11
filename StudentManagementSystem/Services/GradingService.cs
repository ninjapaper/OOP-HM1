using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Interfaces;
using StudentManagementSystem.Model;

namespace StudentManagementSystem.Services
{
    public class GradingService : IGradingService
    {
        public void AddGrade(Student student, Course course, double gradeValue)
        {
            if (gradeValue < 0 || gradeValue > 100)
                throw new InvalidGradeException(gradeValue);

            if (!student.EnrolledCourses.Any(c => c.Id == course.Id))
                throw new InvalidGradeException(
                    $"Student '{student.FullName}' is not enrolled in course '{course.Name}'. Cannot assign a grade.");

            // Replace existing grade for the same course if it exists
            var existing = student.Grades.FirstOrDefault(g => g.CourseId == course.Id);
            if (existing != null)
                student.Grades.Remove(existing);

            student.Grades.Add(new Grade(course.Id, course.Name, gradeValue));
        }

        public double GetAverageGrade(Student student)
        {
            return student.GetAverageGrade();
        }

        public double GetCourseAverage(Course course)
        {
            var gradesInCourse = course.EnrolledStudents
                .SelectMany(s => s.Grades)
                .Where(g => g.CourseId == course.Id)
                .ToList();

            if (gradesInCourse.Count == 0) return 0.0;
            return gradesInCourse.Average(g => g.Value);
        }

        public List<Grade> GetStudentGrades(Student student)
        {
            return new List<Grade>(student.Grades);
        }
    }
}
