namespace WARP_Project.DTO.UsersEntity;

public class TeacherResponse
{
    public int Teacher_Id { get; set; }
    public string Teacher_Name { get; set; } = string.Empty;
    public string Teacher_Surname { get; set; } = string.Empty;
    public string Teacher_Subject_Name { get; set; } = string.Empty;
    public string Teacher_Email { get; set; } = string.Empty;

    public static TeacherResponse FromEntity(Teacher teacher) => new()
    {
        Teacher_Id = teacher.Teacher_Id,
        Teacher_Name = teacher.Teacher_Name,
        Teacher_Surname = teacher.Teacher_Subname,
        Teacher_Subject_Name = teacher.Teacher_Subject_Name,
        Teacher_Email = teacher.Teacher_Email
    };
}
