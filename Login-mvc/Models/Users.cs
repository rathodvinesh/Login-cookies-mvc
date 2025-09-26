using System.ComponentModel.DataAnnotations;

namespace Login_mvc.Models
{
    public class Users
    {
        [Key]
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        [Required,EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
