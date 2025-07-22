namespace TodoListApp.Domain.Entities
{
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int TodoTaskId { get; set; }
        public TodoTask TodoTask { get; set; } = null!;
    }
}
