
using System.ComponentModel.DataAnnotations;
namespace EF_core.Models.DTO
{

        public class UserDTO
        {
        public int Id { get; set; }
        [Required(ErrorMessage = "User name is required")]
            [RegularExpression(@"^[a-zA-Zא-ת ]+$", ErrorMessage = "User name must contain letters only")]
            public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
            [EmailAddress(ErrorMessage = "Invalid email address format")]

            public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "User phone is required")]
        //[Phone(ErrorMessage = "Invalid phone number")]// בודק שבכללי מדובר בפורמט תקין של טלפון (מאפשר מקפיFם, רווחים..
        [MinLength(10, ErrorMessage = "Phone number must be exactly 10 digits")]
            //אפשר גם ככה
            //[MinLength(10)]
            [MaxLength(10)]
        [RegularExpression(@"^05\d{8}$", ErrorMessage = "Phone number must be a valid Israeli mobile number (10 digits, starts with 05)")]
        public string  Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "User password is required")]
        [RegularExpression(@"^\d+$", ErrorMessage = "The value must contain numbers only.")]
            [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
            public string Password { get; set; } =string.Empty;
    }
    }


