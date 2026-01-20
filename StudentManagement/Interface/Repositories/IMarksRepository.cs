using StudentManagement.Models;
namespace StudentManagement.Interface.Repositories
{
    public interface IMarksRepository
    {
        List<MarksStudent> GetAll();
        void Add(MarksStudent student);
    }
}
