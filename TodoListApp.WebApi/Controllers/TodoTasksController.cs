using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Domain.Entities;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.WebApi.Controllers;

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

        var taskDtos = tasks.Select(todoTask => new TodoTaskDto
        {
            Id = todoTask.Id,
            Description = todoTask.Description,
            IsCompleted = todoTask.IsCompleted,
            TodoListId = todoTask.TodoListId,
            StartDate = todoTask.StartDate,
            EndDate = todoTask.EndDate,
            IsOverdue = !todoTask.IsCompleted && todoTask.EndDate.HasValue && todoTask.EndDate.Value < DateTime.Now
        });

        return taskDtos;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoTask>> Get(int id)
    {
        var todoTask = await _todoTaskService.GetByIdAsync(id);
        if (todoTask == null)
            return NotFound();

        var taskDto = new TodoTaskDto
        {
            Id = todoTask.Id,
            Description = todoTask.Description,
            IsCompleted = todoTask.IsCompleted,
            TodoListId = todoTask.TodoListId,
            StartDate = todoTask.StartDate,
            EndDate = todoTask.EndDate,
            IsOverdue = !todoTask.IsCompleted && todoTask.EndDate.HasValue && todoTask.EndDate.Value < DateTime.Now
        };
        return Ok(taskDto);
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
            StartDate = task.StartDate,
            EndDate = task.EndDate,
            IsOverdue = !task.IsCompleted && task.EndDate.HasValue && task.EndDate.Value < DateTime.Now
        });

        return Ok(taskDtos);
    }


    [HttpPost]
    public async Task<ActionResult<TodoTask>> Post(TodoTaskDto taskDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var todoTask = new TodoTask
        {
            Description = taskDto.Description,
            IsCompleted = taskDto.IsCompleted,
            TodoListId = taskDto.TodoListId,
            StartDate = taskDto.StartDate,
            EndDate = taskDto.EndDate
        };

        var created = await _todoTaskService.CreateAsync(todoTask);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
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
