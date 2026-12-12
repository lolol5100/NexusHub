using System.ComponentModel.DataAnnotations;

namespace NexusHub.Data.Domain
{
    public class Bookmark
    {
        public int BookmarkID { get; set; }
        public string Title { get; set; } = "";

        public string WebsiteURL { get; set; } = "";

        public string Category { get; set; } = "";
        public string UserID { get; set; } = "";
    }
}
