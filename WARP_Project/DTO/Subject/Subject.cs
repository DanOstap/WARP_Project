using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WARP_Project.DTO.Subjects;

[Table("Subjects")]
public class Subject
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string Subject_Name { get; set; } = string.Empty;

    [Required]
    public int Teacher_Id { get; set; }
}
