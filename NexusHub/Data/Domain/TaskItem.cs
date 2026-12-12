namespace NexusHub.Data.Domain
{
    public class TaskItem
    {
        public int TaskItemID { get; set; }
        public string TaskDescription { get; set; } = "";
        public DateTime? DueAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string UserID { get; set; } = "";
    }
}
