using Microsoft.EntityFrameworkCore;

namespace GamePub.Models
{
    [Index(nameof(Uri), IsUnique = true)]
    public class GameVersion
    {
        public int Id { get; set; }
        public Guid GameId { get; set; }
        public string Version { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public bool IsLocal { get; set; }
        public string Uri { get; set; } = string.Empty;
    }
}
