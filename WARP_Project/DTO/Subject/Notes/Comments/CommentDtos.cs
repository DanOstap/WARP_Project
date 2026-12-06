using System.ComponentModel.DataAnnotations;
using WARP_Project.DTO.UsersEntity;
using CommentEntity = WARP_Project.DTO.Subjects.Notes.Comments.Comments;

namespace WARP_Project.DTO.Subjects.Notes.Comments;

public class CreateCommentRequest
{
    [Required]
    public string Comments_Context { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Teacher_Id { get; set; }

    [Range(1, int.MaxValue)]
    public int Student_Id { get; set; }
}

public class CommentResponse
{
    public int Comments_Id { get; set; }
    public string Comments_Context { get; set; } = string.Empty;
    public DateTime Comment_Date_Create { get; set; }
    public int Teacher_Id { get; set; }
    public TeacherResponse? Teacher { get; set; }
    public int Student_Id { get; set; }
    public StudentResponse? Student { get; set; }

    public static CommentResponse FromEntity(CommentEntity comment) => new()
    {
        Comments_Id = comment.Comments_Id,
        Comments_Context = comment.Comments_Context,
        Comment_Date_Create = comment.Comment_Date_Create,
        Teacher_Id = comment.Teacher_Id,
        Teacher = comment.Teacher != null ? TeacherResponse.FromEntity(comment.Teacher) : null,
        Student_Id = comment.Student_Id,
        Student = comment.Student != null ? StudentResponse.FromEntity(comment.Student) : null
    };
}
