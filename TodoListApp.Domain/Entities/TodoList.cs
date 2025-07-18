namespace TodoListApp.Domain.Entities;
public class TodoList
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();
}
