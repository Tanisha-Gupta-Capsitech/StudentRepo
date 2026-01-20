using StudentManagement.Interface.Repositories;
using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private static List<StudentName> students = new();
        private static int id = 1;

        public List<StudentName> GetAll()
        {
            return students.Where(s => !s.IsDeleted).ToList();
        }

        public StudentName GetById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id && !s.IsDeleted);
        }

        public void Add(StudentName student)
        {
            student.Id = id++;
            students.Add(student);
        }

        public void SoftDelete(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                student.IsDeleted = true;
            }
        }
    }
}
