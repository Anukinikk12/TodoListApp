using Microsoft.AspNetCore.Mvc;
using TodoListApp.Domain.Entities;
using TodoListApp.Services.Interfaces;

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
    public async Task<ActionResult<TodoList>> Post(TodoList todoList)
    {
        var created = await _todoListService.CreateAsync(todoList);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, TodoList todoList)
    {
        if (id != todoList.Id)
            return BadRequest();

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
