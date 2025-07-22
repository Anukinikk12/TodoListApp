using System.Text.Json.Serialization;

namespace TodoListApp.Domain.Entities;
public class TodoTask
{
    public int Id { get; set; }
    public string? Description { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public int TodoListId { get; set; }
    public int? AssignedUserId { get; set; }
    public User? AssignedUser { get; set; }
    [JsonIgnore]
    public TodoList? TodoList { get; set; } = null!;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsOverdue => !this.IsCompleted && this.EndDate.HasValue && this.EndDate.Value < DateTime.Now;
    public List<Comment> Comments { get; set; } = [];
    public ICollection<TaskTag> TagsLink { get; set; } = [];
    [System.Diagnostics.CodeAnalysis.SuppressMessage("SonarQube", "S2365", Justification = "Intended behavior to expose Tags as property copying collection")]
    public List<Tags> Tags
    {
        get => this.TagsLink?.Select(t => t.Tag)
            .Where(tag => tag != null)
            .Cast<Tags>()
            .ToList() ?? [];
        set
        {
            this.TagsLink = value?.Select(tag => new TaskTag { Tag = tag }).ToList() ?? [];
        }
    }
}
