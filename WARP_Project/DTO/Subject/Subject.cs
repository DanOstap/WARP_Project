using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WARP_Project.Properties.Models.Subject;
[Table("Subject")]
public class Subject
{
    [Required] [DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int id { get; set; }
    [Required] public string Subject_Name { get; set;}
    [Required] public int Teacher_id { get; set; }
}