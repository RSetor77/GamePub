using Microsoft.EntityFrameworkCore;

namespace GamePub.Models
{
    [PrimaryKey(nameof(UserId), nameof(GameId))]
    public class GameSubscription
    {
        public Guid UserId { get; set; }
        public AppUser User { get; set; } = null!;

        public Guid GameId { get; set; }
        public Game Game { get; set; } = null!;

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
