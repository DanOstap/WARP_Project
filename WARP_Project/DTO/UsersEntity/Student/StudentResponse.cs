namespace WARP_Project.DTO.UsersEntity;

public class StudentResponse
{
    public int Student_Id { get; set; }
    public string Student_Name { get; set; } = string.Empty;
    public string Student_Surname { get; set; } = string.Empty;
    public string Student_Group_Id { get; set; } = string.Empty;
    public string Student_Email { get; set; } = string.Empty;

    public static StudentResponse FromEntity(Student student) => new()
    {
        Student_Id = student.Student_Id,
        Student_Name = student.Student_Name,
        Student_Surname = student.Student_Surname,
        Student_Group_Id = student.Student_Group_Id,
        Student_Email = student.Student_Email
    };
}
