using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.WebApp.Controllers;

public class UsersController : Controller
{
    private readonly IUserWebApiService _userService;

    public UsersController(IUserWebApiService userService)
    {
        _userService = userService;
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(UserDto userDto)
    {
        if (!this.ModelState.IsValid)
            return View(userDto);

        _ = await this._userService.AddAsync(userDto);
        return RedirectToAction("Login");
    }

    public IActionResult Login()
    {
        return View(new LoginDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
#pragma warning disable S6967 // ModelState.IsValid should be called in controller actions
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var isValid = await this._userService.ValidateUserAsync(dto.Username!, dto.Password!);

        if (!isValid)
        {
            this.ModelState.AddModelError("", "Invalid username or password.");
            return View(dto);
        }

        var foundUser = await this._userService.GetByUsernameAsync(dto.Username!);
        this.HttpContext.Session.SetInt32("UserId", foundUser!.Id);
        this.HttpContext.Session.SetString("Username", foundUser.Username!);

        return RedirectToAction("Index", "TodoLists");
    }

    public IActionResult Logout()
    {
        this.HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
