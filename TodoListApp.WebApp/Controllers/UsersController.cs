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
        if (!ModelState.IsValid)
            return View(userDto);

        await _userService.AddAsync(userDto);
        return RedirectToAction("Login");
    }

    public IActionResult Login()
    {
        return View(new LoginDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var isValid = await _userService.ValidateUserAsync(dto.Username, dto.Password);

        if (!isValid)
        {
            ModelState.AddModelError("", "Invalid username or password.");
            return View(dto);
        }

        var foundUser = await _userService.GetByUsernameAsync(dto.Username);
        HttpContext.Session.SetInt32("UserId", foundUser!.Id);
        HttpContext.Session.SetString("Username", foundUser.Username);

        return RedirectToAction("Index", "TodoLists");
    }


    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
