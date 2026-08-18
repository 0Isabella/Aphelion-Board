namespace AphelionBoard.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Priority Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public int Position { get; set; }

        public int BoardColumnId { get; set; }
        public BoardColumn BoardColumn { get; set; } = null!;
    }

    public enum Priority
    {
        Low,
        Medium,
        High
    }
}