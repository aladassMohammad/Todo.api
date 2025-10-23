using Microsoft.EntityFrameworkCore;
using Todo.Application.DTOs.TodoDTOs;
using Todo.Application.Interfaces.ITodo;
using Todo.Domain.Models;

namespace Todo.infrastructure.Data
{
    public class ToDoRepository : IToDoRepository
    {
        private readonly AppDbContext dbContext;

        public ToDoRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        //avoid list all data , use pagination 
        public async Task<List<ToDoItem>> GetAllAsync() =>
            await dbContext.ToDoItems.ToListAsync();

        public async Task<ToDoItem?> GetByIdAsync(int id) =>
            await dbContext.ToDoItems.FindAsync(id);

        public async Task AddAsync(ToDoItem item)
        {
            await dbContext.ToDoItems.AddAsync(item);
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(ToDoItem item)
        {
            dbContext.ToDoItems.Update(item);
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await dbContext.ToDoItems.FindAsync(id);
            if (item != null)
            {
                dbContext.ToDoItems.Remove(item);
                await dbContext.SaveChangesAsync();
            }
        }

        public async Task<List<ToDoItem>> SearchAsync(
            string? title, ToDoStatus? status, string? desc, DateTime? fromDate, DateTime? toDate)
        {
            var query = dbContext.ToDoItems.AsQueryable();
            // as AsNoTracking can be applied once after building the query
            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(x => x.Title.Contains(title)).AsNoTracking();

            if (!string.IsNullOrWhiteSpace(desc))
                query = query.Where(x => x.Description.Contains(desc)).AsNoTracking();

            if (status.HasValue)
                query = query.Where(x => x.Status == status).AsNoTracking();

            if (fromDate.HasValue)
                query = query.Where(x => x.CreatedAt >= fromDate.Value).AsNoTracking();

            if (toDate.HasValue)
                query = query.Where(x => x.CreatedAt <= toDate.Value).AsNoTracking();

            return await query.ToListAsync();
        }

        public async Task<ToDoStatisticsDto> GetStatisticsAsync(string UserId)
        {
            var stats = await dbContext.ToDoItems
                .Where(x => x.UserId == UserId)
                .GroupBy(x => 1)
                .Select(g => new ToDoStatisticsDto
                {
                    TotalTasks = g.Count(),
                    CompletedTasks = g.Count(x => x.Status == ToDoStatus.Completed),
                    PendingTasks = g.Count(x => x.Status == ToDoStatus.Pending),
                    InProgressTasks = g.Count(x => x.Status == ToDoStatus.InProgress),
                    OverdueTasks = g.Count(x => x.DueDate < DateTime.Now && x.Status != ToDoStatus.Completed)
                }).AsNoTracking()
                .FirstOrDefaultAsync();

            return stats ?? new ToDoStatisticsDto();
        }

        public async Task<int> AddAttachmentAsync(Attachment attachment)
        {
            await dbContext.Attachments.AddAsync(attachment);
            await dbContext.SaveChangesAsync();
            return attachment.Id;
        }

        public async Task<Attachment?> GetAttachmentByIdAsync(int attachmentId)
        {
           return await dbContext.Attachments.FindAsync(attachmentId);
        }

        public async Task UpdateAttachmentAsync(Attachment attachment)
        {
            dbContext.Attachments.Update(attachment);
            await dbContext.SaveChangesAsync();
        }
    }
}
