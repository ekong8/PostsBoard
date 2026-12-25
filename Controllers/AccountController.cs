using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PostsBoard.Data;
using PostsBoard.Filters;
using PostsBoard.Models;
using PostsBoard.ViewModel;

namespace PostsBoard.Controllers
{
    public class AccountController : Controller
    {
        private readonly PostDbContext context;
        private readonly IPasswordHasher<User> passwordHasher;

        public AccountController(PostDbContext context, IPasswordHasher<User> passwordHasher)
        {
            this.context = context;
            this.passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userName = model.UserName.Trim().ToLowerInvariant();
                var user = context.Users.SingleOrDefault(u => u.UserName == userName);

                // DB에는 해시만 있으므로 입력한 비밀번호를 같은 방식으로 해시해 비교합니다.
                if (user != null &&
                    passwordHasher.VerifyHashedPassword(user, user.Password, model.Password) != PasswordVerificationResult.Failed)
                {
                    HttpContext.Session.Clear();
                    HttpContext.Session.SetUserId(user.UserID);
                    return RedirectToAction("Index", "Post");
                }
            }

            ModelState.AddModelError(string.Empty, "Username or Password is not correct!");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new User
            {
                UserName = model.UserName.Trim().ToLowerInvariant(),
                FullName = model.FullName.Trim()
            };
            user.Password = passwordHasher.HashPassword(user, model.Password);

            if (context.Users.Any(u => u.UserName == user.UserName))
            {
                ModelState.AddModelError(nameof(model.UserName), "This email is already registered.");
                return View(model);
            }

            try
            {
                context.Users.Add(user);
                context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                // 같은 이메일이 동시에 가입하면 DB의 고유 인덱스가 막습니다.
                ModelState.AddModelError(nameof(model.UserName), "This email is already registered.");
                return View(model);
            }

            HttpContext.Session.SetUserId(user.UserID);
            return RedirectToAction("Index", "Post");
        }
    }
}
