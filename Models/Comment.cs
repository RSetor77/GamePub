using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace GamePub.Models
{
    [Index(nameof(Uri), IsUnique = true)]
    public class Comment
    {
        public int Id { get; set; }
        [ForeignKey(nameof(Parent))]
        public int? ParentId { get; set; }
        public Comment? Parent { get; set; }
        [ForeignKey(nameof(Post))]
        public int? PostId { get; set; }
        public Post? Post { get; set; }
        public Guid? GameId { get; set; }

        public string Text { get; set; } = string.Empty;
      
        public bool IsLocal { get; set; }
        public string Uri { get; set; } = string.Empty;
    }
}
