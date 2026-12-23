
using AutoMapper;
using EF_core.Models;
using EF_core.Models.DTO;
using Microsoft.Extensions.Logging;
using projectApi.BLL.interfaces;
using projectApi.DAL.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class PurchaseBLL : IPurchaseBLL
{
    private readonly IPurchaseDal _purchaseDal;
    private readonly IGiftDal _giftDal;
    private readonly IMapper _mapper;
    private readonly ILogger<PurchaseBLL> _logger;

    public PurchaseBLL(
        IPurchaseDal purchaseDal,
        IGiftDal giftDal,
        IMapper mapper,
        ILogger<PurchaseBLL> logger)
    {
        _purchaseDal = purchaseDal;
        _giftDal = giftDal;
        _mapper = mapper;
        _logger = logger;
    }

    // ================= ADD =================
    public async Task<int> Add(PurchaseDTO dto)
    {
        try
        {
            _logger.LogInformation(
                "Add Purchase | UserId={UserId}, GiftId={GiftId}",
                dto.UserId, dto.GiftId);

            if (dto.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero");

            var gift = await _giftDal.Get(dto.GiftId);
            if (gift == null)
                throw new KeyNotFoundException("Gift not found");

            if (gift.IsRaffleDone)
                throw new InvalidOperationException("Raffle already completed");

            var existingDraft =
                await _purchaseDal.GetDraftByUserAndGift(dto.UserId, dto.GiftId);

            if (existingDraft != null)
            {
                existingDraft.Quantity += dto.Quantity;
                await _purchaseDal.UpdateIfNotConfirmed(existingDraft);
                return existingDraft.Id;
            }

            var purchase = _mapper.Map<Purchase>(dto);
            return await _purchaseDal.Add(purchase);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid argument for purchase.");
            throw; // Forward the exception
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Gift not found.");
            throw; // Forward the exception
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Raffle already completed.");
            throw; // Forward the exception
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error in Add | UserId={UserId}, GiftId={GiftId}",
                dto.UserId, dto.GiftId);
            throw; // General exception, to be logged
        }
    }

    // ================= UPDATE =================
    public async Task Update(int id, PurchaseDTO dto)
    {
        try
        {
            _logger.LogInformation("Update Purchase | PurchaseId={PurchaseId}", id);
            var existing = await _purchaseDal.GetById(id);
            if (existing.UserId != dto.UserId)
                throw new UnauthorizedAccessException("Not your purchase");

            var gift = await _giftDal.Get(dto.GiftId);
            if (gift == null)
                throw new KeyNotFoundException("Gift not found");

            if (gift.IsRaffleDone)
                throw new InvalidOperationException("Raffle already completed");

            if (dto.Quantity == 0)
            {
                await _purchaseDal.Delete(id);
                return;
            }

            var purchase = _mapper.Map<Purchase>(dto);
            purchase.Id = id;
            await _purchaseDal.UpdateIfNotConfirmed(purchase);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Gift not found.");
            throw;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Raffle already completed.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error in Update | PurchaseId={PurchaseId}", id);
            throw;
        }
    }

    // ================= DELETE =================
    public async Task Delete(int id, int userId)
    {
        try
        {
            _logger.LogInformation("Delete Purchase | PurchaseId={PurchaseId}", id);

            var purchase = await _purchaseDal.GetById(id);

            if (purchase.UserId != userId)
                throw new UnauthorizedAccessException("Not your purchase");

            await _purchaseDal.Delete(id);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Delete | PurchaseId={PurchaseId}", id);
            throw;
        }
    }

    // ================= GET =================
    public async Task<PurchaseDTO> GetById(int id)
    {
        try
        {
            _logger.LogInformation("Get Purchase | PurchaseId={PurchaseId}", id);

            var purchase = await _purchaseDal.GetById(id);
            if (purchase == null)
                throw new KeyNotFoundException("Purchase not found");

            return _mapper.Map<PurchaseDTO>(purchase);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Purchase not found.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error in GetById | PurchaseId={PurchaseId}", id);
            throw;
        }
    }

    // ================= CONFIRM =================
    public async Task ConfirmPurchase(int id, int userId)
    {
        try
        {
            _logger.LogInformation("Confirm Purchase | PurchaseId={PurchaseId}", id);

            var purchase = await _purchaseDal.GetById(id);

            if (purchase.UserId != userId)
                throw new UnauthorizedAccessException("Not your purchase");

            // ===== בדיקה אם ההגרלה כבר בוצעה =====
            var gift = await _giftDal.Get(purchase.GiftId);
            if (gift == null)
                throw new KeyNotFoundException("Gift not found");

            if (gift.IsRaffleDone)
                throw new InvalidOperationException("Cannot confirm purchase. The raffle has already been conducted for this gift.");

            // אישור רכישה
            await _purchaseDal.ConfirmPurchase(id);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Gift not found.");
            throw;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Raffle already completed.");
            throw;
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ConfirmPurchase | PurchaseId={PurchaseId}", id);
            throw;
        }
    }

    // ================= REPORT =================
    public async Task<decimal> CalculateTotalRevenue()
    {
        try
        {
            _logger.LogInformation("Calculate Total Revenue");
            var purchases = await _purchaseDal.GetAllConfirmed();

            if (purchases == null || !purchases.Any())
            {
                _logger.LogWarning("No confirmed purchases found.");
                return 0;
            }

            return purchases
                .Sum(p => p.Quantity * p.Gift.Price);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in CalculateTotalRevenue");
            throw;
        }
    }

    // ================= GET DRAFT =================
    public async Task<List<PurchaseDTO>> GetUserDraftPurchases(int userId)
    {
        try
        {
            _logger.LogInformation("GetUserDraftPurchases | UserId={UserId}", userId);

            var purchases = await _purchaseDal.GetDraftsByUser(userId);
            return _mapper.Map<List<PurchaseDTO>>(purchases);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error in GetUserDraftPurchases | UserId={UserId}", userId);
            throw;
        }
    }

    // ================= GET CONFIRMED BY USER =================
    public async Task<List<PurchaseDTO>> GetUserConfirmedPurchases(int userId)
    {
        try
        {
            _logger.LogInformation("GetUserConfirmedPurchases | UserId={UserId}", userId);

            var purchases = await _purchaseDal.GetConfirmedByUser(userId);
            return _mapper.Map<List<PurchaseDTO>>(purchases);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error in GetUserConfirmedPurchases | UserId={UserId}", userId);
            throw;
        }
    }

    // ================= GET ALL CONFIRMED =================
    public async Task<List<PurchaseDTO>> GetAllConfirmedPurchases()
    {
        try
        {
            _logger.LogInformation("GetAllConfirmedPurchases");

            var purchases = await _purchaseDal.GetAllConfirmed();
            return _mapper.Map<List<PurchaseDTO>>(purchases);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetAllConfirmedPurchases");
            throw;
        }
    }
 
    public async Task<List<GiftPurchasesDTO>> GetAllConfirmedPurchasesGroupedByGift()
    {
        try
        {
            _logger.LogInformation("Start fetching all confirmed purchases grouped by Gift");

            var purchases = await _purchaseDal.GetAllConfirmed();  // קריאה ל-DAL
            var result = GroupAndMapToDto(purchases);  // ממיר את הרכישות ל-DTO

            _logger.LogInformation("Completed fetching all confirmed purchases grouped by Gift");
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetAllConfirmedPurchasesGroupedByGift");  // תיעוד השגיאה ביומן
            throw;  // שחרור החריגה מחדש
        }
    }



    private List<GiftPurchasesDTO> GroupAndMapToDto(List<Purchase> purchases)
    {
        try
        {
            if (purchases == null || !purchases.Any())
            {
                _logger.LogWarning("No purchases to process.");
                return new List<GiftPurchasesDTO>();  // אם אין רכישות, מחזירים רשימה ריקה
            }

            return purchases
                .GroupBy(p => p.GiftId)  // קיבוץ רכישות לפי GiftId
                .Select(g => new GiftPurchasesDTO
                {
                    GiftId = g.Key,
                    GiftName = g.FirstOrDefault()!.Gift.Name,  // שם המתנה
                    Purchases = _mapper.Map<List<PurchaseDTO>>(g.ToList())  // ממיר את הרכישות ל-DTO
                })
                .ToList();  // מחזיר את הרשימה
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while grouping and mapping purchases to DTO");  // תיעוד השגיאה ביומן
            throw;  // שחרור החריגה מחדש
        }
    }

    public async Task<List<GiftPurchasesDTO>> GetMostExpensiveGiftsWithPurchases()
    {
        try
        {
            _logger.LogInformation("Start fetching most expensive confirmed purchases");

            var purchases = await _purchaseDal.GetConfirmedPurchasesForMostExpensiveGifts();  // קריאה לפונקציה של המתנות היקרות ביותר
            var result = GroupAndMapToDto(purchases);

            _logger.LogInformation("Completed fetching most expensive gifts with purchases");
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetMostExpensiveGiftsWithPurchases");  // תיעוד השגיאה ביומן
            throw;  // שחרור החריגה מחדש
        }
    }
    




    public async Task<List<GiftPurchasesDTO>> GetMostPurchasedGiftsGroupedByQuantity()
    {
        try
        {
            _logger.LogInformation("Start fetching most purchased gifts grouped by quantity");

            var purchases = await _purchaseDal.GetConfirmedPurchasesForMostPurchasedGifts();  // קריאה לפונקציה של המתנות הנרכשות ביותר
            _logger.LogInformation("Found {Count} purchases for most purchased gifts.", purchases.Count);

            return GroupAndMapToDto(purchases);  // ממיר את הרכישות ל-DTO
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetMostPurchasedGiftsGroupedByQuantity");  // תיעוד השגיאה ביומן
            throw;  // שחרור החריגה מחדש
        }
    }


}
