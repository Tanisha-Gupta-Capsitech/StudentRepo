using StudentManagement.DTOs.Marks;

namespace StudentManagement.Interface.Services
{
    public interface IMarksService
    {
        List<MarksResponseDto> GetMarks();
        void AddMarks(MarksCreateDto dto);
    }
}
