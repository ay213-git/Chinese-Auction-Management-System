using EF_core.DAL;
using EF_core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projectApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class PurchaseDal : IPurchaseDal
{
    private readonly ChineseSaleContext _context;
    public PurchaseDal(ChineseSaleContext context) => _context = context;

    public async Task<int> Add(Purchase purchase)
    {
        purchase.IsConfirmed = false;
        purchase.ConfirmedDate = null;

        _context.Purchases.Add(purchase);
        await _context.SaveChangesAsync();
        return purchase.Id;
    }

    public async Task UpdateIfNotConfirmed(Purchase purchase)
    {
        var existing = await _context.Purchases.FindAsync(purchase.Id);
        if (existing == null) throw new InvalidOperationException("Purchase not found");
        if (existing.IsConfirmed) throw new InvalidOperationException("Cannot update confirmed purchase");

        if (purchase.GiftId != 0) existing.GiftId = purchase.GiftId;
        if (purchase.UserId != 0) existing.UserId = purchase.UserId;
        if (purchase.Quantity > 0) existing.Quantity = purchase.Quantity;

        await _context.SaveChangesAsync();
    }

    public async Task<List<Purchase>> GetDraftsByUser(int userId) =>
        await _context.Purchases.Where(p => p.UserId == userId && !p.IsConfirmed)
                                .Include(p => p.Gift)
                                .AsNoTracking() // הוספת AsNoTracking() לקריאות
                                .ToListAsync();

    public async Task<List<Purchase>> GetConfirmedByUser(int userId) =>
        await _context.Purchases.Where(p => p.UserId == userId && p.IsConfirmed)
                                .Include(p => p.Gift)
                                .AsNoTracking() // הוספת AsNoTracking() לקריאות
                                .ToListAsync();

    public async Task<List<Purchase>> GetAllConfirmed() =>
        await _context.Purchases.Where(p => p.IsConfirmed)
                                .Include(p => p.Gift)
                                .Include(p => p.User)
                                .AsNoTracking() // הוספת AsNoTracking() לקריאות
                                .ToListAsync();

    public async Task<Purchase> GetById(int id) =>
        await _context.Purchases.Include(p => p.Gift).Include(p => p.User)
                                .AsNoTracking() // הוספת AsNoTracking() לקריאות
                                .FirstOrDefaultAsync(p => p.Id == id)
        ?? throw new InvalidOperationException("Purchase not found");

    public async Task<Purchase?> GetDraftByUserAndGift(int userId, int giftId) =>
        await _context.Purchases
            .AsNoTracking() // הוספת AsNoTracking() לקריאות
            .FirstOrDefaultAsync(p => p.UserId == userId && p.GiftId == giftId && !p.IsConfirmed);

    public async Task ConfirmPurchase(int id)
    {
        var purchase = await _context.Purchases.FindAsync(id);
        if (purchase == null) throw new InvalidOperationException("Purchase not found");
        if (purchase.IsConfirmed) throw new InvalidOperationException("Purchase already confirmed");

        purchase.IsConfirmed = true;
        purchase.ConfirmedDate = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var existing = await _context.Purchases.FindAsync(id);
        if (existing == null) throw new InvalidOperationException("Purchase not found");
        if (existing.IsConfirmed) throw new InvalidOperationException("Cannot Delete confirmed purchase");

        _context.Purchases.Remove(existing);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Purchase>> GetConfirmedPurchasesByGiftId(int giftId)
    {
        return await _context.Purchases
            .Where(p => p.GiftId == giftId && p.IsConfirmed)
            .Include(p => p.User)
            .AsNoTracking() // הוספת AsNoTracking() לקריאות
            .ToListAsync();
    }

    public async Task<List<Purchase>> GetConfirmedPurchases(int? giftId = null)
    {
        var query = _context.Purchases
            .AsNoTracking() // הוספת AsNoTracking() לקריאות
            .Include(p => p.Gift)
            .Include(p => p.User)
            .Where(p => p.IsConfirmed);

        if (giftId.HasValue)
            query = query.Where(p => p.GiftId == giftId.Value);

        return await query.ToListAsync();
    }

    // טוען את כל הרכישות המאושרות
    public async Task<List<Purchase>> GetAllConfirmedGroupedByGiftEfficient()
    {
        return await _context.Purchases
            .AsNoTracking() // הוספת AsNoTracking() לקריאות
            .Include(p => p.Gift)
            .Include(p => p.User)
            .Where(p => p.IsConfirmed)
            .ToListAsync();
    }

    // טוען רק את הרכישות של המתנות הכי יקרות
    public async Task<List<Purchase>> GetConfirmedPurchasesForMostExpensiveGifts()
    {
        var maxPrice = await _context.Purchases
            .Where(p => p.IsConfirmed)
            .MaxAsync(p => p.Gift.Price);

        return await _context.Purchases
            .AsNoTracking() // הוספת AsNoTracking() לקריאות
            .Include(p => p.Gift)
            .Include(p => p.User)
            .Where(p => p.IsConfirmed && p.Gift.Price == maxPrice)
            .ToListAsync();
    }

    public async Task<List<Purchase>> GetConfirmedPurchasesForMostPurchasedGifts()
    {
        var topGiftIds = await _context.Purchases
            .Where(p => p.IsConfirmed)
            .GroupBy(p => p.GiftId)
            .Select(g => new { GiftId = g.Key, TotalQuantity = g.Sum(p => p.Quantity) })
            .OrderByDescending(g => g.TotalQuantity)
            .ToListAsync();

        if (!topGiftIds.Any())
            return new List<Purchase>();

        var maxQuantity = topGiftIds.Max(g => g.TotalQuantity);

        var mostPurchasedIds = topGiftIds
            .Where(g => g.TotalQuantity == maxQuantity)
            .Select(g => g.GiftId)
            .ToList();

        return await _context.Purchases
            .AsNoTracking() // הוספת AsNoTracking() לקריאות
            .Include(p => p.Gift)
            .Include(p => p.User)
            .Where(p => p.IsConfirmed && mostPurchasedIds.Contains(p.GiftId))
            .ToListAsync();
    }
}

