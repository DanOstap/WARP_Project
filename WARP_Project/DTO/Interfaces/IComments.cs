using CommentEntity = WARP_Project.DTO.Subjects.Notes.Comments.Comments;

namespace WARP_Project.DTO.Interfaces;

public interface IComments
{
    Task<List<CommentEntity>> GetAllComments();
    Task<CommentEntity?> GetCommentById(int id);
    Task<List<CommentEntity>> GetCommentsByTeacherId(int teacherId);
    Task<List<CommentEntity>> GetCommentsByStudentId(int studentId);
    Task<CommentEntity> CreateComment(CommentEntity model);
}
