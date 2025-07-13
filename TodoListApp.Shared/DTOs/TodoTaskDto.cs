namespace TodoListApp.SharedLib.DTOs;
public class TodoTaskDto
{
    public int Id { get; set; }
    public string Description { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public int TodoListId { get; set; }
}
