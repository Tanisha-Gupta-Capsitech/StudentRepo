using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs.Student;
using StudentManagement.Interface.Services;


namespace StudentManagement.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetStudents());
        }

        [HttpPost]
        public IActionResult Post(StudentCreateDto dto)
        {
            var result = _service.AddStudent(dto);
            return Ok(result);  
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _service.DeleteStudent(id);
            if (!result)
                return NotFound("Student not found");

            return Ok("Student soft deleted");
            return Ok(result);
        }
    }

}

