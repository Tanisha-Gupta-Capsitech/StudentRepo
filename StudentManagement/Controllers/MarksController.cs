using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs.Marks;
using StudentManagement.Interface.Services;


namespace StudentManagement.Controllers
{
    [ApiController]
    [Route("api/marks")]
    public class MarksController : ControllerBase
    {
        private readonly IMarksService _service;

        public MarksController(IMarksService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetMarks());
        }

        [HttpPost]
        public IActionResult Post(MarksCreateDto dto)
        {
            _service.AddMarks(dto);
            return Ok("Marks Added");
        }
    }
}
