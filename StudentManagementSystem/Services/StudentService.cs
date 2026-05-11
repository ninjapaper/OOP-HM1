using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Model;

namespace StudentManagementSystem.Services
{
    public class StudentService
    {
        private readonly List<Student> _students = new();
        private int _nextId = 1;

        public Student CreateStudent(string firstName, string lastName, string email, string major)
        {
            var student = new Student(_nextId++, firstName, lastName, email, major);
            _students.Add(student);
            return student;
        }

        public Student GetById(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                throw new StudentNotFoundException(id);
            return student;
        }

        public List<Student> GetAll() => new List<Student>(_students);

        public void RemoveStudent(int id)
        {
            var student = GetById(id); // throws if not found
            _students.Remove(student);
        }

        public List<Student> GetStudentsByCourse(Course course)
        {
            return _students.Where(s => s.EnrolledCourses.Any(c => c.Id == course.Id)).ToList();
        }
    }
}
