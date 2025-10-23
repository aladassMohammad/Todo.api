namespace Todo.Domain.Models
{
    //enums should be in separate file 
    public enum ToDoStatus
        {
            Pending,
            InProgress,
            Completed
        }
    
    public class ToDoItem
    {
        public int Id { get; set; }        
        public string UserId { get; set; } = "";
        public string Title { get; set; } = "";   
        public string Description { get; set; } = "";
        public ToDoStatus Status { get; set; } = ToDoStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(7);
        public List<Attachment> Attachments { get; set; } = new List<Attachment>();

    }
}
