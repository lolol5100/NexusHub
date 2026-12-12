namespace NexusHub.Data.Domain
{
    public class UserProfile
    {
        public int UserProfileID { get; set; }
        public string? DisplayName { get; set; }
        public string? ContactNumber { get; set; }
        public string AccountStatus { get; set; } = "Active";
        public string UserID { get; set; } = "";
    }
}
