using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WARP_Project.Properties.Models;

public abstract class BaseUserEntity : LoginRegistEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] [Key] private int Id { get; set; }
    [DataType(DataType.EmailAddress)]public string Email { get; set; }
    public string Name { get; set; }
    public string Subname { get; set; }
    [DataType(DataType.Password)] public string Password { get; set; }
    public int Performance { get; set; } = 1;
}
