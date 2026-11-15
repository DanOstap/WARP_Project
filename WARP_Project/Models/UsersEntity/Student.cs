using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WARP_Project.Properties.Models;
[Table("Students")]
public class Student : BaseUserEntity
{
    public double Attendance_Percent { get; set; }
    public int Attendance_Hours { get; set; } = 0;
    public string Number_Group { get; set; } = "N/A";
}