using System.ComponentModel.DataAnnotations;

namespace TodoListApp.SharedLib.DTOs;
public class UserDto
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string? Username { get; set; }

    [Required]
    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    [MinLength(6)]
    public string? Password { get; set; }
}
