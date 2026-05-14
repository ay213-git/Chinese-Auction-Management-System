using EF_core.Models.DTO;


public class GiftPurchasesDTO
{
    public int GiftId { get; set; }  // מזהה המתנה
    public string GiftName { get; set; } = string.Empty;  // שם המתנה
    public List<PurchaseDTO> Purchases { get; set; } = new List<PurchaseDTO>();  // רשימת הרכישות הקשורות למתנה
}
