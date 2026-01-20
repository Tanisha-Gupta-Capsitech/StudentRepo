using StudentManagement.DTOs;
using StudentManagement.DTOs.Student;
using StudentManagement.Models;
namespace StudentManagement.Interface.Services
{
    public interface IStudentService
    {
        List<StudentResponseDto> GetStudents();  
        StudentResponseDto AddStudent(StudentCreateDto dto);
        bool DeleteStudent(int id);
    }

}
