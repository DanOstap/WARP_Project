using WARP_Project.DTO.Subjects.Notes;

namespace WARP_Project.DTO.Interfaces;

public interface INote
{
    Task<Note> CreateNewNote(Note model);
    Task<List<Note>> GetAllNotes();
    Task<List<Note>> GetNotesByDate(DateOnly date);
    Task<Note?> DeleteNote(int id);
}
