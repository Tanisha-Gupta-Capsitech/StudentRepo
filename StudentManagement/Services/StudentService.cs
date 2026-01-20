using StudentManagement.DTOs.Student;
using StudentManagement.Interface.Repositories;
using StudentManagement.Interface.Services;

using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public List<StudentResponseDto> GetStudents()
        {
            return _repo.GetAll().Select(s => new StudentResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Age = s.Age,
                Class = s.Class
            }).ToList();
        }

        public StudentResponseDto AddStudent(StudentCreateDto dto)
        {
            var student = new StudentName
            {
                Name = dto.Name,
                Age = dto.Age,
                Class = dto.Class
            };

            _repo.Add(student);

            return new StudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                Class = student.Class
            };
        }

        public bool DeleteStudent(int id)
        {
            var student = _repo.GetById(id);
            if (student == null)
                return false;

            _repo.SoftDelete(id);
            return true;
        }
    }
}
