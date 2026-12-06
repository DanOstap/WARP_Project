using Microsoft.AspNetCore.Mvc;
using WARP_Project.DTO.Interfaces;
using WARP_Project.DTO.Subjects.Notes.Comments;
using CommentEntity = WARP_Project.DTO.Subjects.Notes.Comments.Comments;

namespace WARP_Project.Controllers;

[Route("/Comments")]
[ApiController]
public class CommentsController : ControllerBase
{
    private readonly IComments _commentsService;

    public CommentsController(IComments commentsService)
    {
        _commentsService = commentsService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CommentResponse>>> GetAllComments()
    {
        try
        {
            var comments = await _commentsService.GetAllComments();
            return Ok(comments.Select(CommentResponse.FromEntity));
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CommentResponse>> GetCommentById(int id)
    {
        var comment = await _commentsService.GetCommentById(id);
        if (comment == null) return NotFound(new { message = "Comment not found" });
        return Ok(CommentResponse.FromEntity(comment));
    }

    [HttpGet("by-teacher/{teacherId:int}")]
    public async Task<ActionResult<IEnumerable<CommentResponse>>> GetCommentsByTeacher(int teacherId)
    {
        try
        {
            var comments = await _commentsService.GetCommentsByTeacherId(teacherId);
            return Ok(comments.Select(CommentResponse.FromEntity));
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpGet("by-student/{studentId:int}")]
    public async Task<ActionResult<IEnumerable<CommentResponse>>> GetCommentsByStudent(int studentId)
    {
        try
        {
            var comments = await _commentsService.GetCommentsByStudentId(studentId);
            return Ok(comments.Select(CommentResponse.FromEntity));
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<CommentResponse>> CreateComment([FromBody] CreateCommentRequest request)
    {
        try
        {
            var model = new CommentEntity
            {
                Comments_Context = request.Comments_Context,
                Teacher_Id = request.Teacher_Id,
                Student_Id = request.Student_Id
            };

            var created = await _commentsService.CreateComment(model);
            return Ok(CommentResponse.FromEntity(created));
        }
        catch (Exception e)
        {
            return BadRequest(new { message = e.Message });
        }
    }
}
