using System.Text.Json.Serialization;

namespace TodoListApp.Domain.Entities;
public class TodoTask
{
    public int Id { get; set; }
    public string Description { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public int TodoListId { get; set; }
    public int? AssignedUserId { get; set; }
    public User? AssignedUser { get; set; }
    [JsonIgnore]
    public TodoList? TodoList { get; set; } = null!;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsOverdue => !IsCompleted && EndDate.HasValue && EndDate.Value < DateTime.Now;
    public List<Comment> Comments { get; set; } = new();

} 
