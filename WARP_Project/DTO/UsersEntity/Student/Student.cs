using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WARP_Project.Properties.Models;

[Table("Students")]
public class Student
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Student_Id { get; set; }

    public string Student_Name { get; set; }

    public string Student_SubName { get; set; }

    public string Student_Group_Id { get; set; }
    
    [EmailAddress]
    [DataType(DataType.EmailAddress)]
    public string Student_Email { get; set; }

    [DataType(DataType.Password)]
    public string Student_Password { get; set; }
}