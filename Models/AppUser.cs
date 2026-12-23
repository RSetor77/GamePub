using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace GamePub.Models
{
    [Index(nameof(Email), IsUnique = true)]
    [Index(nameof(Handle), IsUnique = true)]
    [Index(nameof(ActorUri), IsUnique = true)]
    [Index(nameof(InboxUri), IsUnique = true)]
    [Index(nameof(OutboxUri), IsUnique = true)]
    public class AppUser
    {
        public Guid Id { get; set; }
        public Guid ServerId { get; set; }
        public required string Handle { get; set; }
        public required string Username { get; set; }
        public string? Email { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public string? BannerUrl { get; set; }
        public string? AvatarUrl { get; set; }
        public string ActorUri { get; set; } = string.Empty;
        public string InboxUri { get; set; } = string.Empty;
        public string OutboxUri { get; set; } = string.Empty;
        public string PubKey { get; set; } = string.Empty;
        public string? PrivKey { get; set; }
        public string HashedPassword { get; set; } = string.Empty;
    }
}
