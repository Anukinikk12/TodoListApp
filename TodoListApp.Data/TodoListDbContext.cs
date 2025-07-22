using Microsoft.EntityFrameworkCore;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Data;
public class TodoListDbContext : DbContext
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options) : base(options) { }

    public DbSet<TodoList> TodoLists { get; set; } = null!;
    public DbSet<TodoTask> TodoTasks { get; set; }
    public DbSet<Comment> Comments { get; set; } = null!;
    public DbSet<User> Users { get; set; }
    public DbSet<Tags> Tags { get; set; }
    public DbSet<TaskTag> TaskTags { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.Entity<TodoTask>()
            .HasOne(t => t.TodoList)
            .WithMany(l => l.Tasks)
            .HasForeignKey(t => t.TodoListId)
            .OnDelete(DeleteBehavior.Cascade);

        _ = modelBuilder.Entity<Comment>()
            .HasOne(c => c.TodoTask)
            .WithMany(t => t.Comments)
            .HasForeignKey(c => c.TodoTaskId)
            .OnDelete(DeleteBehavior.Cascade);

        _ = modelBuilder.Entity<TodoTask>()
            .HasOne(t => t.AssignedUser)
            .WithMany(u => u.Tasks)
            .HasForeignKey(t => t.AssignedUserId)
            .OnDelete(DeleteBehavior.SetNull);

        _ = modelBuilder.Entity<TaskTag>(entity =>
        {
            _ = entity.HasKey(tt => new { tt.TodoTaskId, tt.TagId });

            _ = entity.HasOne(tt => tt.TodoTask)
                  .WithMany(t => t.TagsLink)
                  .HasForeignKey(tt => tt.TodoTaskId);

            _ = entity.HasOne(tt => tt.Tag)
                  .WithMany()
                  .HasForeignKey(tt => tt.TagId);
        });

        base.OnModelCreating(modelBuilder);
    }
}
