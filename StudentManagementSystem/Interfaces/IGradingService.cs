using StudentManagementSystem.Model;

namespace StudentManagementSystem.Interfaces
{
    public interface IGradingService
    {
        void AddGrade(Student student, Course course, double gradeValue);
        double GetAverageGrade(Student student);
        double GetCourseAverage(Course course);
        List<Grade> GetStudentGrades(Student student);
    }
}
