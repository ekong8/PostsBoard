using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PostsBoard.Filters
{
    // 로그인하지 않은 요청을 막습니다. 화면은 로그인 페이지로 보내고, API는 401을 돌려줍니다.
    public class RequireLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.Session.GetUserId() != null)
            {
                return;
            }

            var isApi = context.HttpContext.Request.Path.StartsWithSegments("/api");
            context.Result = isApi
                ? (IActionResult)new UnauthorizedResult()
                : new RedirectToActionResult("Login", "Account", null);
        }
    }

    public static class SessionExtensions
    {
        private const string UserIdKey = "USER_LOGIN_KEY";

        public static int? GetUserId(this ISession session) => session.GetInt32(UserIdKey);
        public static void SetUserId(this ISession session, int userId) => session.SetInt32(UserIdKey, userId);
    }
}
