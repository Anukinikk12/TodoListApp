using Microsoft.AspNetCore.Mvc;
using TodoListApp.Domain.Entities;
using TodoListApp.Services;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoListsController : ControllerBase
{
    private readonly ITodoListService _todoListService;

    public TodoListsController(ITodoListService todoListService)
    {
        _todoListService = todoListService;
    }

    [HttpGet]
    public async Task<IEnumerable<TodoList>> Get()
    {
        return await _todoListService.GetAllAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoList>> Get(int id)
    {
        var todoList = await _todoListService.GetByIdAsync(id);
        if (todoList == null)
            return NotFound();
        return todoList;
    }

    [HttpPost]
    public async Task<ActionResult<TodoListDto>> Post([FromBody] TodoListDto todoListDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var todoList = new TodoList
        {
            Title = todoListDto.Title,
            Description = todoListDto.Description,
            IsCompleted = todoListDto.IsCompleted
        };

        var created = await _todoListService.CreateAsync(todoList);

        var createdDto = new TodoListDto
        {
            Id = created.Id,
            Title = created.Title,
            Description = created.Description,
            IsCompleted = created.IsCompleted
        };

        return CreatedAtAction(nameof(Get), new { id = created.Id }, createdDto);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, TodoListDto todoListDto)
    {
        if (id != todoListDto.Id)
            return BadRequest();

        var todoList = new TodoList
        {
            Id = todoListDto.Id,
            Title = todoListDto.Title,
            Description = todoListDto.Description,
            IsCompleted = todoListDto.IsCompleted
        };

        var updated = await _todoListService.UpdateAsync(todoList);
        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _todoListService.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
