//using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace EF_core.Models.DTO
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Email is required")]
        
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }=string.Empty;
    }
}
