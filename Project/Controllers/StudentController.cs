using Microsoft.AspNetCore.Mvc;
using CertVerify.BLL.DTOs;
using CertVerify.BLL.Services;
using CertVerify.Guard;

namespace CertVerify.Controllers;

[Route("api/student")]
[ApiController]
[SessionAuthorizer]
public class StudentController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentController(IStudentService studentService) => _studentService = studentService;

    [HttpGet]
    public async Task<IActionResult> GetStudents() => Ok(await _studentService.GetStudents());

    [HttpGet("search")]
    public async Task<IActionResult> SearchStudents([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { message = "Search query q is required." });
        return Ok(await _studentService.SearchStudents(q));
    }

    [HttpGet("by-registration/{registrationNumber}")]
    public async Task<IActionResult> GetByRegistrationNumber(string registrationNumber)
    {
        var student = await _studentService.GetStudentByRegistrationNumber(registrationNumber);
        return student is null ? NotFound(new { message = "Student was not found." }) : Ok(student);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetStudent(Guid id)
    {
        var student = await _studentService.GetStudentById(id);
        return student is null ? NotFound(new { message = "Student was not found." }) : Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto studentDto)
    {
        var student = await _studentService.CreateStudent(studentDto);
        return student is null
            ? Conflict(new { message = "A student with this registration number already exists." })
            : CreatedAtAction(nameof(GetStudent), new { id = student.id }, student);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateStudent(Guid id, [FromBody] UpdateStudentDto studentDto)
    {
        var student = await _studentService.UpdateStudent(id, studentDto);
        if (student is not null) return Ok(student);
        return await _studentService.GetStudentById(id) is null
            ? NotFound(new { message = "Student was not found." })
            : Conflict(new { message = "A student with this registration number already exists." });
    }

    [HttpDelete("{id:guid}")]
    [SessionAuthorizer("Admin")]
    public async Task<IActionResult> DeleteStudent(Guid id) =>
        await _studentService.DeleteStudent(id)
            ? NoContent()
            : NotFound(new { message = "Student was not found." });
}
