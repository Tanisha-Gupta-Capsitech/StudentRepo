using StudentManagement.Interface.Repositories;
using StudentManagement.Models;
namespace StudentManagement.Repositories
{
    public class MarksRepository:IMarksRepository
    {
        private static List<MarksStudent> marks = new();
        private static int id = 1;
        public List<MarksStudent> GetAll() => marks;
        public void Add(MarksStudent mark)
        {
            mark.Id = id++;
            marks.Add(mark);

        }

    }
}
