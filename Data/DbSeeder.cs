using System;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using PostsBoard.Models;

namespace PostsBoard.Data
{
    // 처음 실행할 때만 카테고리와 데모 계정, 예시 글을 넣습니다.
    public static class DbSeeder
    {
        public const string DemoUserName = "demo@postsboard.com";
        public const string DemoPassword = "demo1234";

        public static void Seed(PostDbContext context, IPasswordHasher<User> passwordHasher)
        {
            if (context.PostCategories.Any())
            {
                return;
            }

            var notice = new PostCategory { CategoryName = "Notice" };
            context.PostCategories.AddRange(
                notice,
                new PostCategory { CategoryName = "Question" },
                new PostCategory { CategoryName = "Free talk" });

            var demo = new User { UserName = DemoUserName, FullName = "Demo User" };
            demo.Password = passwordHasher.HashPassword(demo, DemoPassword);
            context.Users.Add(demo);
            context.SaveChanges();

            context.Posts.Add(new Post
            {
                Title = "Welcome to PostsBoard",
                Content = "This is a demo post. Try adding a comment or writing your own post.",
                CategoryID = notice.CategoryID,
                UserID = demo.UserID,
                PostedDate = DateTime.UtcNow,
                LastUpdatedDate = DateTime.UtcNow
            });
            context.SaveChanges();
        }
    }
}
