using System.ComponentModel.DataAnnotations.Schema;

namespace GamePub.Models
{
    public class Attachment
    {
        public int Id { get; set; }
        [ForeignKey(nameof(Post))]
        public int? PostId { get; set; }
        public Post? Post { get; set; }
        [ForeignKey(nameof(Comment))]
        public int? CommentId { get; set; }
        public Comment? Comment { get; set; }
        public required string Name { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}
