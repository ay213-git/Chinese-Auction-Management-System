
using System;
using System.ComponentModel.DataAnnotations;

namespace EF_core.Models.DTO
{
    public class PurchaseDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "UserId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "UserId must be a positive number")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "GiftId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "GiftId must be a positive number")]
        public int GiftId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be a positive number")]
        public int Quantity { get; set; }

        //public bool IsConfirmed { get; set; } = false;

        //[Required(ErrorMessage = "ConfirmedDate is required when IsConfirmed is true")]
        public DateTime? ConfirmedDate { get; set; } // תאריך אישור
    }
}
