using System.ComponentModel.DataAnnotations.Schema;

namespace GamePub.Models
{
    public class Server
    {
        public Guid Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public string SharedInboxUrl { get; set; } = string.Empty;

        [ForeignKey(nameof(Status))]
        public int StatusId { get; set; }
        public ServerStatus Status { get; set; } = null!;
    }
}
