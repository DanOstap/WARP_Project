using Microsoft.AspNetCore.Mvc;
using WARP_Project.ErrorMessage;
using WARP_Project.Properties.Models;

namespace WARP_Project.Controllers;

[Route("/Students")]
public class StudentController : ControllerBase
{
    private readonly StudentService _studentService;

    public StudentController(StudentService studentService)
    {
        _studentService = studentService;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetAllStudents()
    {
        try
        {

            var  response_list =await  _studentService.GetAll();
            return Ok(response_list);
        }
        catch (Exception e)
        {
            return BadRequest(new {error = e.Message});
        }
    }

    [HttpGet("{id :int}")]
    public async Task<ActionResult<Student>> GetStudentById(int id)
    {
        var user = await _studentService.GetById(id);
        if (user == null) return NotFound(new { message = "Can't found the user" });
        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<Student>> PostNewStudent([FromBody] Create_User_Student model)
    {
        try
        {
            var user = await _studentService.CreateNew(model);
            return Ok(user);
        }
        catch (Exception e)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    [HttpGet("{target : string}")]
    public async Task<ActionResult<IEnumerable<Student>>> GetUserByNameOrSubName(string target)
    {
        var users = await _studentService.GetByNameSubName(target);
        return Ok(users);
    }

    [HttpDelete("{id : int }")]

    public async Task<ActionResult<Student>> DeleteUser(int id)
    {
        var user = await _studentService.Delete(id);
        if (user == null) BadRequest(new { message = "Error, delete no confirm" });
        return Ok(user);
    }
}