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

    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentResponse>> UpdateStudent(int id, [FromBody] UpdateStudentRequest request)
    {
        try
        {
            var model = new Student
            {
                Student_Id = id,
                Student_Name = request.Student_Name,
                Student_Surname = request.Student_Surname,
                Student_Group_Id = request.Student_Group_Id,
                Student_Email = request.Student_Email,
                Student_Password = request.Student_Password ?? string.Empty
            };

            var updated = await _studentService.UpdateData(id, model);
            if (updated == null) return NotFound(new { message = "Can't find the user" });
            return Ok(StudentResponse.FromEntity(updated));
        }
        catch (Exception e)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<StudentResponse>> DeleteStudent(int id)
    {
        var student = await _studentService.Delete(id);
        if (student == null) return NotFound(new { message = "Error, delete not confirmed" });
        return Ok(StudentResponse.FromEntity(student));
    }
}

public class UpdateStudentRequest
{
    public string Student_Name { get; set; } = string.Empty;
    public string Student_Surname { get; set; } = string.Empty;
    public string Student_Group_Id { get; set; } = string.Empty;
    public string Student_Email { get; set; } = string.Empty;
    public string? Student_Password { get; set; }
}
