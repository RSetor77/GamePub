using GamePub.Models;
using Microsoft.EntityFrameworkCore;

namespace GamePub
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Справочники
        public DbSet<ServerStatus> ServerStatuses => Set<ServerStatus>();
        public DbSet<MediaType> MediaTypes => Set<MediaType>();
        public DbSet<Platform> Platforms => Set<Platform>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<Genre> Genres => Set<Genre>();

        // Серверы и пользователи
        public DbSet<Server> Servers => Set<Server>();
        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();

        // Игры, версии и медиа
        public DbSet<Game> Games => Set<Game>();
        public DbSet<GameSubscription> GameSubscriptions => Set<GameSubscription>();
        public DbSet<GameMedia> GameMedia => Set<GameMedia>();
        public DbSet<GameVersion> GameVersions => Set<GameVersion>();
        public DbSet<DownloadLink> DownloadLinks => Set<DownloadLink>();

        // Посты, комментарии, реакции и вложения
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Reaction> Reactions => Set<Reaction>();
        public DbSet<Attachment> Attachments => Set<Attachment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Subscription>()
                .HasOne(s => s.Follower)
                .WithMany()
                .HasForeignKey(s => s.FollowerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Subscription>()
                .HasOne(s => s.Following)
                .WithMany()
                .HasForeignKey(s => s.FollowingId)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<Subscription>()
                .ToTable(t => t.HasCheckConstraint("chk_no_self_follow", "follower_id <> following_id"));

            
            modelBuilder.Entity<Attachment>()
                .ToTable(t => t.HasCheckConstraint(
                    "chk_attachment_target",
                    "(post_id IS NOT NULL AND comment_id IS NULL) OR (post_id IS NULL AND comment_id IS NOT NULL)"
                ));

            
            modelBuilder.Entity<Comment>()
                .ToTable(t => t.HasCheckConstraint(
                    "chk_comment_target",
                    "(post_id IS NOT NULL AND game_id IS NULL) OR (post_id IS NULL AND game_id IS NOT NULL)"
                ));

            
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var createdAt = entityType.FindProperty("CreatedAt");
                if (createdAt != null && createdAt.ClrType == typeof(DateTimeOffset))
                {
                    createdAt.SetDefaultValueSql("NOW()");
                }
            }

            
            modelBuilder.Entity<ServerStatus>().HasData(
                new ServerStatus { Id = 1, Name = "active" },
                new ServerStatus { Id = 2, Name = "silenced" },
                new ServerStatus { Id = 3, Name = "suspended" }
            );

            modelBuilder.Entity<Platform>().HasData(
                new Platform { Id = 1, Name = "Windows" },
                new Platform { Id = 2, Name = "Linux" },
                new Platform { Id = 3, Name = "macOS" },
                new Platform { Id = 4, Name = "Web" },
                new Platform { Id = 5, Name = "Android" }
            );
        }

    }
}
