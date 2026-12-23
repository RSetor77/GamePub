using System.ComponentModel.DataAnnotations.Schema;

namespace GamePub.Models
{
    public class Reaction
    {
        public int Id { get; set; }
        public int PostId {  get; set; }
        public Post Post { get; set; } = null!;
        [ForeignKey(nameof(OwnerId))]
        public Guid OwnerId { get; set; }
        public AppUser AppUser { get; set; } = null!;
        public string Emoji { get; set; } = string.Empty;
    }
}
