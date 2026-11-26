using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WARP_Project.DTO.Subjects.Notes;

[Table("Notes")]
public class Note
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string Note_Title { get; set; } = string.Empty;

    [Required]
    public string Note_Content { get; set; } = string.Empty;

    public DateOnly Note_Create_Date { get; set; }

    [Required]
    public int Teacher_Id { get; set; }

    public int? Subject_Id { get; set; }
}
