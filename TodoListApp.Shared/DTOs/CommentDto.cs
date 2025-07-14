namespace TodoListApp.SharedLib.DTOs;
public class CommentDto
{
    public int Id { get; set; }
    public string Content { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int TodoTaskId { get; set; }
}
