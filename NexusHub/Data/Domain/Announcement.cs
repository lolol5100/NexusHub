namespace NexusHub.Data.Domain
{
    public class Announcement
    {
        public int AnnouncementID { get; set; }
        public string Title { get; set; } = "";
        public string MessageText { get; set; } = "";
        public DateTime PublishAt { get; set; }
        public string StaffUserID { get; set; } = "";
    }
}
