using Microsoft.AspNetCore.Mvc;
using TodoListApp.Domain.Entities;
using TodoListApp.Services.Interfaces;
using TodoListApp.SharedLib.DTOs;

namespace TodoListApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagsController(ITagService tagService)
        {
            _tagService = tagService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TagsDto>>> GetAll()
        {
            var tags = await _tagService.GetAllAsync();
            var dtoList = tags.Select(tag => new TagsDto
            {
                Id = tag.Id,
                Name = tag.Name!
            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TagsDto>> GetById(int id)
        {
            var tag = await _tagService.GetByIdAsync(id);
            if (tag == null) return NotFound();

            var dto = new TagsDto
            {
                Id = tag.Id,
                Name = tag.Name!
            };

            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<TagsDto>> Create(TagsDto tagDto)
        {
            var tag = new Tags
            {
                Name = tagDto.Name
            };

            await _tagService.AddAsync(tag);

            tagDto.Id = tag.Id;

            return CreatedAtAction(nameof(GetById), new { id = tagDto.Id }, tagDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TagsDto tagDto)
        {
            if (id != tagDto.Id)
                return BadRequest("Tag ID mismatch");

            var existingTag = await _tagService.GetByIdAsync(id);
            if (existingTag == null)
                return NotFound();

            existingTag.Name = tagDto.Name;

            await _tagService.UpdateAsync(existingTag);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingTag = await _tagService.GetByIdAsync(id);
            if (existingTag == null)
                return NotFound();

            await _tagService.DeleteAsync(id);
            return NoContent();
        }
    }
}
