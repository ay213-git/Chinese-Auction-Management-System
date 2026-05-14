//using EF_core.Models.DTO;

//namespace projectApi.BLL.interfaces
//{
//    public interface IPurchaseBLL
//    {
//        Task<int> Add(PurchaseDTO dto);
//        Task Update(int id, PurchaseDTO dto);

//        Task Delete(int id, int userId);
//        Task ConfirmPurchase(int id, int userId);

//        Task<PurchaseDTO> GetById(int id);
//        Task<List<PurchaseDTO>> GetUserDraftPurchases(int userId);
//        Task<List<PurchaseDTO>> GetUserConfirmedPurchases(int userId);
//        Task<List<PurchaseDTO>> GetAllConfirmedPurchases();
//        Task<decimal> CalculateTotalRevenue();


//            Task<List<GiftPurchasesDTO>> GetAllConfirmedPurchasesGroupedByGift();
//            Task<List<GiftPurchasesDTO>> GetMostExpensiveGiftsWithPurchases();
//            Task<List<GiftPurchasesDTO>> GetMostPurchasedGiftsGroupedByQuantity();
//        }

//    }

using EF_core.Models.DTO;
using Microsoft.EntityFrameworkCore;
using projectApi.Models;

namespace projectApi.DAL.interfaces
{
    public interface IPurchaseBLL
    {
        Task<int> Add(PurchaseDTO dto);
        Task Update(int id, PurchaseDTO dto);
        Task Delete(int id, int userId);
        Task ConfirmPurchase(int id, int userId);

        Task<PurchaseDTO> GetById(int id);
        Task<List<PurchaseDTO>> GetUserDraftPurchases(int userId);
        Task<List<PurchaseDTO>> GetUserConfirmedPurchases(int userId);
        Task<List<PurchaseDTO>> GetAllConfirmedPurchases();
        Task<decimal> CalculateTotalRevenue();

        // מחזיר רשימה של רכישות מאושרות מקובצות לפי מתנה
        Task<List<GiftPurchasesDTO>> GetAllConfirmedPurchasesGroupedByGift();

        // מחזיר רק את המתנות היקרות ביותר עם רכישות
        Task<List<GiftPurchasesDTO>> GetMostExpensiveGiftsWithPurchases();

        // מחזיר את המתנות הנרכשות ביותר מקובצות לפי כמות
        Task<List<GiftPurchasesDTO>> GetMostPurchasedGiftsGroupedByQuantity();
    }
}
