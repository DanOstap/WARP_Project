using Microsoft.AspNetCore.Mvc;
using WARP_Project.DTO.Interfaces;
using WARP_Project.DTO.UsersEntity;

namespace WARP_Project.Controllers;

[Route("/Students")]
[ApiController]
public class StudentController : ControllerBase
{
    private readonly IStudent _studentService;

    public StudentController(IStudent studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentResponse>>> GetAllStudents()
    {
        try
        {
            var students = await _studentService.GetAll();
            return Ok(students.Select(StudentResponse.FromEntity));
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponse>> GetStudentById(int id)
    {
        var student = await _studentService.GetById(id);
        if (student == null) return NotFound(new { message = "Can't find the user" });
        return Ok(StudentResponse.FromEntity(student));
    }

    [HttpPost]
    public async Task<ActionResult<StudentResponse>> PostNewStudent([FromBody] Create_User_Student model)
    {
        try
        {
            var student = await _studentService.CreateNew(model);
            return Ok(StudentResponse.FromEntity(student));
        }
        catch (Exception e)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    [HttpGet("search/{target}")]
    public async Task<ActionResult<IEnumerable<StudentResponse>>> GetStudentsByNameOrSurname(string target)
    {
        var students = await _studentService.GetByNameOrSurname(target);
        return Ok(students.Select(StudentResponse.FromEntity));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<StudentResponse>> DeleteStudent(int id)
    {
        var student = await _studentService.Delete(id);
        if (student == null) return NotFound(new { message = "Error, delete not confirmed" });
        return Ok(StudentResponse.FromEntity(student));
    }
}
