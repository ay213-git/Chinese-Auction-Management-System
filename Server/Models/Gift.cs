
using System.ComponentModel.DataAnnotations;

namespace projectApi.Models
{
    public enum Category
    {
        Car,
        HomeAndFamily,
        GiftsForWomen,
        GiftsForMen,
        TourismAndVacation,
        ShoppingForKids,
        BeautyAndGrooming,
        ElectricalProducts,
        
    }

    public class Gift
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public Category ? Category { get; set; }  // קטגוריה של המתנה
            public decimal Price { get; set; } // מחיר כרטיס הגרלה
            public string ? ImagePath { get; set; }
            public int DonorId { get; set; }
            [Required(ErrorMessage = "Donor is required")]
            public Donor Donor { get; set; } = null!; // קשר לתורם
            public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();    // קשר לסל הקניות
            public bool IsRaffleDone { get; set; } = false;
            public int? WinnerUserId { get; set; }
            
    }

    }

