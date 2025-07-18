using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TodoListApp.Domain.Entities;
public class User
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string Username { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    [JsonIgnore]
    public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();
}
