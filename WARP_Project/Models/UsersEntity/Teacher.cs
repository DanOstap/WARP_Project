using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WARP_Project.Properties.Models;
[Table("Teacher")]
public class Teacher : BaseUserEntity
{
     public string SubjectName{ get; set; } = "NaN ";
}