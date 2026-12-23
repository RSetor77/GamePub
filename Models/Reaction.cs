using System.ComponentModel.DataAnnotations.Schema;

namespace GamePub.Models
{
    public class Reactions
    {
        public int Id { get; set; }
        public int PostId {  get; set; }
        public Post Post { get; set; } = null!;
        [ForeignKey(nameof(OwnerId))]
        public int OwnerId { get; set; }
        public AppUser AppUser { get; set; } = null!;
        public string Emoji { get; set; } = string.Empty;
    }
}
