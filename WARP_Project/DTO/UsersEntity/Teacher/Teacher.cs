using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WARP_Project.Properties.Models;

[Table("Teacher")]
public class Teacher
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Teacher_Id { get; set; }
    
    public string Teacher_Name { get; set; }
    
    public string Teacher_SubName { get; set; }
    
    public string Teacher_Subject_Name { get; set; }

    [EmailAddress]
    [DataType(DataType.EmailAddress)]
    public string Teacher_Email { get; set; }

    [DataType(DataType.Password)]
    public string Teacher_Password { get; set; }
    
}