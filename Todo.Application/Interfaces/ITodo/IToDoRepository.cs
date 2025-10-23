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
        //you can pass one model that contains all search parameters 
        Task<List<ToDoItem>> SearchAsync(string? title, ToDoStatus? status, string? desc, DateTime? fromDate, DateTime? toDate);
        Task<ToDoStatisticsDto> GetStatisticsAsync(string UserId);
        //moved attachment related methods to separate interface and implementation
        Task<int> AddAttachmentAsync(Attachment attachment);
        Task<Attachment?> GetAttachmentByIdAsync(int attachmentId);
        Task UpdateAttachmentAsync(Attachment attachment);
    }
}
