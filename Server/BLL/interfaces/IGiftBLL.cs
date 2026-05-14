
using EF_core.Models.DTO;
using projectApi.Models;
using Server.Models.DTO;

public interface IGiftBLL
{
    Task<GiftDTO> Add(GiftDTO giftDTO);
    Task<GiftDTO> Update(int id, GiftDTO giftDTO);
    Task<GiftDTO?> Get(int id);
    Task<Object?> GetGiftOrWinnerReport(int giftId);
    Task<List<GiftDTO>> GetAll();
    Task Remove(int id);
    Task<List<GiftDTO>> FilterByCategory(Category category);
    Task<List<GiftDTO>> FilterByPrice(bool descending);

    // מתודה לחיפוש לפי חלק מהשם
    Task<List<GiftDTO>> FilterByName(string namePart);

    Task<List<GiftDTO>> FilterByDonorName(string donorName);
    Task<List<GiftDTO>> FilterByPurchasersCount(int minPurchasers);

    // בדיקה אם שם קיים במדויק
    //Task<bool> NameExistsExact(string name);

    Task<GiftWinnerReport> DrawWinnerForGift(int giftId);
    Task<List<GiftWinnerReport>> GetGiftWinnerReport();
    Task<List<GiftDTO>> GetGiftsByDonorIdAsync(int donorId);
}
