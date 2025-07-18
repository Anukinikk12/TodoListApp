using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.WebApp.Controllers;

public class TodoListsController : Controller
{
    private readonly ITodoListWebApiService _service;

    public TodoListsController(ITodoListWebApiService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        //if (HttpContext.Session.GetInt32("UserId") == null)
        //{
        //    return RedirectToAction("Login", "Users");
        //}

        var items = await _service.GetAllAsync();
        return View(items);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TodoListDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _service.AddAsync(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.GetByIdAsync(id);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TodoListDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _service.UpdateAsync(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _service.GetByIdAsync(id);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
