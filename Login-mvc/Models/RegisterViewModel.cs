using System.ComponentModel.DataAnnotations;

namespace Login_mvc.Models
{
    public class RegisterViewModel
    {
        public string UserName { get; set; }
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required,MinLength(6)]
        public string Password { get; set; }
        [Required,Compare("Password",ErrorMessage ="Passwords do not match")]
        public string ConfirmPassword { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
