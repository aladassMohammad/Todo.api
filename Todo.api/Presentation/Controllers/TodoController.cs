using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Todo.Application.DTOs.TodoDtos;
using Todo.Application.Services;
using Todo.Domain.Models;

namespace Todo.api.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TodoController : ControllerBase
    {
        private readonly ToDoService _toDoService;

        public TodoController(ToDoService toDoService)
        {
            _toDoService = toDoService;
        }

        private string GetUserId() => User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _toDoService.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _toDoService.GetByIdAsync(id);
            if (item == null)
                return NotFound();
            //all magic string should be moved to constants file
            if (item.UserId != GetUserId() && !User.IsInRole("Admin"))
                return Forbid("You are not authorized to access this ToDo item.");

            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateToDoDto dto)
        {
            dto.UserId = GetUserId();
            var created = await _toDoService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        //attachments endpoints should be moved to a separate controller 
        [HttpPost("attachments/upload")]
        public async Task<IActionResult> UploadAttachment([FromForm] FileUploadDto dto)
        {
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest("No file uploaded.");
            var attachmentId = await _toDoService.UploadAttachment(dto.File);
            return Ok(new { AttachmentId = attachmentId });

        }

        [HttpGet("attachments/download/{id:int}")]
        public async Task<IActionResult> DownloadAttachment(int id)
        {
            var attachment = await _toDoService.GetAttachmentByIdAsync(id);
            if (attachment == null)
                return NotFound();
            if (!System.IO.File.Exists(attachment.FilePath))
                return NotFound();
            var fileBytes = await System.IO.File.ReadAllBytesAsync(attachment.FilePath);
            return File(fileBytes, attachment.ContentType, Uri.EscapeDataString(attachment.FileName));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] ToDoStatus newStatus)
        {
           var item = await _toDoService.GetByIdAsync(id);
            if (item == null)
                return NotFound("No ToDo item found with the given ID.");
            if (item.UserId != GetUserId() && !User.IsInRole("Admin"))
                return Forbid("You are not authorized to access this ToDo item.");
            var updated = await _toDoService.UpdateStatusAsync(id, newStatus);
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _toDoService.GetByIdAsync(id);
            if (item==null)
                return NotFound("the ToDo item you want to delete is not found");
            if (item.UserId != GetUserId() && !User.IsInRole("Admin"))
                return Forbid("You are not authorized to access this ToDo item.");
            var deleted = await _toDoService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery]SearchToDoDto filter)
        {
            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate > filter.ToDate)
            {
                return BadRequest("fromDate cannot be later than toDate.");
            }
            var results = await _toDoService.SearchAsync(filter);
            if (!User.IsInRole("Admin"))
                {
                results = results.Where(r => r.UserId == GetUserId()).ToList();
            }
            return Ok(results);
        }

        [HttpPut("{id:int}/ChangeStatus")]
        public async Task<IActionResult> ChangeStatus(int id)
        {
            // below logic of find then update should in service layer (all API's please )
            var item = await _toDoService.GetByIdAsync(id);
            if (item == null)
                return NotFound("No ToDo item found with the given ID.");
            if (item.UserId != GetUserId() && !User.IsInRole("Admin"))
                return Forbid("You are not authorized to access this ToDo item.");
            var updated = await _toDoService.ChangeStatusAsync(id);
            return Ok(updated);
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var stats = await _toDoService.GetStatisticsAsync(GetUserId());
            return Ok(stats);
        }
    }
}
