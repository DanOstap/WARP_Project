using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WARP_Project.DTO.Interfaces;
using WARP_Project.DTO.UsersEntity;

namespace WARP_Project.Controllers;

[Route("/Teachers")]
[AllowAnonymous]
[ApiController]
public class TeacherController : ControllerBase
{
    private readonly ITeacher _teacherService;

    public TeacherController(ITeacher teacherService)
    {
        _teacherService = teacherService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeacherResponse>>> GetAllTeachers()
    {
        try
        {
            var teachers = await _teacherService.GetAll();
            return Ok(teachers.Select(TeacherResponse.FromEntity));
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TeacherResponse>> GetTeacherById(int id)
    {
        var teacher = await _teacherService.GetById(id);
        if (teacher == null) return NotFound(new { message = "Can't find the user" });
        return Ok(TeacherResponse.FromEntity(teacher));
    }

    [HttpPost]
    public async Task<ActionResult<TeacherResponse>> PostNewTeacher([FromBody] Create_User_Teacher model)
    {
        try
        {
            var teacher = await _teacherService.CreateNew(model);
            return Ok(TeacherResponse.FromEntity(teacher));
        }
        catch (Exception e)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    [HttpGet("search/{target}")]
    public async Task<ActionResult<IEnumerable<TeacherResponse>>> GetTeachersByNameOrSurname(string target)
    {
        var teachers = await _teacherService.GetByNameOrSurname(target);
        return Ok(teachers.Select(TeacherResponse.FromEntity));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<TeacherResponse>> DeleteTeacher(int id)
    {
        var teacher = await _teacherService.Delete(id);
        if (teacher == null) return NotFound(new { message = "Error, delete not confirmed" });
        return Ok(TeacherResponse.FromEntity(teacher));
    }
}
