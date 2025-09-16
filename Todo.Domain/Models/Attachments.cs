namespace Todo.Domain.Models
{
    public class Attachment
    {
        public int Id { get; set; }
        public int? ToDoItemId { get; set; }
        public string FileName { get; set; } = "";
        public string FilePath { get; set; } = "";
        public string ContentType { get; set; }= "";
        public DateTime UploadedAt { get; set; } = DateTime.Now;
        public ToDoItem? ToDoItem { get; set; }

    }
}
