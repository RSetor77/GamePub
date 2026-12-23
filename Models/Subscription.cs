using Microsoft.EntityFrameworkCore;

namespace GamePub.Models
{
    [PrimaryKey(nameof(FollowerId), nameof(FollowingId))]
    public class Subscription
    {
        public Guid FollowerId { get; set; }
        public AppUser Follower { get; set; } = null!;

        public Guid FollowingId { get; set; }
        public AppUser Following { get; set; } = null!;

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
