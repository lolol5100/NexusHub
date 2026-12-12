namespace NexusHub.Data.Domain
{
    public class Note
    {
        public int NoteID { get; set; }

        public string Title { get; set; } = "";

        public string NoteText { get; set; } = "";

        public string? ColourTag { get; set; }

        public string UserID { get; set; } = "";
    }
}
