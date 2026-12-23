using Microsoft.EntityFrameworkCore;

namespace GamePub.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Platform
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
