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

    public async Task<IActionResult> Index()
    {
        var tasks = await _taskService.GetAllAsync();
        return View(tasks);
    }

    public async Task<IActionResult> Details(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task == null)
            return NotFound();

        return View(task);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(TodoTaskDto taskDto)
    {
        if (!ModelState.IsValid)
            return View(taskDto);

        var success = await _taskService.AddAsync(taskDto);
        if (success)
            return RedirectToAction(nameof(Index));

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

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var success = await _taskService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
