namespace GamePub.Models
{
    public class GameMedia
    {
        public int Id { get; set; }
        public Guid GameId { get; set; }
        public Guid MediaTypeId { get; set; }
        public string? Url { get; set; }
    }
}
