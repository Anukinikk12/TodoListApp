namespace TodoListApp.SharedLib.DTOs;
public class TodoTaskDto
{
    public int Id { get; set; }
    public string Description { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public int TodoListId { get; set; }
    public int? AssignedUserId { get; set; }
    public string? AssignedUsername { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsOverdue { get; set; }
    public List<CommentDto> Comments { get; set; } = [];
    public List<TagsDto> Tags { get; set; } = [];
    public List<string>? TagNames { get; set; } = [];
}
