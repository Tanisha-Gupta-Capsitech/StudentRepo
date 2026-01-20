using StudentManagement.Models;

namespace StudentManagement.Interface.Repositories
{
    public interface IStudentRepository
    {
        List<StudentName> GetAll();
        StudentName GetById(int id);
        void Add(StudentName student);
        void SoftDelete(int id);
    }
}
