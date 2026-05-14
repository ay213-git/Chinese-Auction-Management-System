//using projectApi.Models;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;

//namespace EF_core.Models.DTO
//{
//    public class DonorDTO
//    {
//        //public string Name { get; set; } = string.Empty;
//        //public string Email { get; set; } = string.Empty;
//        //public string Phone { get; set; } = string.Empty;
//        //public IEnumerable<Gift> Gifts { get; set; } = new List<Gift>();
//        public int Id { get; set; }
//        [Required(ErrorMessage = "Donor name is required")]
//        [RegularExpression(@"^[a-zA-Zא-ת ]+$", ErrorMessage = "Gift name must contain letters only")]
//        public string Name { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Email is required")]
//        [EmailAddress(ErrorMessage = "Invalid email address format")]
//        public string Email { get; set; } = string.Empty;

//        //[Phone(ErrorMessage = "Invalid phone number")]// בודק שבכללי מדובר בפורמט תקין של טלפון (מאפשר מקפיFם, רווחים..
//        [MinLength(10, ErrorMessage = "Phone number must be exactly 10 digits")]
//        //אפשר גם ככה
//        //[MinLength(10)]
//        [MaxLength(10)]
//        [RegularExpression(@"^05\d{8}$", ErrorMessage = "Phone number must be a valid Israeli mobile number (10 digits, starts with 05)")]

//        public string ? Phone { get; set; } = string.Empty;
//    }
//}using projectApi.Models;
using System.ComponentModel.DataAnnotations;

namespace EF_core.Models.DTO
{
    public class DonorDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Donor name is required")]
        [RegularExpression(@"^[a-zA-Zא-ת ]+$", ErrorMessage = "Donor name must contain letters only")]
        [MinLength(2, ErrorMessage = "Donor name must be at least 2 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^05\d{8}$", ErrorMessage = "Phone number must be a valid Israeli mobile number (10 digits, starts with 05)")]
        [StringLength(10, ErrorMessage = "Phone number must be exactly 10 digits")]
        public string Phone { get; set; } = string.Empty;
    }
}

