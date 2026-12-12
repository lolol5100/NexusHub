namespace NexusHub.Data.Domain
{
    public class Goal
    {
        public int GoalID { get; set; }
        public string GoalName { get; set; } = "";
        public int TargetValue { get; set; }
        public int CurrentValue { get; set; }
        public string UserID { get; set; } = "";
    }
}
