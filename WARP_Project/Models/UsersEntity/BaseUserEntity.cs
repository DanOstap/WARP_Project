using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WARP_Project.Properties.Models;

public class BaseUserEntity : LoginRegistEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] [Key] private int Id { get; set; }
    public int performance { get; set; } = 1;
}