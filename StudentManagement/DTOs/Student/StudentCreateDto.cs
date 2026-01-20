using System.Security.Cryptography.X509Certificates;

namespace StudentManagement.DTOs.Student
{
    public class StudentCreateDto
    {
       public string Name { get; set; }
        public int Age { get; set; }

        public string Class { get; set; }

        bool IsDeleted { get; set; } = false;
    }
}
