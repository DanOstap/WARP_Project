using Microsoft.EntityFrameworkCore;
using WARP_Project.DTO.Interfaces;
using WARP_Project.ErrorMessage;
using WARP_Project.Services.Context;
using CommentEntity = WARP_Project.DTO.Subjects.Notes.Comments.Comments;

namespace WARP_Project.Services.Notes;

public class CommentsService : IComments
{
    private readonly DataBaseContext _context;
    private readonly DataBaseMessage _err = new();

    public CommentsService(DataBaseContext context)
    {
        _context = context;
    }

    public async Task<List<CommentEntity>> GetAllComments()
    {
        return await _context.Comments
            .Include(c => c.Teacher)
            .Include(c => c.Student)
            .OrderByDescending(c => c.Comment_Date_Create)
            .ToListAsync();
    }

    public async Task<CommentEntity?> GetCommentById(int id)
    {
        var comment = await _context.Comments
            .Include(c => c.Teacher)
            .Include(c => c.Student)
            .FirstOrDefaultAsync(c => c.Comments_Id == id);

        if (comment == null)
        {
            _err.MessageNull();
        }

        return comment;
    }

    public async Task<List<CommentEntity>> GetCommentsByTeacherId(int teacherId)
    {
        return await _context.Comments
            .Include(c => c.Teacher)
            .Include(c => c.Student)
            .Where(c => c.Teacher_Id == teacherId)
            .OrderByDescending(c => c.Comment_Date_Create)
            .ToListAsync();
    }

    public async Task<List<CommentEntity>> GetCommentsByStudentId(int studentId)
    {
        return await _context.Comments
            .Include(c => c.Teacher)
            .Include(c => c.Student)
            .Where(c => c.Student_Id == studentId)
            .OrderByDescending(c => c.Comment_Date_Create)
            .ToListAsync();
    }

    public async Task<CommentEntity> CreateComment(CommentEntity model)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (string.IsNullOrWhiteSpace(model.Comments_Context))
        {
            throw new ArgumentException("Comment text cannot be empty.", nameof(model));
        }

        var comment = new CommentEntity
        {
            Comments_Context = model.Comments_Context.Trim(),
            Comment_Date_Create = model.Comment_Date_Create == default
                ? DateTime.UtcNow
                : model.Comment_Date_Create,
            Teacher_Id = model.Teacher_Id,
            Student_Id = model.Student_Id
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return comment;
    }
}
