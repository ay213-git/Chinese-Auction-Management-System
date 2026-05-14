using System.ComponentModel.DataAnnotations;

namespace Server.Models.DTO
{

        public class GiftWinnerReport
        {
        [Required(ErrorMessage = "GiftName is required")]
        public string GiftName { get; set; }= string.Empty;
        [Required(ErrorMessage = "WinnerName is required")]
        public string WinnerName { get; set; }= string.Empty;
        [Required(ErrorMessage = "WinnerEmail is required")]
        public string WinnerEmail { get; set; }= string.Empty;
    }

    }

