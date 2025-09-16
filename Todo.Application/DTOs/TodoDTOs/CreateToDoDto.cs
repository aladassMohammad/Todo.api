using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Todo.Application.DTOs.TodoDtos
{
    public class CreateToDoDto
    {
        [Required(ErrorMessage = "Title is requierd")]
        [MaxLength(100,ErrorMessage ="cannot be more than 100 char")]
        public string Title { get; set; } = null!;

        [MaxLength(300,ErrorMessage = "cannot be more than 300 char")]
        public string Description { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(7);
        public List<int> AttachmentIds { get; set; } = new List<int>();
    }
}
