using Microsoft.EntityFrameworkCore;
using WARP_Project.DTO.Interfaces;
using WARP_Project.DTO.Subjects.Notes;
using WARP_Project.ErrorMessage;
using WARP_Project.Services.Context;

namespace WARP_Project.Services.Notes;

public class NoteService : INote
{
    private readonly DataBaseContext _context;
    private readonly DataBaseMessage _err = new();

    public NoteService(DataBaseContext context)
    {
        _context = context;
    }

    public async Task<Note> CreateNewNote(Note model)
    {
        ArgumentNullException.ThrowIfNull(model);

        var note = new Note
        {
            Note_Title = model.Note_Title,
            Note_Content = model.Note_Content,
            Note_Create_Date = model.Note_Create_Date == default
                ? DateOnly.FromDateTime(DateTime.UtcNow)
                : model.Note_Create_Date,
            Teacher_Id = model.Teacher_Id,
            Subject_Id = model.Subject_Id
        };

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
        return note;
    }

    public async Task<List<Note>> GetAllNotes()
    {
        return await _context.Notes.ToListAsync();
    }

    public async Task<List<Note>> GetNotesByDate(DateOnly date)
    {
        return await _context.Notes
            .Where(note => note.Note_Create_Date == date)
            .ToListAsync();
    }

    public async Task<Note?> DeleteNote(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null)
        {
            _err.MessageNull();
            return null;
        }

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();
        return note;
    }
}
