using System.ComponentModel.DataAnnotations;

namespace WARP_Project.DTO.UsersEntity;

public class Create_User_Teacher
{
    [Required]
    [EmailAddress]
    public string Teacher_Email { get; set; } = string.Empty;

    [Required] public string Teacher_Name { get; set; } = string.Empty;

    [Required] public string Teacher_SubName { get; set; } = string.Empty;
}
