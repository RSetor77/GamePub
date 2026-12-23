using System.ComponentModel.DataAnnotations.Schema;

namespace GamePub.Models
{
    public class DownloadLink
    {
        public int Id { get; set; }
        public int VersionId { get; set; }
        [ForeignKey(nameof(Platform))]
        public int PlatformId { get; set; }
        public Platform Platform { get; set; } = null!;
        public string Url { get; set; } = string.Empty;
    }
}
