using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WARP_Project.DTO.UsersEntity;

[Table("Teachers")]
public class Teacher
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Teacher_Id { get; set; }

    public string Teacher_Name { get; set; } = string.Empty;

    public string Teacher_Surname { get; set; } = string.Empty;

    public string Teacher_Subject_Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [DataType(DataType.EmailAddress)]
    public string Teacher_Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Teacher_Password { get; set; } = string.Empty;
}
