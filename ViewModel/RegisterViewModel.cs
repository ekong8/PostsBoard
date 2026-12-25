using System.ComponentModel.DataAnnotations;

namespace PostsBoard.ViewModel
{
    // 가입 화면에서 받을 값만 정의합니다. User 모델을 그대로 받으면 UserID 같은 값도 보낼 수 있습니다.
    public class RegisterViewModel
    {
        [Required, EmailAddress, StringLength(255)]
        [Display(Name = "User ID")]
        public string UserName { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "User Name")]
        public string FullName { get; set; }

        [Required, StringLength(100, MinimumLength = 8)]
        public string Password { get; set; }
    }
}
