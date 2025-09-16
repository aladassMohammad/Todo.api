using Todo.Application.DTOs.TodoDTOs;
using Todo.Domain.Models;

namespace Todo.Application.Interfaces.ITodo
{
    public interface IToDoRepository
    {
        Task<List<ToDoItem>> GetAllAsync();
        Task<ToDoItem?> GetByIdAsync(int id);
        Task AddAsync(ToDoItem item);
        Task UpdateAsync(ToDoItem item);
        Task DeleteAsync(int id);
        Task<List<ToDoItem>> SearchAsync(string? title, ToDoStatus? status, string? desc, DateTime? fromDate, DateTime? toDate);
        Task<ToDoStatisticsDto> GetStatisticsAsync(string UserId);
        Task<int> AddAttachmentAsync(Attachment attachment);
        Task<Attachment?> GetAttachmentByIdAsync(int attachmentId);
        Task UpdateAttachmentAsync(Attachment attachment);
    }
}
