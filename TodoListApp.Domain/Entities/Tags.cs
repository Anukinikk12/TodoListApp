namespace TodoListApp.Domain.Entities;
public class Tags
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public ICollection<TaskTag> TasksLink { get; set; } = [];
    public IEnumerable<TodoTask> TodoTasks => this.TasksLink
    .Where(t => t.TodoTask != null)
    .Select(t => t.TodoTask!)!;
}
