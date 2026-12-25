using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PostsBoard.Models;

namespace PostsBoard.Data
{
    public class PostDbContext : DbContext
    {
        private readonly IConfiguration configuration;

        public PostDbContext(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<PostComment> Comments { get; set; }
        public DbSet<PostCategory> PostCategories { get; set; }
        public DbSet<PostTagAssignment> PostTagAssignments { get; set; }
        public DbSet<PostTag> PostTags { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseMySQL(BuildConnectionString(configuration))
                .UseLazyLoadingProxies();
        }

        // SQL_HOST 환경 변수가 있으면 그 값을 쓰고, 없으면 appsettings.json의 MainDB를 씁니다.
        // 비밀번호가 들어 있으므로 로그로 남기지 않습니다.
        private static string BuildConnectionString(IConfiguration configuration)
        {
            if (string.IsNullOrEmpty(configuration["SQL_HOST"]))
            {
                return configuration.GetConnectionString("MainDB");
            }

            var builder = new DbConnectionStringBuilder
            {
                ["server"] = configuration["SQL_HOST"],
                ["port"] = configuration["SQL_PORT"] ?? "3306",
                ["database"] = configuration["SQL_SCHEMA"],
                ["user id"] = configuration["SQL_USERNAME"],
                ["password"] = configuration["SQL_PASSWORD"],
                ["sslmode"] = configuration["SQL_SSL_MODE"] ?? "Preferred"
            };
            return builder.ConnectionString;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<PostTagAssignment>(e =>
            {
                e.HasKey(a => new { a.PostID, a.TagID });
                e.HasOne<Post>()
                    .WithMany()
                    .HasForeignKey(p => p.PostID);

                e.HasOne<PostTag>()
                    .WithMany()
                    .HasForeignKey(p => p.TagID);
            });
        }
    }
}
