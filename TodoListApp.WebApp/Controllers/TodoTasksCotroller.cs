using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.WebApp.Controllers;

public class TodoTasksController : Controller
{
    private readonly ITodoTaskWebApiService _taskService;

    public TodoTasksController(ITodoTaskWebApiService taskService)
    {
        _taskService = taskService;
    }

    public async Task<IActionResult> Index(int? todoListId)
    {
        if (todoListId.HasValue)
        {
            var tasks = await _taskService.GetByTodoListIdAsync(todoListId.Value);
            ViewBag.TodoListId = todoListId.Value;
            return View(tasks);
        }

        var allTasks = await _taskService.GetAllAsync();
        return View(allTasks);
    }

    public async Task<IActionResult> Details(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task == null)
            return NotFound();

        return View(task);
    }

    public IActionResult Create(int todoListId)
    {
        var model = new TodoTaskDto { TodoListId = todoListId };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TodoTaskDto taskDto)
    {
        if (!ModelState.IsValid)
            return View(taskDto);

        var success = await _taskService.AddAsync(taskDto);
        if (success)
            return RedirectToAction(nameof(Index), new { todoListId = taskDto.TodoListId });

        ModelState.AddModelError("", "Failed to create task.");
        return View(taskDto);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task == null)
            return NotFound();

        return View(task);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TodoTaskDto taskDto)
    {
        if (!ModelState.IsValid)
            return View(taskDto);

        var success = await _taskService.UpdateAsync(id, taskDto);
        if (success)
            return RedirectToAction(nameof(Index));

        ModelState.AddModelError("", "Failed to update task.");
        return View(taskDto);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task == null)
            return NotFound();

        return View(task);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var success = await _taskService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
