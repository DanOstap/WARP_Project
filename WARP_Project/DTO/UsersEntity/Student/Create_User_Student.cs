using System.ComponentModel.DataAnnotations;

namespace WARP_Project.DTO.UsersEntity;

public class Create_User_Student
{
    [Required]
    [EmailAddress]
    public string Student_Email { get; set; } = string.Empty;

    [Required]
    public string Student_Password { get; set; } = string.Empty;
}
