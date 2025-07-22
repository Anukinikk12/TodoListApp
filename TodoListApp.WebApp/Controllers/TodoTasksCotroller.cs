using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.WebApp.Controllers;

public class TodoTasksController : Controller
{
    private readonly ITodoTaskWebApiService _taskService;
    private readonly ITagWebApiService _tagService;

    public TodoTasksController(ITodoTaskWebApiService taskService, ITagWebApiService tagService)
    {
        _taskService = taskService;
        this._tagService = tagService;
    }

    public async Task<IActionResult> Index(int? todoListId, int? assignedUserId)
    {
        if (assignedUserId.HasValue)
        {
            var assignedTasks = await _taskService.GetTasksByUserIdAsync(assignedUserId.Value);
            ViewBag.FilteredByUser = assignedUserId.Value;
            return View(assignedTasks);
        }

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

        var allTags = await _tagService.GetAllAsync();

        ViewBag.AvailableTags = allTags
            .Where(tag => task.Tags.All(t => t.Id != tag.Id))
            .ToList();

        return View(task);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TodoTaskDto taskDto)
    {
        if (!ModelState.IsValid)
        {
            var allTags = await _tagService.GetAllAsync();
            ViewBag.AvailableTags = allTags
                .Where(tag => taskDto.Tags.All(t => t.Id != tag.Id))
                .ToList();

            return View(taskDto);
        }

        var success = await _taskService.UpdateAsync(id, taskDto);
        if (success)
            return RedirectToAction(nameof(Index));

        var tags = await _tagService.GetAllAsync();
        ViewBag.AvailableTags = tags
            .Where(tag => taskDto.Tags.All(t => t.Id != tag.Id))
            .ToList();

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
        _ = await _taskService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> MyTasks(string? status, string? search, string? sortOrder)
    {
        var userId = 2;

        var tasks = await _taskService.GetTasksByUserIdAsync(userId);

        if (!string.IsNullOrEmpty(status))
        {
            if (status == "completed")
                tasks = tasks.Where(t => t.IsCompleted).ToList();
            else if (status == "notcompleted")
                tasks = tasks.Where(t => !t.IsCompleted).ToList();
        }

        if (!string.IsNullOrEmpty(search))
        {
            tasks = tasks.Where(t => t.Description.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        tasks = sortOrder switch
        {
            "description_desc" => tasks.OrderByDescending(t => t.Description).ToList(),
            "startDate" => tasks.OrderBy(t => t.StartDate).ToList(),
            "startDate_desc" => tasks.OrderByDescending(t => t.StartDate).ToList(),
            "endDate" => tasks.OrderBy(t => t.EndDate).ToList(),
            "endDate_desc" => tasks.OrderByDescending(t => t.EndDate).ToList(),
            "status" => tasks.OrderBy(t => t.IsCompleted).ToList(),
            "status_desc" => tasks.OrderByDescending(t => t.IsCompleted).ToList(),
            _ => tasks.OrderBy(t => t.Description).ToList(),
        };

        return View(tasks);
    }

    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task == null)
            return NotFound();

        task.IsCompleted = !task.IsCompleted;
        _ = await _taskService.UpdateAsync(id, task);

        return RedirectToAction(nameof(MyTasks)); // or wherever you show the list
    }

    [HttpPost]
    public async Task<IActionResult> AddTag(int taskId, int tagId)
    {
        if (taskId == 0 || tagId == 0)
            return BadRequest();

        await _taskService.AddTagToTaskAsync(taskId, tagId);
        return RedirectToAction(nameof(Edit), new { id = taskId });
    }

    [HttpPost]
    public async Task<IActionResult> RemoveTag(int taskId, int tagId)
    {
        await _taskService.RemoveTagFromTaskAsync(taskId, tagId);
        return RedirectToAction(nameof(Edit), new { id = taskId });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateTags(int taskId, List<int> tagIds)
    {
        await _taskService.UpdateTagsAsync(taskId, tagIds);
        return RedirectToAction(nameof(Edit), new { id = taskId });
    }

}
