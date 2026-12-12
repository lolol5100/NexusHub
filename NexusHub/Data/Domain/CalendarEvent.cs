namespace NexusHub.Data.Domain
{
    public class CalendarEvent
    {
        public int CalendarEventID { get; set; }
        public string EventTitle { get; set; } = "";
        public DateTime StartsAt { get; set; }
        public DateTime? RemindAt { get; set; }
        public string UserID { get; set; } = "";

    }
}
