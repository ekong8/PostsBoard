using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PostsBoard.Data;
using PostsBoard.Filters;
using PostsBoard.ViewModel;

namespace PostsBoard.Controllers
{
    // 화면만 담당합니다. 글과 댓글의 저장·수정·삭제는 ApiController/PostApiController.cs에 있습니다.
    [RequireLogin]
    public class PostController : Controller
    {
        private readonly PostDbContext context;

        public PostController(PostDbContext context)
        {
            this.context = context;
        }

        public IActionResult Index() => View();

        [HttpGet("Post/{id:int}")]
        public async Task<IActionResult> DetailPost(int id)
        {
            // 값을 읽어서 1을 더해 저장하면 동시에 열었을 때 조회수가 빠질 수 있어 DB에서 바로 더합니다.
            await context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Posts SET Views = Views + 1 WHERE PostID = {id}");

            var post = context.Posts.SingleOrDefault(p => p.PostID == id);
            if (post == null)
            {
                return NotFound();
            }
            var userId = HttpContext.Session.GetUserId();
            ViewBag.CurrentUserName = context.Users.Where(u => u.UserID == userId).Select(u => u.FullName).SingleOrDefault();
            return View("PostDetails", post);
        }

        public IActionResult AddPost() => View(context.PostCategories.ToList());

        public IActionResult EditPost(int id)
        {
            var post = context.Posts.SingleOrDefault(p => p.PostID == id);
            if (post == null)
            {
                return NotFound();
            }
            if (post.UserID != HttpContext.Session.GetUserId())
            {
                return RedirectToAction("DetailPost", new { id });
            }

            return View("EditPost", new EditPostViewModel
            {
                Post = post,
                Categories = context.PostCategories.ToList()
            });
        }

        public IActionResult CommentListPartial(int postId)
        {
            var post = context.Posts.SingleOrDefault(p => p.PostID == postId);
            if (post == null)
            {
                return NotFound();
            }
            return PartialView("_CommentList", post.Comments);
        }
    }
}
