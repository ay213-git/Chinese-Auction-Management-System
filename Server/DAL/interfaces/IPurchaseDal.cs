using EF_core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPurchaseDal
{
    Task<int> Add(Purchase purchase);
    Task UpdateIfNotConfirmed(Purchase purchase);
    Task<List<Purchase>> GetDraftsByUser(int userId);
    Task<List<Purchase>> GetConfirmedByUser(int userId);
    Task<List<Purchase>> GetAllConfirmed();
    Task<Purchase> GetById(int id);
    Task<Purchase?> GetDraftByUserAndGift(int userId, int giftId);
    Task<List<Purchase>> GetConfirmedPurchasesByGiftId(int giftId);
    Task ConfirmPurchase(int id); // פונקציה לאישור רכישה
    Task Delete(int id);
    Task< List<Purchase>> GetAllConfirmedGroupedByGiftEfficient();
    Task<List<Purchase>> GetConfirmedPurchasesForMostExpensiveGifts();
    Task<List<Purchase>> GetConfirmedPurchasesForMostPurchasedGifts();
}
