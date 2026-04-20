using StudentManagementAPI.Models;

namespace StudentManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        private List<Student> students = new List<Student>()
        {
            new Student { Id = 1, Name = "Mustafa", Age = 22, Course = "C#", Email = "mustafa@gmail.com" },
            new Student { Id = 2, Name = "Ali", Age = 21, Course = "Java", Email = "ali@gmail.com" }
        };

        public List<Student> GetAllStudents()
        {
            return students;
        }

        public Student? GetStudentById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }

        public Student AddStudent(Student student)
        {
            student.Id = students.Max(s => s.Id) + 1;

            students.Add(student);

            return student;
        }

        public bool UpdateStudent(int id, Student student)
        {
            var existingStudent = students.FirstOrDefault(s => s.Id == id);

            if (existingStudent == null)
            {
                return false;
            }

            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
            existingStudent.Course = student.Course;
            existingStudent.Email = student.Email;

            return true;
        }

        public bool DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return false;
            }

            students.Remove(student);

            return true;
        }
    }
}