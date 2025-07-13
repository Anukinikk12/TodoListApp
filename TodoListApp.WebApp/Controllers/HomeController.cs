using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApp.Controllers;
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GoToTodoList()
    {
        return RedirectToAction("Index", "TodoLists");
    }
}
