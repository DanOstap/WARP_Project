using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WARP_Project.ErrorMessage;
using WARP_Project.Properties.Models;

namespace WARP_Project.Controllers;

[Microsoft.AspNetCore.Components.Route("/Teachers")]
[AllowAnonymous]
[ApiController]
public class TeacherController : ControllerBase
{
    private readonly TeacherService _teacherService;

    public TeacherController(TeacherService teacherService)
    {
        this._teacherService = teacherService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Teacher>>> GetAllTeacher()
    {
        try
        {

            var  response_list =await  _teacherService.GetAll();
            return Ok(response_list);
        }
        catch (Exception e)
        {
            return BadRequest(new {error = e.Message});
        }
    }

    [HttpGet("/{id}")]
    public async Task<ActionResult<Teacher>> GetTeacherById(int id)
    {
        var user = await _teacherService.GetById(id);
        if (user == null) return NotFound(new { message = "Can't found the user" });
        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<Teacher>> PostNewTeacher([FromBody] Teacher model)
    {
        try
        {
            var user = await _teacherService.CreateNew(model);
            return Ok(user);
        }
        catch (Exception e)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    [HttpGet("{target}")]
    public async Task<ActionResult<IEnumerable<Teacher>>> GetUSerByNameOrSubName(string target)
    {
        var users = await _teacherService.GetByNameSubName(target);
        return Ok(users);
    }

    [HttpDelete("/{id}")]

    public async Task<ActionResult<Teacher>> DelteUser(int id)
    {
        var user = _teacherService.Delete(id);
        if (user == null) BadRequest(new { message = "Error, delete no confirm" });
        return Ok(user);
    }
}