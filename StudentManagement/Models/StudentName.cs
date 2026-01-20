using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class StudentName
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public int Age { get; set; }


        public string Class { get; set; }
        public bool IsDeleted { get; internal set; }
    }
}
