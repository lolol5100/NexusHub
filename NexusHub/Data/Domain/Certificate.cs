namespace NexusHub.Data.Domain
{
    public class Certificate
    {
        public int CertificateID { get; set; }
        public string AchievementName { get; set; } = "";
        public DateOnly IssueDate { get; set; }
        public DateOnly? ExpiryDate { get; set; }
        public string UserID { get; set; } = "";
    }
}
