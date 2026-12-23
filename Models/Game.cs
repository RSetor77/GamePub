using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace GamePub.Models
{
    [Index(nameof(Uri), IsUnique = true)]
    public class Game
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; } 

        public required string Name { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        public bool IsLocal { get; set; }
        public string Uri { get; set; } = string.Empty;

        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
        public ICollection<Genre> Genres { get; set; } = new List<Genre>();
    }
}
