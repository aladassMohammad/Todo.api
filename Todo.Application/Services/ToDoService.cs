using AutoMapper;
using Microsoft.AspNetCore.Http;
using System.Net.Mail;
using Todo.Application.DTOs.TodoDtos;
using Todo.Application.DTOs.TodoDTOs;
using Todo.Application.Interfaces.ITodo;
using Todo.Domain.Models;
using Attachment = Todo.Domain.Models.Attachment;

namespace Todo.Application.Services
{
    public class ToDoService : IToDoService
    {
        private readonly IToDoRepository _toDoRepository;
        private readonly IMapper _mapper;

        public ToDoService(IToDoRepository toDoRepository, IMapper mapper)
        {
            _toDoRepository = toDoRepository;
            _mapper = mapper;
        }

        public async Task<List<ToDoItemDto>> GetAllAsync()
        {
            var items = await _toDoRepository.GetAllAsync();
            return _mapper.Map<List<ToDoItemDto>>(items);
        }

        public async Task<ToDoItemDto?> GetByIdAsync(int id)
        {
            var item = await _toDoRepository.GetByIdAsync(id);
            return _mapper.Map<ToDoItemDto?>(item);
        }

        public async Task<ToDoItemDto> AddAsync(CreateToDoDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Title cannot be empty.");

            var todo = _mapper.Map<ToDoItem>(dto);
            todo.Status = ToDoStatus.Pending;
            todo.CreatedAt = DateTime.Now;
            todo.UserId = dto.UserId;
            todo.DueDate = dto.DueDate;

            await _toDoRepository.AddAsync(todo);
            
            if (dto.AttachmentIds!= null && dto.AttachmentIds.Count > 0)
            {
                foreach (var attachmentId in dto.AttachmentIds)
                {
                    var attachment =await _toDoRepository.GetAttachmentByIdAsync(attachmentId);
                    if (attachment != null)
                    {
                        attachment.ToDoItemId = todo.Id;
                        await _toDoRepository.UpdateAttachmentAsync(attachment);
                    }
                }
            }
            return _mapper.Map<ToDoItemDto>(todo);
        }

        public async Task<ToDoItemDto?> UpdateStatusAsync(int id, ToDoStatus newStatus)
        {
            var todo = await _toDoRepository.GetByIdAsync(id);
            if (todo == null) return null;

            if (todo.DueDate<DateTime.Now && newStatus == ToDoStatus.Completed)
                throw new InvalidOperationException("Cannot change status of an overdue task.");

            if (!Enum.IsDefined(typeof(ToDoStatus), newStatus))
                throw new ArgumentException("Invalid status value it got to be between 0 and 2");

            todo.Status =newStatus;
            await _toDoRepository.UpdateAsync(todo);

            return _mapper.Map<ToDoItemDto>(todo);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _toDoRepository.GetByIdAsync(id);
            if (existing == null) return false;

            await _toDoRepository.DeleteAsync(id);
            return true;
        }

        public async Task<List<ToDoItemDto>> SearchAsync(SearchToDoDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title) &&
                string.IsNullOrWhiteSpace(dto.Description) &&
                !dto.Status.HasValue &&
                !dto.FromDate.HasValue &&
                !dto.ToDate.HasValue)
            {
                var items = await _toDoRepository.GetAllAsync();
                return _mapper.Map<List<ToDoItemDto>>(items);
            }

            var results = await _toDoRepository.SearchAsync(dto.Title, (ToDoStatus?)dto.Status, dto.Description,dto.FromDate,dto.ToDate);
            return _mapper.Map<List<ToDoItemDto>>(results);
        }

        public async Task<ToDoItemDto?> ChangeStatusAsync(int id)
        {
            var todo = await _toDoRepository.GetByIdAsync(id);
            if (todo == null) return null;
            if (todo.DueDate < DateTime.Now && todo.Status != ToDoStatus.Completed)
                throw new InvalidOperationException("Cannot change status of an overdue task.");
            switch (todo.Status)
            {
                case ToDoStatus.Pending:
                    todo.Status = ToDoStatus.InProgress;
                    break;
                case ToDoStatus.InProgress:
                    todo.Status = ToDoStatus.Completed;
                    break;
                case ToDoStatus.Completed:
                    todo.Status = ToDoStatus.Pending;
                    break;
            }
            await _toDoRepository.UpdateAsync(todo);
            return _mapper.Map<ToDoItemDto>(todo);
        }

        public async Task<ToDoStatisticsDto?> GetStatisticsAsync(String UserId)
        {
            var statistics = await _toDoRepository.GetStatisticsAsync(UserId);
            if (statistics == null) return null;
            return _mapper.Map<ToDoStatisticsDto>(statistics);
        }

        public async Task<int> UploadAttachment(IFormFile file)
        {
            string folderPath = Path.Combine("uploads");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var filePath = Path.Combine(folderPath, file.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var attachment = new Attachment
            {
                FileName = file.FileName,
                FilePath = filePath,
                ContentType= file.ContentType,
                UploadedAt = DateTime.Now
            };
            var attachmentId = await _toDoRepository.AddAttachmentAsync(attachment);
            return attachmentId;
        }

        public async Task<Attachment?> GetAttachmentByIdAsync(int attachmentId)
        {
            return await _toDoRepository.GetAttachmentByIdAsync(attachmentId);
        }
    }
}
