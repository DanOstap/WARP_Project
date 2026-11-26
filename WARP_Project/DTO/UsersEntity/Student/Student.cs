using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WARP_Project.DTO.UsersEntity;

[Table("Students")]
public class Student
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Student_Id { get; set; }

    public string Student_Name { get; set; } = string.Empty;

    public string Student_Surname { get; set; } = string.Empty;

    public string Student_Group_Id { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [DataType(DataType.EmailAddress)]
    public string Student_Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Student_Password { get; set; } = string.Empty;
}
