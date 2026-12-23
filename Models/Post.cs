using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace GamePub.Models
{
    [Index(nameof(Uri), IsUnique = true)]
    public class Post
    {
        public int Id { get; set; }
        public Guid? UserId { get; set; }
        public Guid? GameId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string? Text { get; set; }

        public DateTimeOffset? LastEdited { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        public string Uri { get; set; } = string.Empty;
        public bool IsLocal { get; set; }
    }
}
