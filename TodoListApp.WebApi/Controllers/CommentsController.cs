using Microsoft.AspNetCore.Mvc;
using TodoListApp.Domain.Entities;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet("task/{taskId}")]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetByTaskId(int taskId)
        {
            var comments = await _commentService.GetByTaskIdAsync(taskId);

            var dtoList = comments.Select(c => new CommentDto
            {
                Id = c.Id,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                TodoTaskId = c.TodoTaskId
            });

            return Ok(dtoList);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CommentDto>> GetById(int id)
        {
            var comment = await _commentService.GetByIdAsync(id);
            if (comment == null)
                return NotFound();

            var dto = new CommentDto
            {
                Id = comment.Id,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                TodoTaskId = comment.TodoTaskId
            };

            return Ok(dto);
        }


        [HttpPost]
        public async Task<ActionResult<CommentDto>> Add([FromBody] CommentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var comment = new Comment
            {
                Content = dto.Content,
                TodoTaskId = dto.TodoTaskId,
                CreatedAt = DateTime.UtcNow
            };

            var added = await _commentService.AddAsync(comment);

            var resultDto = new CommentDto
            {
                Id = added.Id,
                Content = added.Content,
                CreatedAt = added.CreatedAt,
                TodoTaskId = added.TodoTaskId
            };

            return CreatedAtAction(nameof(GetByTaskId), new { taskId = added.TodoTaskId }, resultDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CommentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _commentService.UpdateAsync(new Comment
            {
                Id = id,
                Content = dto.Content,
                TodoTaskId = dto.TodoTaskId,
                CreatedAt = dto.CreatedAt
            });

            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _commentService.DeleteAsync(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
