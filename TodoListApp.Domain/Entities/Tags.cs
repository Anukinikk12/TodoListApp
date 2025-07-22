namespace TodoListApp.Domain.Entities;
public class Tags
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<TaskTag> TasksLink { get; set; } = new List<TaskTag>();
    public IEnumerable<TodoTask> TodoTasks => TasksLink.Select(t => t.TodoTask);
}
