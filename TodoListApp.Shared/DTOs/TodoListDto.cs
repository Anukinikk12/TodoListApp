using TodoListApp.Domain.Entities;

namespace TodoListApp.SharedLib.DTOs;
public class TodoListDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }

    //public List<TodoTask> Tasks { get; set; }
}
