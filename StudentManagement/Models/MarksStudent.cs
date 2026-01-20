using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class MarksStudent
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Marks { get; set; }

        public bool PassOrFail { get; set; }  
    }

}
