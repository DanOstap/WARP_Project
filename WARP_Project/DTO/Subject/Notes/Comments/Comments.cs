using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WARP_Project.DTO.UsersEntity;

namespace WARP_Project.DTO.Subjects.Notes.Comments;

[Table("Comments")]
public class Comments
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Comments_Id { get; set; }

    public string Comments_Context { get; set; } = string.Empty;
    
    public DateTime Comment_Date_Create { get; set; } = DateTime.UtcNow;

    public int Teacher_Id { get; set; }
    public Teacher? Teacher { get; set; }

    public int Student_Id { get; set; }
    public Student? Student { get; set; }


}