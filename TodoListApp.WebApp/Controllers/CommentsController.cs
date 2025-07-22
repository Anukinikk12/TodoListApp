#pragma warning disable S6967 // ModelState.IsValid should be called in controller actions
#pragma warning disable S4144 // Methods should not have identical implementations
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.WebApp.Controllers
{
    public class CommentsController : Controller
    {
        private readonly ICommentWebApiService _commentService;

        public CommentsController(ICommentWebApiService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet]
        public IActionResult Create(int taskId)
        {
            var comment = new CommentDto { TodoTaskId = taskId };
            return View(comment);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CommentDto comment)
        {
            if (!ModelState.IsValid)
                return View(comment);

            _ = await _commentService.AddAsync(comment);
            return RedirectToAction("Details", "TodoTasks", new { id = comment.TodoTaskId });
        }


        public async Task<IActionResult> Edit(int id)
        {
            var comment = await _commentService.GetByIdAsync(id);
            if (comment == null) return NotFound();
            return View(comment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CommentDto comment)
        {
            if (!ModelState.IsValid) return View(comment);
            _ = await this._commentService.UpdateAsync(comment.Id, comment);
            return RedirectToAction("Details", "TodoTasks", new { id = comment.TodoTaskId });
        }

        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _commentService.GetByIdAsync(id);
            if (comment == null) return NotFound();
            return View(comment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(CommentDto comment)
        {
            _ = await this._commentService.DeleteAsync(comment.Id);
            return RedirectToAction("Details", "TodoTasks", new { id = comment.TodoTaskId });
        }
    }
}
