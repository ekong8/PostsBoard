using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PostsBoard.Data;
using PostsBoard.Filters;
using PostsBoard.InputModels;
using PostsBoard.Models;

namespace PostsBoard.ApiController
{
    [Route("api/posts")]
    [ApiController]
    [RequireLogin]
    public class PostApiController : ControllerBase
    {
        private readonly PostDbContext context;

        public PostApiController(PostDbContext context)
        {
            this.context = context;
        }

        // RequireLogin을 통과했으므로 항상 값이 있습니다.
        private int CurrentUserId => HttpContext.Session.GetUserId().Value;

        // 화면에 필요한 값만 골라 보냅니다.
        // Post를 그대로 보내면 연결된 User의 이메일과 비밀번호까지 응답에 포함됩니다.
        private static object ToResponse(Post post) => new
        {
            post.PostID,
            post.Title,
            post.Content,
            post.Views,
            post.Likes,
            post.PostedDate,
            post.LastUpdatedDate,
            Category = new { post.Category.CategoryID, post.Category.CategoryName },
            User = new { post.User.UserID, post.User.FullName }
        };

        private static object ToResponse(PostComment comment) => new
        {
            comment.CommentID,
            comment.PostID,
            comment.Content,
            comment.Likes,
            comment.CommentedDate
        };

        // ---------- 글 ----------

        [HttpGet]
        public IActionResult GetPosts() =>
            Ok(context.Posts.OrderByDescending(p => p.PostID).ToList().Select(ToResponse));

        [HttpGet("{id:int}")]
        public IActionResult GetPostByID(int id)
        {
            var post = context.Posts.SingleOrDefault(p => p.PostID == id);
            return post == null ? NotFound() : (IActionResult)Ok(ToResponse(post));
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddPost([FromBody] PostInputModel inputModel)
        {
            if (!context.PostCategories.Any(c => c.CategoryID == inputModel.CategoryID))
            {
                return BadRequest("Invalid category Id");
            }

            context.Posts.Add(new Post
            {
                Title = inputModel.Title,
                Content = inputModel.Content,
                CategoryID = inputModel.CategoryID,
                PostedDate = DateTime.UtcNow,
                LastUpdatedDate = DateTime.UtcNow,
                UserID = CurrentUserId
            });
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePostByID([FromBody] PostInputModel inputModel, int id)
        {
            var post = context.Posts.SingleOrDefault(p => p.PostID == id);
            if (post == null)
            {
                return NotFound();
            }
            if (post.UserID != CurrentUserId)
            {
                return StatusCode(StatusCodes.Status403Forbidden);
            }
            if (!context.PostCategories.Any(c => c.CategoryID == inputModel.CategoryID))
            {
                return BadRequest("Invalid category Id");
            }

            post.Title = inputModel.Title;
            post.Content = inputModel.Content;
            post.CategoryID = inputModel.CategoryID;
            post.LastUpdatedDate = DateTime.UtcNow;
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePostByID(int id)
        {
            var post = context.Posts.SingleOrDefault(p => p.PostID == id);
            if (post == null)
            {
                return NotFound();
            }
            if (post.UserID != CurrentUserId)
            {
                return StatusCode(StatusCodes.Status403Forbidden);
            }

            context.Posts.Remove(post);
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("like")]
        public async Task<IActionResult> IncrementPostLike(int postId)
        {
            var updated = await context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Posts SET Likes = Likes + 1 WHERE PostID = {postId}");
            if (updated == 0)
            {
                return NotFound();
            }
            return Ok(ToResponse(context.Posts.Single(p => p.PostID == postId)));
        }

        // ---------- 댓글 ----------

        [HttpGet("listcomment")]
        public IActionResult GetComments() =>
            Ok(context.Comments.OrderBy(c => c.CommentID).ToList().Select(ToResponse));

        [HttpPost("addcomment")]
        public async Task<IActionResult> AddComment(int postId, [FromBody] PostCommentInputModel inputModel)
        {
            if (!context.Posts.Any(p => p.PostID == postId))
            {
                return NotFound();
            }

            context.Comments.Add(new PostComment
            {
                Content = inputModel.Content,
                CommentedDate = DateTime.UtcNow,
                LastUpdatedDate = DateTime.UtcNow,
                PostID = postId,
                UserID = CurrentUserId
            });
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("comment/like")]
        public async Task<IActionResult> IncrementCommentLike(int commentId)
        {
            var updated = await context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Comments SET Likes = Likes + 1 WHERE CommentID = {commentId}");
            if (updated == 0)
            {
                return NotFound();
            }
            return Ok(ToResponse(context.Comments.Single(c => c.CommentID == commentId)));
        }

        [HttpPut("comment/{id:int}")]
        public async Task<IActionResult> UpdateCommentByID([FromBody] PostCommentInputModel inputModel, int id)
        {
            var comment = context.Comments.SingleOrDefault(c => c.CommentID == id);
            if (comment == null)
            {
                return NotFound();
            }
            if (comment.UserID != CurrentUserId)
            {
                return StatusCode(StatusCodes.Status403Forbidden);
            }

            comment.Content = inputModel.Content;
            comment.LastUpdatedDate = DateTime.UtcNow;
            await context.SaveChangesAsync();
            return Ok(ToResponse(comment));
        }

        [HttpDelete("comment/{id:int}")]
        public async Task<IActionResult> DeleteCommentByID(int id)
        {
            var comment = context.Comments.SingleOrDefault(c => c.CommentID == id);
            if (comment == null)
            {
                return NotFound();
            }
            if (comment.UserID != CurrentUserId)
            {
                return StatusCode(StatusCodes.Status403Forbidden);
            }

            context.Comments.Remove(comment);
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
