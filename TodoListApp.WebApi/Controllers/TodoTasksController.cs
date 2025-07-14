using Microsoft.AspNetCore.Mvc;
using TodoListApp.Domain.Entities;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoTasksController : ControllerBase
    {
        private readonly ITodoTaskService _todoTaskService;

        public TodoTasksController(ITodoTaskService todoTaskService)
        {
            _todoTaskService = todoTaskService;
        }

        [HttpGet]
        public async Task<IEnumerable<TodoTaskDto>> Get()
        {
            var tasks = await _todoTaskService.GetAllAsync();

            var taskDtos = tasks.Select(task => new TodoTaskDto
            {
                Id = task.Id,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                TodoListId = task.TodoListId,
                AssignedUserId = task.AssignedUserId,
                StartDate = task.StartDate,
                EndDate = task.EndDate,
                IsOverdue = !task.IsCompleted && task.EndDate.HasValue && task.EndDate.Value < DateTime.Now
            });

            return taskDtos;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoTaskDto>> Get(int id)
        {
            var task = await _todoTaskService.GetByIdAsync(id);
            if (task == null)
                return NotFound();

            var taskDto = new TodoTaskDto
            {
                Id = task.Id,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                TodoListId = task.TodoListId,
                AssignedUserId = task.AssignedUserId,
                StartDate = task.StartDate,
                EndDate = task.EndDate,
                IsOverdue = !task.IsCompleted && task.EndDate.HasValue && task.EndDate.Value < DateTime.Now,
                Comments = task.Comments.Select(c => new CommentDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    CreatedAt = c.CreatedAt,
                    TodoTaskId = c.TodoTaskId
                }).ToList()
            };
            return Ok(taskDto);
        }

        [HttpGet("assigned/{userId}")]
        public async Task<IEnumerable<TodoTaskDto>> GetTasksByUserId(string userId)
        {
            var tasks = await _todoTaskService.GetTasksByUserIdAsync(userId);

            return tasks.Select(task => new TodoTaskDto
            {
                Id = task.Id,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                TodoListId = task.TodoListId,
                AssignedUserId = task.AssignedUserId,
                StartDate = task.StartDate,
                EndDate = task.EndDate,
                IsOverdue = !task.IsCompleted && task.EndDate.HasValue && task.EndDate.Value < DateTime.Now
            });
        }

        [HttpGet("bylist/{todoListId}")]
        public async Task<ActionResult<IEnumerable<TodoTaskDto>>> GetByTodoListId(int todoListId)
        {
            var tasks = await _todoTaskService.GetAllByListIdAsync(todoListId);

            var taskDtos = tasks.Select(task => new TodoTaskDto
            {
                Id = task.Id,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                TodoListId = task.TodoListId,
                AssignedUserId = task.AssignedUserId,
                StartDate = task.StartDate,
                EndDate = task.EndDate,
                IsOverdue = !task.IsCompleted && task.EndDate.HasValue && task.EndDate.Value < DateTime.Now
            });

            return Ok(taskDtos);
        }


        [HttpPost]
        public async Task<ActionResult<TodoTaskDto>> Post(TodoTaskDto taskDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var todoTask = new TodoTask
            {
                Description = taskDto.Description,
                IsCompleted = taskDto.IsCompleted,
                TodoListId = taskDto.TodoListId,
                AssignedUserId = taskDto.AssignedUserId,
                StartDate = taskDto.StartDate,
                EndDate = taskDto.EndDate
            };

            var created = await _todoTaskService.CreateAsync(todoTask);

            var createdDto = new TodoTaskDto
            {
                Id = created.Id,
                Description = created.Description,
                IsCompleted = created.IsCompleted,
                TodoListId = created.TodoListId,
                AssignedUserId = created.AssignedUserId,
                StartDate = created.StartDate,
                EndDate = created.EndDate,
                IsOverdue = !created.IsCompleted && created.EndDate.HasValue && created.EndDate.Value < DateTime.Now
            };

            return CreatedAtAction(nameof(Get), new { id = created.Id }, createdDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, TodoTaskDto taskDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var todoTask = new TodoTask
            {
                Id = id,
                Description = taskDto.Description,
                IsCompleted = taskDto.IsCompleted,
                TodoListId = taskDto.TodoListId,
                AssignedUserId = taskDto.AssignedUserId,
                StartDate = taskDto.StartDate,
                EndDate = taskDto.EndDate
            };

            var updated = await _todoTaskService.UpdateAsync(todoTask);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _todoTaskService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
