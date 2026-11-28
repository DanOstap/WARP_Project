using Microsoft.AspNetCore.Mvc;
using WARP_Project.DTO.Interfaces;
using WARP_Project.DTO.Subjects.Notes;

namespace WARP_Project.Controllers;

[Route("/Notes")]
[ApiController]
public class NoteController : ControllerBase
{
    private readonly INote _noteService;

    public NoteController(INote noteService)
    {
        _noteService = noteService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Note>>> GetAllNotes()
    {
        try
        {
            var notes = await _noteService.GetAllNotes();
            return Ok(notes);
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpGet("by-date/{date}")]
    public async Task<ActionResult<IEnumerable<Note>>> GetNotesByDate(DateOnly date)
    {
        try
        {
            var notes = await _noteService.GetNotesByDate(date);
            return Ok(notes);
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<Note>> CreateNewNote([FromBody] Note model)
    {
        try
        {
            var note = await _noteService.CreateNewNote(model);
            return Ok(note);
        }
        catch (Exception e)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Note>> DeleteNote(int id)
    {
        var note = await _noteService.DeleteNote(id);
        if (note == null) return NotFound(new { message = "Note not found" });
        return Ok(note);
    }
}
