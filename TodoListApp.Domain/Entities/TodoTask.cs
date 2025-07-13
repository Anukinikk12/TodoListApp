using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TodoListApp.Domain.Entities;
public class TodoTask
{
    public int Id { get; set; }
    public string Description { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public int TodoListId { get; set; }

    [JsonIgnore]
    public TodoList? TodoList { get; set; } = null!;
}
