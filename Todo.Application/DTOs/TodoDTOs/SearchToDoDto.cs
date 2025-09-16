using System.ComponentModel.DataAnnotations;

namespace Todo.Application.DTOs.TodoDtos
{
    public class SearchToDoDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

    }
}
