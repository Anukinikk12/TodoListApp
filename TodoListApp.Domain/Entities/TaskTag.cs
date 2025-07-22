namespace TodoListApp.Domain.Entities;
public class TaskTag
{
    public int TodoTaskId { get; set; }
    public TodoTask? TodoTask { get; set; }

    public int TagId { get; set; }
    public Tags? Tag { get; set; }
}

