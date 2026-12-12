namespace NexusHub.Data.Domain
{
    public class DashboardWidget
    {
        public int DashboardWidgetID { get; set; }
        public string WidgetName { get; set; } = "";
        public int GridPosition { get; set; }
        public string UserID { get; set; } = "";
    }
}
