using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Todo.Domain.Models;
using Todo.infrastructure.Data;

namespace Todo.infrastructure.Workers
{
    public class OverdueTodoWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OverdueTodoWorker> _logger;

        public OverdueTodoWorker(IServiceProvider serviceProvider, ILogger<OverdueTodoWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Worker started at {time}", DateTimeOffset.Now);
                using (var scope = _serviceProvider.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    // fetch the data by pagination to avoid large data load in memory
                    // and you can process them in batches
                    var overdueTodos = dbContext.ToDoItems
                        .Where(x => x.DueDate < DateTime.Now && x.Status != ToDoStatus.Completed)
                        .ToList();

                    foreach (var todo in overdueTodos)
                    {
                        _logger.LogWarning($"Todo '{todo.Title}' is overdue. DueDate: {todo.DueDate}");
                    }
                }
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}