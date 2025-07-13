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
            TodoListId = todoTask.TodoListId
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
            TodoListId = todoTask.TodoListId
        };

        return Ok(taskDto);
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
            TodoListId = taskDto.TodoListId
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
            TodoListId = taskDto.TodoListId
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
