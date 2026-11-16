using System.ComponentModel.DataAnnotations;

namespace WARP_Project.Properties.Models;

public class LoginRegistEntity
{
    
    [Required] [DataType(DataType.EmailAddress)]public string Email { get; set; }
    
    [Required] [DataType(DataType.Password)] public string Password { get; set; }
}