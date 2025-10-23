using Microsoft.AspNetCore.Http;
using Todo.Application.DTOs.TodoDtos;

namespace Todo.Application.Interfaces.ITodo
{
    public interface IToDoService
    {
        Task<ToDoItemDto> AddAsync(CreateToDoDto dto);
        Task<bool> DeleteAsync(int id);
        Task<List<ToDoItemDto>> GetAllAsync();
        Task<ToDoItemDto?> GetByIdAsync(int id);
        Task<List<ToDoItemDto>> SearchAsync(SearchToDoDto dto);
        Task<ToDoItemDto?> ChangeStatusAsync(int id);
        //moved attachment related methods to separate interface and implementation
        Task<int> UploadAttachment(IFormFile files);
    }
}