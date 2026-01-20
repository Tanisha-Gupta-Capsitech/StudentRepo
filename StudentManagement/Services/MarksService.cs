using StudentManagement.DTOs.Marks;
using StudentManagement.Interface.Repositories;

using StudentManagement.Interface.Services;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class MarksService : IMarksService
    {
        private readonly IMarksRepository _repo;

        public MarksService(IMarksRepository repo)
        {
            _repo = repo;
        }

        public List<MarksResponseDto> GetMarks()
        {
            return _repo.GetAll().Select(m => new MarksResponseDto
            {
                Id = m.Id,
                Name = m.Name,
                Marks = m.Marks,
                PassOrFail = m.PassOrFail
            }).ToList();
        }

        public void AddMarks(MarksCreateDto dto)
        {
            var marks = new MarksStudent
            {
                Name = dto.Name,
                Marks = dto.Marks,
                PassOrFail = dto.Marks >= 40
            };

            _repo.Add(marks);
        }
    }

}
