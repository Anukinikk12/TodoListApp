using System.ComponentModel.DataAnnotations;
namespace TodoListApp.SharedLib.DTOs;
public class LoginDto
{
    [Required]
    public string? Username { get; set; }

    [Required]
    public string? Password { get; set; }
}
